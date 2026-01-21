using AutoMapper;
using HolBill.Application.DTOs.Common;
using HolBill.Application.DTOs.Comprobantes;
using HolBill.Application.Interfaces;
using HolBill.Application.Interfaces.External;
using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using HolBill.Domain.Exceptions;
using HolBill.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace HolBill.Application.Services.Comprobantes;

public class ComprobanteService : IComprobanteService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IArcaService _arcaService;
    private readonly IPdfService _pdfService;
    private readonly IEmailService _emailService;
    private readonly IMapper _mapper;
    private readonly ILogger<ComprobanteService> _logger;

    public ComprobanteService(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IArcaService arcaService,
        IPdfService pdfService,
        IEmailService emailService,
        IMapper mapper,
        ILogger<ComprobanteService> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _arcaService = arcaService;
        _pdfService = pdfService;
        _emailService = emailService;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PaginatedResponse<ComprobanteListDto>> GetAllAsync(
        ComprobanteFilterRequest request, CancellationToken ct = default)
    {
        var query = _unitOfWork.Comprobantes.Query()
            .Where(c => c.TenantId == _currentUser.TenantId);

        if (request.ClienteId.HasValue)
            query = query.Where(c => c.ClienteId == request.ClienteId);

        if (!string.IsNullOrEmpty(request.Tipo))
            query = query.Where(c => c.TipoComprobante == Enum.Parse<TipoComprobante>(request.Tipo));

        if (!string.IsNullOrEmpty(request.Estado))
            query = query.Where(c => c.Estado == Enum.Parse<EstadoComprobante>(request.Estado));

        if (request.FechaDesde.HasValue)
            query = query.Where(c => c.Fecha >= request.FechaDesde);

        if (request.FechaHasta.HasValue)
            query = query.Where(c => c.Fecha <= request.FechaHasta);

        var totalCount = await Task.FromResult(query.Count());
        
        var items = query
            .OrderByDescending(c => c.Fecha)
            .ThenByDescending(c => c.NumeroComprobante)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var dtos = _mapper.Map<List<ComprobanteListDto>>(items);

        return new PaginatedResponse<ComprobanteListDto>
        { 
            Data = dtos,
            Pagination = new PaginationInfo
            {
                Page = request.Page,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize),
                TotalCount = totalCount
            }
        };
    }

    public async Task<ComprobanteDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var comprobante = await _unitOfWork.Comprobantes.GetByIdAsync(id, ct);
        
        if (comprobante == null || comprobante.TenantId != _currentUser.TenantId)
            throw new NotFoundException("Comprobante", id);

        return _mapper.Map<ComprobanteDto>(comprobante);
    }

    public async Task<ComprobanteEmitidoResponse> EmitirAsync(
        EmitirComprobanteRequest request, CancellationToken ct = default)
    {
        var tenantId = _currentUser.TenantId;
        
        // Obtener tenant y punto de venta
        var tenant = await _unitOfWork.Tenants.GetByIdAsync(tenantId, ct)
            ?? throw new NotFoundException("Tenant", tenantId);
            
        var puntoVenta = await _unitOfWork.PuntosVenta.GetByIdAsync(request.PuntoVentaId, ct)
            ?? throw new NotFoundException("PuntoVenta", request.PuntoVentaId);

        // Determinar tipo de comprobante y obtener datos del cliente
        Cliente? cliente = null;
        string clienteTipoDoc;
        string clienteNumeroDoc;
        string clienteRazonSocial;
        CondicionIva clienteCondicionIva;
        string? clienteDomicilio;

        if (request.ClienteId.HasValue)
        {
            cliente = await _unitOfWork.Clientes.GetByIdAsync(request.ClienteId.Value, ct)
                ?? throw new NotFoundException("Cliente", request.ClienteId.Value);
            
            clienteTipoDoc = cliente.TipoDocumento.GetDescription();
            clienteNumeroDoc = cliente.NumeroDocumento;
            clienteRazonSocial = cliente.RazonSocial;
            clienteCondicionIva = cliente.CondicionIva;
            clienteDomicilio = cliente.Domicilio;
        }
        else if (request.ClienteOcasional != null)
        {
            clienteTipoDoc = request.ClienteOcasional.TipoDocumento;
            clienteNumeroDoc = request.ClienteOcasional.NumeroDocumento;
            clienteRazonSocial = request.ClienteOcasional.RazonSocial;
            clienteCondicionIva = Enum.Parse<CondicionIva>(request.ClienteOcasional.CondicionIva);
            clienteDomicilio = request.ClienteOcasional.Domicilio;
        }
        else
        {
            throw new ValidationException("CLIENTE_REQUIRED", "Debe especificar un cliente o cliente ocasional");
        }

        // Determinar tipo de comprobante
        var tipoComprobante = DeterminarTipoComprobante(tenant.CondicionIva, clienteCondicionIva);

        // Calcular totales
        var (subtotal, totalIva, total) = CalcularTotales(request.Detalles, tipoComprobante);

        // Crear comprobante
        var comprobante = new Comprobante
        {
            TenantId = tenantId,
            PuntoVentaId = request.PuntoVentaId,
            ClienteId = request.ClienteId,
            TipoComprobante = tipoComprobante,
            Fecha = request.Fecha,
            ClienteTipoDoc = clienteTipoDoc.FromDescription<TipoDocumento>(),
            ClienteNumeroDoc = clienteNumeroDoc,
            ClienteRazonSocial = clienteRazonSocial,
            ClienteCondicionIva = clienteCondicionIva,
            ClienteDomicilio = clienteDomicilio,
            MonedaId = request.MonedaId ?? await GetDefaultMonedaIdAsync(ct),
            TipoCambio = request.TipoCambio,
            Subtotal = subtotal,
            TotalIva = totalIva,
            Total = total,
            Observaciones = request.Observaciones,
            Estado = EstadoComprobante.BORRADOR
        };

        // Agregar detalles
        var orden = 1;
        foreach (var detalle in request.Detalles)
        {
            var comprobanteDetalle = new ComprobanteDetalle
            {
                Orden = orden++,
                ProductoId = detalle.ProductoId,
                Codigo = detalle.Codigo,
                Descripcion = detalle.Descripcion!,
                Cantidad = detalle.Cantidad,
                UnidadMedida = string.IsNullOrWhiteSpace(detalle.UnidadMedida) ? UnidadMedida.UN : detalle.UnidadMedida.FromDescription<UnidadMedida>(),
                PrecioUnitario = detalle.PrecioUnitario,
                DescuentoPct = detalle.DescuentoPct ?? 0,
                AlicuotaIva = detalle.AlicuotaIva ?? 21m
            };
            
            // Calcular subtotal y montos de la línea
            var subtotalLinea = detalle.Cantidad * detalle.PrecioUnitario * (1 - comprobanteDetalle.DescuentoPct / 100);
            comprobanteDetalle.Subtotal = subtotalLinea;
            comprobanteDetalle.MontoIva = tipoComprobante.ToString().EndsWith("A") 
                ? subtotalLinea * comprobanteDetalle.AlicuotaIva / 100 
                : 0;
            comprobanteDetalle.Total = subtotalLinea + comprobanteDetalle.MontoIva;
            
            comprobante.Detalles.Add(comprobanteDetalle);
        }

        await _unitOfWork.Comprobantes.AddAsync(comprobante, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        // Emitir con ARCA (si no es remito)
        if (tipoComprobante != TipoComprobante.RX)
        {
            try
            {
                var comprobanteArca = MapToComprobanteParaEmitir(comprobante);
                var resultado = await _arcaService.EmitirComprobanteAsync(tenantId, comprobanteArca, ct);

                if (resultado.Exitoso)
                {
                    comprobante.NumeroComprobante = resultado.NumeroComprobante;
                    comprobante.CAE = resultado.CAE;
                    comprobante.CAEVencimiento = resultado.CAEVencimiento.HasValue ? DateOnly.FromDateTime(resultado.CAEVencimiento.Value) : null;
                    comprobante.Estado = EstadoComprobante.EMITIDA;
                }
                else
                {
                    comprobante.Estado = EstadoComprobante.ERROR;
                    comprobante.ErrorMensaje = resultado.ErrorMensaje;
                }
                
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error emitiendo comprobante con ARCA");
                comprobante.Estado = EstadoComprobante.ERROR;
                comprobante.ErrorMensaje = ex.Message;
                await _unitOfWork.SaveChangesAsync(ct);
            }
        }

        return new ComprobanteEmitidoResponse(
            comprobante.Id,
            comprobante.TipoComprobante.ToString(),
            comprobante.NumeroComprobante.HasValue ? comprobante.NumeroComprobante.Value : 0,
            FormatearNumeroComprobante(comprobante.TipoComprobante, puntoVenta.Numero, comprobante.NumeroComprobante),
            comprobante.Fecha,
            comprobante.Total,
            comprobante.CAE,
            comprobante.CAEVencimiento,
            comprobante.Estado.ToString(),
            $"/comprobantes/{comprobante.Id}/pdf");
    }

    public async Task<byte[]> GetPdfAsync(Guid id, CancellationToken ct = default)
    {
        var comprobante = await _unitOfWork.Comprobantes.GetByIdAsync(id, ct);
        
        if (comprobante == null || comprobante.TenantId != _currentUser.TenantId)
            throw new NotFoundException("Comprobante", id);

        var pdfData = MapToComprobantePdfData(comprobante);
        return await _pdfService.GenerarComprobantePdfAsync(pdfData, ct);
    }

    public async Task<EnviarEmailResponse> EnviarEmailAsync(
        Guid id, EnviarEmailRequest? request = null, CancellationToken ct = default)
    {
        var comprobante = await _unitOfWork.Comprobantes.GetByIdAsync(id, ct);
        
        if (comprobante == null || comprobante.TenantId != _currentUser.TenantId)
            throw new NotFoundException("Comprobante", id);

        if (comprobante.Estado == EstadoComprobante.BORRADOR || comprobante.Estado == EstadoComprobante.ERROR)
            throw new ValidationException("INVALID_STATE", "No se puede enviar un comprobante en estado borrador o error");

        var email = request?.Email ?? comprobante.Cliente?.Email;
        if (string.IsNullOrEmpty(email))
            throw new ValidationException("EMAIL_REQUIRED", "No se especificó email y el cliente no tiene email registrado");

        var pdfData = MapToComprobantePdfData(comprobante);
        var pdf = await _pdfService.GenerarComprobantePdfAsync(pdfData, ct);
        
        await _emailService.EnviarComprobanteAsync(email, comprobante.ClienteRazonSocial, comprobante.TipoComprobante.GetDescription(), comprobante.NumeroComprobante.ToString()??"", pdf, request?.Mensaje, ct);

        comprobante.Estado = EstadoComprobante.ENVIADA;
        await _unitOfWork.SaveChangesAsync(ct);

        return new EnviarEmailResponse("Email enviado correctamente", "ENVIADA");
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var comprobante = await _unitOfWork.Comprobantes.GetByIdAsync(id, ct);
        
        if (comprobante == null || comprobante.TenantId != _currentUser.TenantId)
            throw new NotFoundException("Comprobante", id);

        if (comprobante.Estado != EstadoComprobante.BORRADOR && comprobante.Estado != EstadoComprobante.ERROR)
            throw new ValidationException("INVALID_STATE", "Solo se pueden eliminar comprobantes en estado borrador o error");

        await _unitOfWork.Comprobantes.DeleteAsync(comprobante, ct);
        await _unitOfWork.SaveChangesAsync(ct);
    }

    private TipoComprobante DeterminarTipoComprobante(CondicionIva emisor, CondicionIva receptor)
    {
        return (emisor, receptor) switch
        {
            (CondicionIva.RI, CondicionIva.RI) => TipoComprobante.FA,
            (CondicionIva.RI, _) => TipoComprobante.FB,
            (CondicionIva.MO, _) => TipoComprobante.FC,
            (CondicionIva.EX, _) => TipoComprobante.FC,
            _ => TipoComprobante.FC
        };
    }

    private (decimal subtotal, decimal totalIva, decimal total) CalcularTotales(
        IEnumerable<EmitirDetalleRequest> detalles, TipoComprobante tipo)
    {
        decimal subtotal = 0;
        decimal totalIva = 0;

        foreach (var detalle in detalles)
        {
            var subtotalLinea = detalle.Cantidad * detalle.PrecioUnitario * (1 - (detalle.DescuentoPct ?? 0) / 100);
            subtotal += subtotalLinea;
            
            if (tipo.ToString().EndsWith("A"))
            {
                totalIva += subtotalLinea * (detalle.AlicuotaIva ?? 21) / 100;
            }
        }

        return (subtotal, totalIva, subtotal + totalIva);
    }

    private string FormatearNumeroComprobante(TipoComprobante tipo, int puntoVenta, long? numero)
    {
        var letra = tipo.ToString().Last();
        return $"{letra} {puntoVenta:D4}-{numero:D8}";
    }

    private async Task<Guid> GetDefaultMonedaIdAsync(CancellationToken ct)
    {
        var moneda = await Task.FromResult(_unitOfWork.Monedas.Query().FirstOrDefault(m => m.IsDefault));
        return moneda?.Id ?? throw new ValidationException("MONEDA_NOT_FOUND", "No se encontró moneda por defecto");
    }

// =============================================================================
// AGREGAR ESTOS MÉTODOS PRIVADOS AL FINAL DE ComprobanteService.cs
// (antes del cierre de la clase)
// =============================================================================

#region Métodos de Mapeo

/// <summary>
/// Mapea un Comprobante a ComprobanteParaEmitir para enviar a ARCA
/// </summary>
private ComprobanteParaEmitir MapToComprobanteParaEmitir(Comprobante comprobante)
{
    // Determinar concepto (1=Productos, 2=Servicios, 3=Ambos)
    // Por defecto usamos 1 (Productos)
    var concepto = 1;

    // Agrupar detalles por alÃ­cuota para ARCA
    var detallesIva = comprobante.Detalles
        .Where(d => d.AlicuotaIva > 0)
        .GroupBy(d => d.AlicuotaIva)
        .Select(g => new DetalleIvaArca(
            IdAlicuota: GetCodigoAlicuotaArca(g.Key),
            BaseImponible: g.Sum(d => d.Subtotal),
            Importe: g.Sum(d => d.MontoIva)
        ))
        .ToList();

    // Calcular importes exentos y no gravados
    // Exento: Items con alícuota IVA = 0%
    var importeExento = comprobante.Detalles
        .Where(d => d.Gravamen == TipoGravamen.Exento)
        .Sum(d => d.Subtotal);

    // No Gravado: Operaciones no alcanzadas por IVA (exportaciones, etc.)
    var importeNoGravado = comprobante.Detalles
        .Where(d => d.Gravamen == TipoGravamen.NoGravado)
        .Sum(d => d.Subtotal);

    // Comprobante asociado para NC/ND
    ComprobanteAsociadoArca? comprobanteAsociado = null;
    if (comprobante.ComprobanteRel != null && comprobante.EsNotaCreditoDebito)
    {
        comprobanteAsociado = new ComprobanteAsociadoArca(
            Tipo: GetCodigoTipoComprobanteArca(comprobante.ComprobanteRel.TipoComprobante),
            PuntoVenta: comprobante.ComprobanteRel.PuntoVenta?.Numero ?? 1,
            Numero: comprobante.ComprobanteRel.NumeroComprobante ?? 0,
            Cuit: comprobante.Tenant?.Cuit ?? "",
            Fecha: comprobante.ComprobanteRel.Fecha
        );
    }

    return new ComprobanteParaEmitir(
        PuntoVenta: comprobante.PuntoVenta?.Numero ?? 1,
        Tipo: GetCodigoTipoComprobanteArca(comprobante.TipoComprobante),
        Fecha: comprobante.Fecha,
        DocTipoCliente: GetCodigoTipoDocumentoArca(comprobante.ClienteTipoDoc),
        DocNumeroCliente: comprobante.ClienteNumeroDoc,
        Concepto: concepto,
        ImporteTotal: comprobante.Total,
        ImporteNeto: comprobante.Subtotal,
        ImporteIva: comprobante.TotalIva,
        ImporteExento: importeExento,
        ImporteNoGravado: importeNoGravado,
        MonedaCodigo: comprobante.Moneda?.Codigo ?? "PES",
        TipoCambio: comprobante.TipoCambio,
        DetallesIva: detallesIva,
        ComprobanteAsociado: comprobanteAsociado
    );
}

/// <summary>
/// Mapea un Comprobante a ComprobantePdfData para generar PDF
/// </summary>
private ComprobantePdfData MapToComprobantePdfData(Comprobante comprobante)
{
    var detalles = comprobante.Detalles
        .OrderBy(d => d.Orden)
        .Select(d => new DetallePdfData(
            Codigo: d.Codigo,
            Descripcion: d.Descripcion,
            Cantidad: d.Cantidad,
            UnidadMedida: d.UnidadMedida.GetDescription(),
            PrecioUnitario: d.PrecioUnitario,
            DescuentoPct: d.DescuentoPct,
            Subtotal: d.Subtotal,
            AlicuotaIva: d.AlicuotaIva,
            MontoIva: d.MontoIva,
            Total: d.Total
        ))
        .ToList();

    // Comprobante relacionado para NC/ND
    ComprobanteRelacionadoPdfData? comprobanteRelacionado = null;
    if (comprobante.ComprobanteRel != null)
    {
        comprobanteRelacionado = new ComprobanteRelacionadoPdfData(
            Tipo: comprobante.ComprobanteRel.TipoComprobante.GetDescription(),
            PuntoVenta: comprobante.ComprobanteRel.PuntoVenta?.Numero ?? 1,
            Numero: comprobante.ComprobanteRel.NumeroComprobante ?? 0,
            Fecha: comprobante.ComprobanteRel.Fecha
        );
    }

    // Generar URL del QR para ARCA
    var qrUrl = GenerarQrUrl(comprobante);

    return new ComprobantePdfData(
        // Datos del emisor
        EmisorCuit: comprobante.Tenant?.Cuit ?? "",
        EmisorRazonSocial: comprobante.Tenant?.RazonSocial ?? "",
        EmisorNombreFantasia: comprobante.Tenant?.NombreFantasia,
        EmisorCondicionIva: comprobante.Tenant?.CondicionIva.GetDescription() ?? "",
        EmisorDomicilio: comprobante.Tenant?.Domicilio ?? "",
        EmisorInicioActividades: comprobante.Tenant?.FechaInicioActividades.ToDateTime(TimeOnly.MinValue) ?? DateTime.MinValue,
        EmisorLogo: comprobante.Tenant?.Logo,
        
        // Datos del comprobante
        TipoComprobante: comprobante.TipoComprobante.ToString(),
        TipoComprobanteDescripcion: comprobante.TipoComprobante.GetDescription(),
        PuntoVenta: comprobante.PuntoVenta?.Numero ?? 1,
        Numero: comprobante.NumeroComprobante ?? 0,
        Fecha: comprobante.Fecha,
        
        // Datos del cliente
        ClienteTipoDoc: comprobante.ClienteTipoDoc.GetDescription(),
        ClienteNumeroDoc: comprobante.ClienteNumeroDoc,
        ClienteRazonSocial: comprobante.ClienteRazonSocial,
        ClienteCondicionIva: comprobante.ClienteCondicionIva.GetDescription(),
        ClienteDomicilio: comprobante.ClienteDomicilio,
        
        // Detalles
        Detalles: detalles,
        
        // Totales
        Subtotal: comprobante.Subtotal,
        TotalIva: comprobante.TotalIva,
        Total: comprobante.Total,
        MonedaSimbolo: comprobante.Moneda?.Simbolo ?? "$",
        MonedaCodigo: comprobante.Moneda?.Codigo ?? "ARS",
        TipoCambio: comprobante.TipoCambio,
        
        // CAE
        CAE: comprobante.CAE ?? "",
        CAEVencimiento: comprobante.CAEVencimiento?.ToDateTime(TimeOnly.MinValue) ?? DateTime.MinValue,
        QrUrl: qrUrl,
        
        // Otros
        Observaciones: comprobante.Observaciones,
        ComprobanteRelacionado: comprobanteRelacionado
    );
}

/// <summary>
/// Obtiene el código de alícuota IVA para ARCA
/// </summary>
private static int GetCodigoAlicuotaArca(decimal alicuota)
{
    return alicuota switch
    {
        0m => 3,      // No gravado
        10.5m => 4,   // 10.5%
        21m => 5,     // 21%
        27m => 6,     // 27%
        5m => 8,      // 5%
        2.5m => 9,    // 2.5%
        _ => 5        // Por defecto 21%
    };
}

/// <summary>
/// Obtiene el código de tipo de comprobante para ARCA
/// </summary>
private static int GetCodigoTipoComprobanteArca(TipoComprobante tipo)
{
    return tipo switch
    {
        TipoComprobante.FA => 1,
        TipoComprobante.FB => 6,
        TipoComprobante.FC => 11,
        TipoComprobante.NCA => 3,
        TipoComprobante.NCB => 8,
        TipoComprobante.NCC => 13,
        TipoComprobante.NDA => 2,
        TipoComprobante.NDB => 7,
        TipoComprobante.NDC => 12,
        _ => 1
    };
}

/// <summary>
/// Obtiene el código de tipo de documento para ARCA
/// </summary>
private static int GetCodigoTipoDocumentoArca(TipoDocumento tipo) => tipo switch
{
    TipoDocumento.CUIT => 80,
    TipoDocumento.CUIL => 86,
    TipoDocumento.DNI => 96,
    _ => 99 // Por defecto, sin identificar
};

/// <summary>
/// Genera la URL del código QR para ARCA
/// </summary>
private string GenerarQrUrl(Comprobante comprobante)
{
    if (string.IsNullOrEmpty(comprobante.CAE))
        return "";

    // Formato de datos para el QR de ARCA
    var datos = new
    {
        ver = 1,
        fecha = comprobante.Fecha.ToString("yyyy-MM-dd"),
        cuit = long.Parse(comprobante.Tenant?.Cuit?.Replace("-", "") ?? "0"),
        ptoVta = comprobante.PuntoVenta?.Numero ?? 1,
        tipoCmp = GetCodigoTipoComprobanteArca(comprobante.TipoComprobante),
        nroCmp = comprobante.NumeroComprobante ?? 0,
        importe = comprobante.Total,
        moneda = comprobante.Moneda?.Codigo ?? "PES",
        ctz = comprobante.TipoCambio,
        tipoDocRec = GetCodigoTipoDocumentoArca(comprobante.ClienteTipoDoc),
        nroDocRec = long.Parse(comprobante.ClienteNumeroDoc.Replace("-", "")),
        tipoCodAut = "E", // CAE
        codAut = long.Parse(comprobante.CAE)
    };

    var json = System.Text.Json.JsonSerializer.Serialize(datos);
    var base64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(json));
    
    return $"https://www.afip.gob.ar/fe/qr/?p={base64}";
}

#endregion


// =============================================================================
// TAMBIÉN DEBES MODIFICAR ESTAS LÍNEAS EN ComprobanteService.cs:
// =============================================================================

// CAMBIO 1: En el método EmitirAsync (~línea 206 del archivo original)
// Cambiar de:
//     var resultado = await _arcaService.EmitirComprobanteAsync(tenantId, comprobante, ct);
// A:
//     var comprobanteArca = MapToComprobanteParaEmitir(comprobante);
//     var resultado = await _arcaService.EmitirComprobanteAsync(tenantId, comprobanteArca, ct);

// CAMBIO 2: En el método GetPdfAsync (~línea 252 del archivo original)
// Cambiar de:
//     return await _pdfService.GenerarComprobantePdfAsync(comprobante, ct);
// A:
//     var pdfData = MapToComprobantePdfData(comprobante);
//     return await _pdfService.GenerarComprobantePdfAsync(pdfData, ct);

// CAMBIO 3: En el método EnviarEmailAsync (~línea 270 del archivo original)
// Cambiar de:
//     var pdf = await _pdfService.GenerarComprobantePdfAsync(comprobante, ct);
// A:
//     var pdfData = MapToComprobantePdfData(comprobante);
//     var pdf = await _pdfService.GenerarComprobantePdfAsync(pdfData, ct);

}
