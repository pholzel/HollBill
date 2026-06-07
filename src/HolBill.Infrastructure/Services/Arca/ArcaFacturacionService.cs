using System.Globalization;
using System.Text;
using System.Xml;
using HolBill.Application.Interfaces.External;
using HolBill.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HolBill.Infrastructure.Services.Arca;

/// <summary>
/// Servicio de facturación electrónica con WSFEv1 de ARCA
/// </summary>
public class ArcaFacturacionService : IArcaFacturacionService
{
    private readonly ILogger<ArcaFacturacionService> _logger;
    private readonly IArcaAuthService _authService;
    private readonly ArcaSettings _settings;
    private readonly IHttpClientFactory _httpClientFactory;

    public ArcaFacturacionService(
        ILogger<ArcaFacturacionService> logger,
        IArcaAuthService authService,
        IOptions<ArcaSettings> settings,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _authService = authService;
        _settings = settings.Value;
        _httpClientFactory = httpClientFactory;
    }

    /// <summary>
    /// Emite un comprobante y obtiene el CAE
    /// </summary>
    public async Task<ResultadoEmision> EmitirComprobanteAsync(
        Guid tenantId,
        ComprobanteParaEmitir comprobante,
        CancellationToken ct = default)
    {
        try
        {
            // Obtener ticket de acceso
            var ticket = await _authService.ObtenerTicketAsync(tenantId, "wsfe", ct);

            // Obtener último número autorizado
            var ultimoNumero = await ObtenerUltimoNumeroAsync(
                tenantId, comprobante.PuntoVenta, comprobante.Tipo, ct);
            
            var nuevoNumero = ultimoNumero + 1;

            _logger.LogInformation(
                "Emitiendo {Tipo} PV:{PV} Nº:{Num} para tenant {Tenant}",
                comprobante.Tipo, comprobante.PuntoVenta, nuevoNumero, tenantId);

            // Construir request SOAP
            var soapRequest = BuildFECAESolicitarRequest(ticket, comprobante, nuevoNumero);

            // Enviar request
            var response = await EnviarSoapRequestAsync(soapRequest, "FECAESolicitar", ct);

            // Parsear respuesta
            return ParsearFECAEResponse(response, nuevoNumero);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error emitiendo comprobante ARCA para tenant {TenantId}", tenantId);
            
            return new ResultadoEmision(
                Exitoso: false,
                CAE: null,
                CAEVencimiento: null,
                NumeroComprobante: null,
                ErrorCodigo: "ARCA_ERROR",
                ErrorMensaje: ex.Message
            );
        }
    }

    /// <summary>
    /// Obtiene el último número de comprobante autorizado
    /// </summary>
    public async Task<long> ObtenerUltimoNumeroAsync(
        Guid tenantId,
        int puntoVenta,
        int tipoComprobante,
        CancellationToken ct = default)
    {
        try
        {
            var ticket = await _authService.ObtenerTicketAsync(tenantId, "wsfe", ct);

            var soapRequest = BuildFECompUltimoAutorizadoRequest(ticket, puntoVenta, tipoComprobante);
            var response = await EnviarSoapRequestAsync(soapRequest, "FECompUltimoAutorizado", ct);

            var doc = new XmlDocument();
            doc.LoadXml(response);

            var cbteNroNode = doc.SelectSingleNode("//*[local-name()='CbteNro']");
            
            if (cbteNroNode != null && long.TryParse(cbteNroNode.InnerText, out var numero))
            {
                return numero;
            }

            // Verificar errores
            var errorNode = doc.SelectSingleNode("//*[local-name()='Err']/*[local-name()='Msg']");
            if (errorNode != null)
            {
                throw new InvalidOperationException($"Error ARCA: {errorNode.InnerText}");
            }

            return 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error obteniendo último número autorizado");
            throw;
        }
    }

    /// <summary>
    /// Consulta un comprobante emitido
    /// </summary>
    public async Task<ComprobanteArca?> ConsultarComprobanteAsync(
        Guid tenantId,
        int puntoVenta,
        int tipoComprobante,
        long numero,
        CancellationToken ct = default)
    {
        try
        {
            var ticket = await _authService.ObtenerTicketAsync(tenantId, "wsfe", ct);

            var soapRequest = BuildFECompConsultarRequest(ticket, puntoVenta, tipoComprobante, numero);
            var response = await EnviarSoapRequestAsync(soapRequest, "FECompConsultar", ct);

            var doc = new XmlDocument();
            doc.LoadXml(response);

            var resultNode = doc.SelectSingleNode("//*[local-name()='ResultGet']");
            if (resultNode == null)
            {
                return null;
            }

            return new ComprobanteArca(
                PuntoVenta: puntoVenta,
                TipoComprobante: tipoComprobante,
                Numero: numero,
                Fecha: ParseFecha(resultNode.SelectSingleNode("*[local-name()='CbteFch']")?.InnerText),
                Total: ParseDecimal(resultNode.SelectSingleNode("*[local-name()='ImpTotal']")?.InnerText),
                CAE: resultNode.SelectSingleNode("*[local-name()='CodAutorizacion']")?.InnerText ?? "",
                CAEVencimiento: ParseFecha(resultNode.SelectSingleNode("*[local-name()='FchVto']")?.InnerText)
//                DocTipo: ParseInt(resultNode.SelectSingleNode("*[local-name()='DocTipo']")?.InnerText),
//                DocNro: resultNode.SelectSingleNode("*[local-name()='DocNro']")?.InnerText ?? ""
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error consultando comprobante ARCA");
            return null;
        }
    }

    /// <summary>
    /// Verifica el estado del servicio WSFEv1
    /// </summary>
    public async Task<bool> VerificarEstadoServicioAsync(CancellationToken ct = default)
    {
        try
        {
            var soapRequest = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ar=""http://ar.gov.afip.dif.FEV1/"">
    <soapenv:Header/>
    <soapenv:Body>
        <ar:FEDummy/>
    </soapenv:Body>
</soapenv:Envelope>";

            var response = await EnviarSoapRequestAsync(soapRequest, "FEDummy", ct);

            var doc = new XmlDocument();
            doc.LoadXml(response);

            var appServerNode = doc.SelectSingleNode("//*[local-name()='AppServer']");
            var dbServerNode = doc.SelectSingleNode("//*[local-name()='DbServer']");
            var authServerNode = doc.SelectSingleNode("//*[local-name()='AuthServer']");

            var appOk = appServerNode?.InnerText == "OK";
            var dbOk = dbServerNode?.InnerText == "OK";
            var authOk = authServerNode?.InnerText == "OK";

            _logger.LogInformation(
                "Estado WSFEv1: App={App}, DB={DB}, Auth={Auth}",
                appServerNode?.InnerText, dbServerNode?.InnerText, authServerNode?.InnerText);

            return appOk && dbOk && authOk;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verificando estado del servicio ARCA");
            return false;
        }
    }

    #region Builders de Request SOAP

    private string BuildFECAESolicitarRequest(TicketAcceso ticket, ComprobanteParaEmitir comp, long numero)
    {
        var ivaSection = BuildIvaSection(comp.DetallesIva);
        var cbtesAsocSection = comp.ComprobanteAsociado != null 
            ? BuildCbtesAsocSection(comp.ComprobanteAsociado) 
            : "";

        // Fechas de servicio (solo para servicios)
        var servicioSection = comp.Concepto > 1 
            ? $@"<FchServDesde>{comp.Fecha:yyyyMMdd}</FchServDesde>
                <FchServHasta>{comp.Fecha:yyyyMMdd}</FchServHasta>
                <FchVtoPago>{comp.Fecha.AddDays(15):yyyyMMdd}</FchVtoPago>"
            : "";

        return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ar=""http://ar.gov.afip.dif.FEV1/"">
    <soapenv:Header/>
    <soapenv:Body>
        <ar:FECAESolicitar>
            <ar:Auth>
                <ar:Token>{ticket.Token}</ar:Token>
                <ar:Sign>{ticket.Sign}</ar:Sign>
                <ar:Cuit>{ticket.Cuit}</ar:Cuit>
            </ar:Auth>
            <ar:FeCAEReq>
                <ar:FeCabReq>
                    <ar:CantReg>1</ar:CantReg>
                    <ar:PtoVta>{comp.PuntoVenta}</ar:PtoVta>
                    <ar:CbteTipo>{comp.Tipo}</ar:CbteTipo>
                </ar:FeCabReq>
                <ar:FeDetReq>
                    <ar:FECAEDetRequest>
                        <ar:Concepto>{comp.Concepto}</ar:Concepto>
                        <ar:DocTipo>{comp.DocTipoCliente}</ar:DocTipo>
                        <ar:DocNro>{comp.DocNumeroCliente}</ar:DocNro>
                        <ar:CbteDesde>{numero}</ar:CbteDesde>
                        <ar:CbteHasta>{numero}</ar:CbteHasta>
                        <ar:CbteFch>{comp.Fecha:yyyyMMdd}</ar:CbteFch>
                        <ar:ImpTotal>{FormatDecimal(comp.ImporteTotal)}</ar:ImpTotal>
                        <ar:ImpTotConc>0</ar:ImpTotConc>
                        <ar:ImpNeto>{FormatDecimal(comp.ImporteNeto)}</ar:ImpNeto>
                        <ar:ImpOpEx>0</ar:ImpOpEx>
                        <ar:ImpIVA>{FormatDecimal(comp.ImporteIva)}</ar:ImpIVA>
                        <ar:ImpTrib>0</ar:ImpTrib>
                        {servicioSection}
                        <ar:MonId>{comp.MonedaCodigo}</ar:MonId>
                        <ar:MonCotiz>{FormatDecimal(comp.TipoCambio)}</ar:MonCotiz>
                        {ivaSection}
                        {cbtesAsocSection}
                    </ar:FECAEDetRequest>
                </ar:FeDetReq>
            </ar:FeCAEReq>
        </ar:FECAESolicitar>
    </soapenv:Body>
</soapenv:Envelope>";
    }

    private string BuildIvaSection(List<DetalleIvaArca> detalles)
    {
        if (detalles == null || !detalles.Any())
        {
            return "";
        }

        var items = new StringBuilder();
        foreach (var det in detalles.Where(d => d.IdAlicuota > 0))
        {
            items.AppendLine($@"<ar:AlicIva>
                <ar:Id>{det.IdAlicuota}</ar:Id>
                <ar:BaseImp>{FormatDecimal(det.BaseImponible)}</ar:BaseImp>
                <ar:Importe>{FormatDecimal(det.Importe)}</ar:Importe>
            </ar:AlicIva>");
        }

        return items.Length > 0 ? $"<ar:Iva>{items}</ar:Iva>" : "";
    }

    private string BuildCbtesAsocSection(ComprobanteAsociadoArca asoc)
    {
        return $@"<ar:CbtesAsoc>
            <ar:CbteAsoc>
                <ar:Tipo>{asoc.Tipo}</ar:Tipo>
                <ar:PtoVta>{asoc.PuntoVenta}</ar:PtoVta>
                <ar:Nro>{asoc.Numero}</ar:Nro>
                <ar:Cuit>{asoc.Cuit}</ar:Cuit>
                <ar:CbteFch>{asoc.Fecha:yyyyMMdd}</ar:CbteFch>
            </ar:CbteAsoc>
        </ar:CbtesAsoc>";
    }

    private string BuildFECompUltimoAutorizadoRequest(TicketAcceso ticket, int puntoVenta, int tipoComprobante)
    {
        return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ar=""http://ar.gov.afip.dif.FEV1/"">
    <soapenv:Header/>
    <soapenv:Body>
        <ar:FECompUltimoAutorizado>
            <ar:Auth>
                <ar:Token>{ticket.Token}</ar:Token>
                <ar:Sign>{ticket.Sign}</ar:Sign>
                <ar:Cuit>{ticket.Cuit}</ar:Cuit>
            </ar:Auth>
            <ar:PtoVta>{puntoVenta}</ar:PtoVta>
            <ar:CbteTipo>{tipoComprobante}</ar:CbteTipo>
        </ar:FECompUltimoAutorizado>
    </soapenv:Body>
</soapenv:Envelope>";
    }

    private string BuildFECompConsultarRequest(TicketAcceso ticket, int puntoVenta, int tipoComprobante, long numero)
    {
        return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ar=""http://ar.gov.afip.dif.FEV1/"">
    <soapenv:Header/>
    <soapenv:Body>
        <ar:FECompConsultar>
            <ar:Auth>
                <ar:Token>{ticket.Token}</ar:Token>
                <ar:Sign>{ticket.Sign}</ar:Sign>
                <ar:Cuit>{ticket.Cuit}</ar:Cuit>
            </ar:Auth>
            <ar:FeCompConsReq>
                <ar:CbteTipo>{tipoComprobante}</ar:CbteTipo>
                <ar:CbteNro>{numero}</ar:CbteNro>
                <ar:PtoVta>{puntoVenta}</ar:PtoVta>
            </ar:FeCompConsReq>
        </ar:FECompConsultar>
    </soapenv:Body>
</soapenv:Envelope>";
    }

    #endregion

    #region Envío y Parseo

    private async Task<string> EnviarSoapRequestAsync(string soapRequest, string action, CancellationToken ct)
    {
        var content = new StringContent(soapRequest, Encoding.UTF8, "text/xml");
        content.Headers.Add("SOAPAction", $"http://ar.gov.afip.dif.FEV1/{action}");

        var httpClient = _httpClientFactory.CreateClient("ARCA");
        var response = await httpClient.PostAsync(_settings.WsfeUrl, content, ct);
        var responseContent = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Error WSFEv1 {Action}: {StatusCode} - {Response}",
                action, response.StatusCode, responseContent);
            throw new InvalidOperationException($"Error en WSFEv1: {response.StatusCode}");
        }

        return responseContent;
    }

    private ResultadoEmision ParsearFECAEResponse(string response, long numeroSolicitado)
    {
        var doc = new XmlDocument();
        doc.LoadXml(response);

        // Verificar resultado general
        var resultadoNode = doc.SelectSingleNode("//*[local-name()='Resultado']");
        var resultado = resultadoNode?.InnerText ?? "";

        // Buscar errores
        var erroresNode = doc.SelectSingleNode("//*[local-name()='Errors']/*[local-name()='Err']");
        if (erroresNode != null)
        {
            var errorCode = erroresNode.SelectSingleNode("*[local-name()='Code']")?.InnerText ?? "UNKNOWN";
            var errorMsg = erroresNode.SelectSingleNode("*[local-name()='Msg']")?.InnerText ?? "Error desconocido";

            _logger.LogWarning("Error ARCA: {Code} - {Message}", errorCode, errorMsg);

            return new ResultadoEmision(
                Exitoso: false,
                CAE: null,
                CAEVencimiento: null,
                NumeroComprobante: null,
                ErrorCodigo: errorCode,
                ErrorMensaje: errorMsg
            );
        }

        // Buscar respuesta del detalle
        var detResponseNode = doc.SelectSingleNode("//*[local-name()='FECAEDetResponse']");
        if (detResponseNode == null)
        {
            return new ResultadoEmision(
                Exitoso: false,
                CAE: null,
                CAEVencimiento: null,
                NumeroComprobante: null,
                ErrorCodigo: "INVALID_RESPONSE",
                ErrorMensaje: "Respuesta ARCA inválida"
            );
        }

        var detResultado = detResponseNode.SelectSingleNode("*[local-name()='Resultado']")?.InnerText ?? "";
        
        if (detResultado != "A") // A = Aprobado
        {
            var obsNode = detResponseNode.SelectSingleNode("*[local-name()='Observaciones']/*[local-name()='Obs']");
            var obsCode = obsNode?.SelectSingleNode("*[local-name()='Code']")?.InnerText ?? "";
            var obsMsg = obsNode?.SelectSingleNode("*[local-name()='Msg']")?.InnerText ?? "Comprobante rechazado";

            return new ResultadoEmision(
                Exitoso: false,
                CAE: null,
                CAEVencimiento: null,
                NumeroComprobante: null,
                ErrorCodigo: obsCode,
                ErrorMensaje: obsMsg
            );
        }

        // Obtener CAE
        var cae = detResponseNode.SelectSingleNode("*[local-name()='CAE']")?.InnerText ?? "";
        var caeVtoStr = detResponseNode.SelectSingleNode("*[local-name()='CAEFchVto']")?.InnerText ?? "";
        var caeVto = ParseFecha(caeVtoStr);
        var cbteNro = ParseLong(detResponseNode.SelectSingleNode("*[local-name()='CbteHasta']")?.InnerText);

        _logger.LogInformation(
            "Comprobante emitido exitosamente. CAE: {CAE}, Vto: {Vto}, Nro: {Nro}",
            cae, caeVto, cbteNro);

        return new ResultadoEmision(
            Exitoso: true,
            CAE: cae,
            CAEVencimiento: caeVto,
            NumeroComprobante: cbteNro,
            ErrorCodigo: null,
            ErrorMensaje: null
        );
    }

    #endregion

    #region Helpers

    private static string FormatDecimal(decimal value)
    {
        return value.ToString("F2", CultureInfo.InvariantCulture);
    }

    private static DateTime ParseFecha(string? fecha)
    {
        if (string.IsNullOrEmpty(fecha)) return DateTime.MinValue;
        
        if (DateTime.TryParseExact(fecha, "yyyyMMdd", CultureInfo.InvariantCulture, 
            DateTimeStyles.None, out var result))
        {
            return result;
        }

        return DateTime.MinValue;
    }

    private static decimal ParseDecimal(string? value)
    {
        if (string.IsNullOrEmpty(value)) return 0;
        
        if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
        {
            return result;
        }

        return 0;
    }

    private static int ParseInt(string? value)
    {
        if (string.IsNullOrEmpty(value)) return 0;
        return int.TryParse(value, out var result) ? result : 0;
    }

    private static long ParseLong(string? value)
    {
        if (string.IsNullOrEmpty(value)) return 0;
        return long.TryParse(value, out var result) ? result : 0;
    }

    #endregion
}
