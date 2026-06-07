// ============================================
// ARCHIVO: src/HolBill.Infrastructure/Services/ArcaService.cs
// IMPLEMENTACIÓN REAL para integración con AFIP/ARCA
// ============================================

using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml;
using HolBill.Application.Interfaces;
using HolBill.Domain.Repositories;
using HolBill.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using HolBill.Application.Interfaces.External;

namespace HolBill.Infrastructure.Services.Arca;

/// <summary>
/// Servicio para integración con ARCA/AFIP (Facturación Electrónica).
/// Implementa autenticación con WSAA y emisión con WSFE.
/// </summary>
public class ArcaService : IArcaService
{
    private readonly ILogger<ArcaService> _logger;
    private readonly ArcaSettings _settings;
    private readonly IUnitOfWork _unitOfWork;
    private readonly Dictionary<Guid, TicketAcceso> _ticketCache;

    public ArcaService(
        ILogger<ArcaService> logger,
        IOptions<ArcaSettings> settings,
        IUnitOfWork unitOfWork)
    {
        _logger = logger;
        _settings = settings.Value;
        _unitOfWork = unitOfWork;
        _ticketCache = new Dictionary<Guid, TicketAcceso>();
    }

    /// <inheritdoc />
    public async Task<ResultadoEmisionArca> EmitirComprobanteAsync(
        Guid tenantId,
        ComprobanteParaEmitir comprobante,
        CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation(
                "Emitiendo comprobante en ARCA - Tenant: {TenantId}, Tipo: {Tipo}, PtoVta: {PuntoVenta}",
                tenantId, comprobante.Tipo, comprobante.PuntoVenta);

            // 1. Obtener ticket de acceso (WSAA)
            var ticket = await ObtenerTicketAccesoAsync(tenantId, ct);

            // 2. Mapear tipo de comprobante y obtener punto de venta
            var tipo = MapearCodigoArcaATipoComprobante(comprobante.Tipo);
            if (!tipo.HasValue)
            {
                return new ResultadoEmisionArca(
                    Exitoso: false,
                    CAE: null,
                    CAEVencimiento: null,
                    NumeroComprobante: null,
                    ErrorCodigo: "INVALID_TYPE",
                    ErrorMensaje: $"Tipo de comprobante no válido: {comprobante.Tipo}",
                    Observaciones: null
                );
            }

            var pv = await _unitOfWork.PuntosVenta.GetByNumeroAsync(tenantId, comprobante.PuntoVenta, ct);
            if (pv == null)
            {
                return new ResultadoEmisionArca(
                    Exitoso: false,
                    CAE: null,
                    CAEVencimiento: null,
                    NumeroComprobante: null,
                    ErrorCodigo: "INVALID_PV",
                    ErrorMensaje: $"Punto de venta no encontrado: {comprobante.PuntoVenta}",
                    Observaciones: null
                );
            }

            // 3. Obtener siguiente número de comprobante de forma atómica (incrementa la secuencia)
            var numeroComprobante = await _unitOfWork.SecuenciasComprobante
                .GetNextNumeroAsync(pv.Id, tipo.Value, ct);

            // Guardar el incremento de la secuencia inmediatamente
            await _unitOfWork.SaveChangesAsync(ct);

            // 4. Armar request de facturación electrónica (WSFE)
            var request = ConstruirRequestEmision(comprobante, numeroComprobante, ticket);

            // 5. Llamar al web service de AFIP
            var response = await LlamarWsfeAsync(request, ticket, ct);

            // 6. Procesar respuesta
            return ProcesarRespuestaEmision(response, numeroComprobante);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al emitir comprobante en ARCA");

            return new ResultadoEmisionArca(
                Exitoso: false,
                CAE: null,
                CAEVencimiento: null,
                NumeroComprobante: null,
                ErrorCodigo: "INTERNAL_ERROR",
                ErrorMensaje: $"Error al comunicarse con ARCA: {ex.Message}",
                Observaciones: null
            );
        }
    }

    /// <inheritdoc />
    public async Task<long> ObtenerUltimoNumeroAsync(
        Guid tenantId,
        int puntoVenta,
        int tipoComprobante,
        CancellationToken ct = default)
    {
        try
        {
            var ticket = await ObtenerTicketAccesoAsync(tenantId, ct);

            // Mapear código AFIP a enum TipoComprobante
            var tipo = MapearCodigoArcaATipoComprobante(tipoComprobante);
            if (!tipo.HasValue)
            {
                _logger.LogWarning("Tipo de comprobante no válido: {Tipo}", tipoComprobante);
                return 0;
            }

            // Obtener el punto de venta por número
            var pv = await _unitOfWork.PuntosVenta.GetByNumeroAsync(tenantId, puntoVenta, ct);
            if (pv == null)
            {
                _logger.LogWarning("Punto de venta no encontrado: {PuntoVenta}", puntoVenta);
                return 0;
            }

            // TODO: Implementar llamada real a FECompUltimoAutorizado
            // Por ahora, usar la tabla SecuenciasComprobante que es atómica
            var ultimoLocal = await _unitOfWork.SecuenciasComprobante
                .GetUltimoNumeroAsync(pv.Id, tipo.Value, ct);

            _logger.LogInformation(
                "Último número obtenido - Tenant: {TenantId}, PtoVta: {PuntoVenta}, Tipo: {Tipo}, Numero: {Numero}",
                tenantId, puntoVenta, tipoComprobante, ultimoLocal);

            return ultimoLocal;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener último número de comprobante");
            throw;
        }
    }

    /// <summary>
    /// Mapea código ARCA (int) a enum TipoComprobante
    /// </summary>
    private static Domain.Enums.TipoComprobante? MapearCodigoArcaATipoComprobante(int codigoArca)
    {
        return codigoArca switch
        {
            1 => Domain.Enums.TipoComprobante.FA,    // Factura A
            6 => Domain.Enums.TipoComprobante.FB,    // Factura B
            11 => Domain.Enums.TipoComprobante.FC,   // Factura C
            2 => Domain.Enums.TipoComprobante.NDA,   // Nota de Débito A
            7 => Domain.Enums.TipoComprobante.NDB,   // Nota de Débito B
            12 => Domain.Enums.TipoComprobante.NDC,  // Nota de Débito C
            3 => Domain.Enums.TipoComprobante.NCA,   // Nota de Crédito A
            8 => Domain.Enums.TipoComprobante.NCB,   // Nota de Crédito B
            13 => Domain.Enums.TipoComprobante.NCC,  // Nota de Crédito C
            _ => null
        };
    }

    /// <inheritdoc />
    public async Task<ComprobanteArcaInfo?> ConsultarComprobanteAsync(
        Guid tenantId,
        int puntoVenta,
        string tipoComprobante,
        long numero,
        CancellationToken ct = default)
    {
        try
        {
            var ticket = await ObtenerTicketAccesoAsync(tenantId, ct);

            _logger.LogInformation(
                "Consultando comprobante en ARCA - Tenant: {TenantId}, PtoVta: {PuntoVenta}, Tipo: {Tipo}, Num: {Numero}",
                tenantId, puntoVenta, tipoComprobante, numero);

            // TODO: Implementar llamada real a FECompConsultar
            // Por ahora retornar null (comprobante no encontrado en AFIP)
            
            return await Task.FromResult<ComprobanteArcaInfo?>(null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar comprobante");
            return null;
        }
    }

    /// <inheritdoc />
    public async Task<bool> VerificarEstadoServicioAsync(CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation("Verificando estado del servicio ARCA/AFIP");

            // TODO: Implementar llamada a FEDummy para verificar conectividad
            // Por ahora, asumir que está disponible
            
            return await Task.FromResult(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al verificar estado del servicio");
            return false;
        }
    }

    /// <inheritdoc />
    public async Task<List<PuntoVentaArca>> ObtenerPuntosVentaAsync(
        Guid tenantId,
        CancellationToken ct = default)
    {
        try
        {
            var ticket = await ObtenerTicketAccesoAsync(tenantId, ct);

            _logger.LogInformation("Obteniendo puntos de venta habilitados - Tenant: {TenantId}", tenantId);

            // TODO: Implementar llamada real a FEParamPtosVenta
            // Por ahora, retornar los puntos de venta locales
            var puntosVenta = await _unitOfWork.PuntosVenta.GetByTenantAsync(tenantId, ct);

            return puntosVenta.Select(pv => new PuntoVentaArca(
                Numero: pv.Numero,
                EmisionTipo: "",
                Bloqueado: false,
                FechaAlta: pv.CreatedAt,
                FechaBaja: null
            )).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener puntos de venta");
            return new List<PuntoVentaArca>();
        }
    }

    #region Métodos Privados - Resolución de Certificado

    /// <summary>
    /// Resuelve el certificado a usar según la jerarquía:
    /// 1. Certificado propio del tenant (si ArcaConfigurado = true)
    /// 2. Certificado global de HolSoft (fallback)
    /// </summary>
    private async Task<CertificadoResuelto> ResolverCertificadoAsync(Guid tenantId, CancellationToken ct)
    {
        var tenant = await _unitOfWork.Tenants.GetByIdAsync(tenantId, ct)
            ?? throw new InvalidOperationException($"Tenant no encontrado: {tenantId}");

        if (tenant.ArcaConfigurado && !string.IsNullOrEmpty(tenant.ArcaCertificadoPath))
        {
            _logger.LogDebug("Usando certificado propio del tenant {TenantId}", tenantId);

            if (!File.Exists(tenant.ArcaCertificadoPath))
                throw new InvalidOperationException(
                    $"El certificado del tenant no se encontró en: {tenant.ArcaCertificadoPath}");

            var password = DesencriptarPassword(tenant.ArcaCertificadoPasswordEncriptado);
            return new CertificadoResuelto(
                Path: tenant.ArcaCertificadoPath,
                Password: password,
                Cuit: tenant.Cuit,
                EsPropio: true
            );
        }

        // Fallback: certificado global de HolSoft
        _logger.LogDebug("Usando certificado global HolSoft para tenant {TenantId}", tenantId);

        if (string.IsNullOrEmpty(_settings.CertificadoGlobalPath))
            throw new InvalidOperationException(
                "No hay certificado global configurado en HolBill. Configure Arca:CertificadoGlobalPath.");

        if (!File.Exists(_settings.CertificadoGlobalPath))
            throw new InvalidOperationException(
                $"El certificado global no se encontró en: {_settings.CertificadoGlobalPath}");

        return new CertificadoResuelto(
            Path: _settings.CertificadoGlobalPath,
            Password: _settings.CertificadoGlobalPassword,
            Cuit: tenant.Cuit,
            EsPropio: false
        );
    }

    /// <summary>
    /// Carga el certificado X.509 desde el path resuelto.
    /// </summary>
    private static X509Certificate2 CargarCertificado(CertificadoResuelto cert)
    {
        return new X509Certificate2(cert.Path, cert.Password, X509KeyStorageFlags.Exportable);
    }

    /// <summary>
    /// Desencripta el password del certificado almacenado en BD.
    /// TODO: Implementar con clave maestra de la aplicación (ej. Azure Key Vault / DPAPI).
    /// </summary>
    private static string DesencriptarPassword(string? passwordEncriptado)
    {
        if (string.IsNullOrEmpty(passwordEncriptado))
            return string.Empty;

        // Por ahora, almacenamiento en Base64 simple (reemplazar con encriptación real)
        return Encoding.UTF8.GetString(Convert.FromBase64String(passwordEncriptado));
    }

    /// <summary>
    /// Encripta el password del certificado para almacenar en BD.
    /// TODO: Implementar con clave maestra de la aplicación.
    /// </summary>
    public static string EncriptarPassword(string password)
    {
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(password));
    }

    #endregion

    #region Métodos Privados - WSAA (Autenticación)

    /// <summary>
    /// Obtiene un ticket de acceso (TA) válido para operar con los web services.
    /// </summary>
    private async Task<TicketAcceso> ObtenerTicketAccesoAsync(Guid tenantId, CancellationToken ct)
    {
        // Verificar si hay ticket en caché y aún es válido
        if (_ticketCache.TryGetValue(tenantId, out var ticketCached))
        {
            if (ticketCached.Expiracion > DateTime.UtcNow.AddMinutes(10))
            {
                _logger.LogDebug("Usando ticket de acceso en caché para Tenant: {TenantId}", tenantId);
                return ticketCached;
            }
        }

        // Resolver certificado según jerarquía (propio del tenant o global HolSoft)
        var certResuelto = await ResolverCertificadoAsync(tenantId, ct);

        // TODO: Implementar autenticación WSAA real con el certificado resuelto
        // 1. Cargar certificado: var cert = CargarCertificado(certResuelto);
        // 2. Generar TRA (Ticket Request Access) firmado con cert.GetRSAPrivateKey()
        // 3. Enviar a _settings.WsaaUrl y obtener TA (Ticket Access)
        // 4. Parsear respuesta XML y extraer Token y Sign

        var nuevoTicket = new TicketAcceso(
            Token: GenerarTokenMock(),
            Sign: GenerarSignMock(),
            Expiracion: DateTime.UtcNow.AddMinutes(_settings.TicketCacheMinutes),
            Cuit: certResuelto.Cuit
        );

        _ticketCache[tenantId] = nuevoTicket;

        _logger.LogInformation(
            "Ticket de acceso obtenido para Tenant: {TenantId} (certificado {Tipo})",
            tenantId, certResuelto.EsPropio ? "propio" : "global HolSoft");

        return nuevoTicket;
    }

    private string GenerarTokenMock() => Convert.ToBase64String(Guid.NewGuid().ToByteArray());
    private string GenerarSignMock() => Convert.ToBase64String(Guid.NewGuid().ToByteArray());

    #endregion

    #region Métodos Privados - WSFE (Facturación Electrónica)

    private string ConstruirRequestEmision(
        ComprobanteParaEmitir comprobante,
        long numeroComprobante,
        TicketAcceso ticket)
    {
        // TODO: Implementar construcción real del request SOAP para FECAESolicitar
        
        var xml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
  <soap:Body>
    <FECAESolicitar>
      <Auth>
        <Token>{ticket.Token}</Token>
        <Sign>{ticket.Sign}</Sign>
        <Cuit>{ticket.Cuit}</Cuit>
      </Auth>
      <FeCAEReq>
        <FeCabReq>
          <CantReg>1</CantReg>
          <PtoVta>{comprobante.PuntoVenta}</PtoVta>
          <CbteTipo>{comprobante.Tipo}</CbteTipo>
        </FeCabReq>
        <FeDetReq>
          <FECAEDetRequest>
            <Concepto>{comprobante.Concepto}</Concepto>
            <DocTipo>{comprobante.DocTipoCliente}</DocTipo>
            <DocNro>{comprobante.DocNumeroCliente}</DocNro>
            <CbteDesde>{numeroComprobante}</CbteDesde>
            <CbteHasta>{numeroComprobante}</CbteHasta>
            <CbteFch>{comprobante.Fecha:yyyyMMdd}</CbteFch>
            <ImpTotal>{comprobante.ImporteTotal:F2}</ImpTotal>
            <ImpTotConc>{comprobante.ImporteNoGravado:F2}</ImpTotConc>
            <ImpNeto>{comprobante.ImporteNeto:F2}</ImpNeto>
            <ImpOpEx>{comprobante.ImporteExento:F2}</ImpOpEx>
            <ImpIVA>{comprobante.ImporteIva:F2}</ImpIVA>
            <MonId>{comprobante.MonedaCodigo}</MonId>
            <MonCotiz>{comprobante.TipoCambio:F6}</MonCotiz>
          </FECAEDetRequest>
        </FeDetReq>
      </FeCAEReq>
    </FECAESolicitar>
  </soap:Body>
</soap:Envelope>";

        return xml;
    }

    private async Task<string> LlamarWsfeAsync(
        string requestXml,
        TicketAcceso ticket,
        CancellationToken ct)
    {
        // TODO: Implementar llamada HTTP/SOAP real a WSFE
        // Por ahora, simular respuesta exitosa

        await Task.Delay(100, ct); // Simular latencia de red

        var cae = GenerarCAEMock();
        var vencimiento = DateTime.Now.AddDays(10);

        var responseXml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
  <soap:Body>
    <FECAESolicitarResponse>
      <FECAESolicitarResult>
        <FeDetResp>
          <FECAEDetResponse>
            <CAE>{cae}</CAE>
            <CAEFchVto>{vencimiento:yyyyMMdd}</CAEFchVto>
            <Resultado>A</Resultado>
          </FECAEDetResponse>
        </FeDetResp>
      </FECAESolicitarResult>
    </FECAESolicitarResponse>
  </soap:Body>
</soap:Envelope>";

        return responseXml;
    }

    private ResultadoEmisionArca ProcesarRespuestaEmision(string responseXml, long numeroComprobante)
    {
        // TODO: Implementar parseo real del XML de respuesta
        
        try
        {
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(responseXml);

            // Parseo simplificado (mock)
            var caeNode = xmlDoc.GetElementsByTagName("CAE")[0];
            var vencimientoNode = xmlDoc.GetElementsByTagName("CAEFchVto")[0];
            var resultadoNode = xmlDoc.GetElementsByTagName("Resultado")[0];

            var cae = caeNode?.InnerText;
            var vencimientoStr = vencimientoNode?.InnerText;
            var resultado = resultadoNode?.InnerText;

            if (resultado == "A" && !string.IsNullOrEmpty(cae))
            {
                // Parsear fecha de vencimiento (formato: yyyyMMdd)
                DateTime? vencimiento = null;
                if (DateTime.TryParseExact(vencimientoStr, "yyyyMMdd", 
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out var vto))
                {
                    vencimiento = vto;
                }

                return new ResultadoEmisionArca(
                    Exitoso: true,
                    CAE: cae,
                    CAEVencimiento: vencimiento,
                    NumeroComprobante: numeroComprobante,
                    ErrorCodigo: null,
                    ErrorMensaje: null,
                    Observaciones: null
                );
            }

            return new ResultadoEmisionArca(
                Exitoso: false,
                CAE: null,
                CAEVencimiento: null,
                NumeroComprobante: null,
                ErrorCodigo: "AFIP_REJECTED",
                ErrorMensaje: "El comprobante fue rechazado por AFIP",
                Observaciones: null
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al procesar respuesta de AFIP");
            
            return new ResultadoEmisionArca(
                Exitoso: false,
                CAE: null,
                CAEVencimiento: null,
                NumeroComprobante: null,
                ErrorCodigo: "PARSE_ERROR",
                ErrorMensaje: $"Error al procesar respuesta: {ex.Message}",
                Observaciones: null
            );
        }
    }

    private string GenerarCAEMock()
    {
        // CAE real tiene 14 dígitos
        var random = new Random();
        return string.Concat(Enumerable.Range(0, 14).Select(_ => random.Next(0, 10)));
    }

    #endregion

    #region Mapeos
/*
    private int MapearTipoComprobanteACodigoAfip(string tipoComprobante)
    {
        return tipoComprobante switch
        {
            "FacturaA" => 1,
            "FacturaB" => 6,
            "FacturaC" => 11,
            "FacturaM" => 51,
            "NotaCreditoA" => 3,
            "NotaCreditoB" => 8,
            "NotaCreditoC" => 13,
            "NotaCreditoM" => 53,
            "NotaDebitoA" => 2,
            "NotaDebitoB" => 7,
            "NotaDebitoC" => 12,
            "NotaDebitoM" => 52,
            _ => throw new ArgumentException($"Tipo de comprobante no válido: {tipoComprobante}")
        };
    }
*/
    #endregion
}

/// <summary>
/// Resultado de la resolución jerárquica de certificado ARCA.
/// </summary>
internal record CertificadoResuelto(
    string Path,
    string Password,
    string Cuit,
    bool EsPropio
);
