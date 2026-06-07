using HolBill.Application.DTOs.Common;
using HolBill.Application.DTOs.Configuracion;
using HolBill.Domain.Enums;

namespace HolBill.Application.DTOs.Comprobantes;

/// <summary>
/// DTO completo de comprobante
/// </summary>
public record ComprobanteDto
{
    public Guid Id { get; init; }
    public string TipoComprobante { get; init; } = string.Empty;
    public long? NumeroComprobante { get; init; }
    public string NumeroFormateado { get; init; } = string.Empty;
    public DateTime Fecha { get; init; }
    public PuntoVentaDto PuntoVenta { get; init; } = null!;
    public ClienteComprobanteDto Cliente { get; init; } = new();
    public IEnumerable<ComprobanteDetalleDto> Detalles { get; init; } = Enumerable.Empty<ComprobanteDetalleDto>();
    public decimal Subtotal { get; init; }
    public decimal TotalIva { get; init; }
    public decimal Total { get; init; }
    public MonedaDto Moneda { get; init; } = new();
    public decimal TipoCambio { get; init; }
    public string? CAE { get; init; }
    public DateTime? CAEVencimiento { get; init; }
    public string Estado { get; init; } = string.Empty;
    public string? ErrorMensaje { get; init; }
    public string? PdfUrl { get; init; }
    public string? Observaciones { get; init; }
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Saldo pendiente después de aplicar NC/ND
    /// </summary>
    public decimal SaldoPendiente { get; init; }

    /// <summary>
    /// Indica si el comprobante ERROR está archivado
    /// </summary>
    public bool IsArchivado { get; init; }

    /// <summary>
    /// Información de situación fiscal (NC/ND aplicadas).
    /// Solo se completa si el comprobante tiene notas asociadas.
    /// </summary>
    public SituacionFiscalDto? SituacionFiscal { get; init; }

    /// <summary>
    /// ID de la factura asociada (solo para remitos que fueron facturados)
    /// </summary>
    public Guid? FacturaId { get; init; }

    /// <summary>
    /// Remitos asociados a esta factura (solo para facturas que incluyen remitos)
    /// </summary>
    public IEnumerable<RemitoAsociadoDto>? RemitosAsociados { get; init; }
}

/// <summary>
/// DTO resumido para listados
/// </summary>
public record ComprobanteListDto
{
    public Guid Id { get; init; }
    public string TipoComprobante { get; init; } = string.Empty;
    public long? NumeroComprobante { get; init; }
    public string NumeroFormateado { get; init; } = string.Empty;
    public DateTime Fecha { get; init; }
    public string ClienteRazonSocial { get; init; } = string.Empty;
    public decimal Total { get; init; }
    public string Estado { get; init; } = string.Empty;
    public string? CAE { get; init; }

    /// <summary>
    /// Saldo pendiente después de NC/ND
    /// </summary>
    public decimal SaldoPendiente { get; init; }

    /// <summary>
    /// Indica si está totalmente anulada (SaldoPendiente = 0 y tiene NC)
    /// </summary>
    public bool EstaTotalmenteAnulada { get; init; }

    /// <summary>
    /// Indica si tiene anulación parcial
    /// </summary>
    public bool TieneAnulacionParcial { get; init; }

    /// <summary>
    /// Indica si el comprobante ERROR está archivado
    /// </summary>
    public bool IsArchivado { get; init; }

    /// <summary>
    /// ID de la factura asociada (solo para remitos que fueron facturados)
    /// </summary>
    public Guid? FacturaId { get; init; }

    /// <summary>
    /// Número formateado de la factura asociada (solo para remitos que fueron facturados)
    /// </summary>
    public string? FacturaNumeroFormateado { get; init; }
}

/// <summary>
/// DTO de datos del cliente en comprobante (snapshot)
/// </summary>
public record ClienteComprobanteDto
{
    public Guid Id { get; init; }
    public string TipoDocumento { get; init; } = string.Empty;
    public string NumeroDocumento { get; init; } = string.Empty;
    public string RazonSocial { get; init; } = string.Empty;
    public string CondicionIva { get; init; } = string.Empty;
    public string? Domicilio { get; init; }
}

/// <summary>
/// DTO de detalle de comprobante
/// </summary>
public record ComprobanteDetalleDto
{
    public Guid Id { get; init; }
    public int Orden { get; init; }
    public Guid? ProductoId { get; init; }  // ← ID del producto (puede ser null si es descripción manual)
    public string? Codigo { get; init; }
    public string Descripcion { get; init; } = string.Empty;
    public decimal Cantidad { get; init; }
    public string UnidadMedida { get; init; } = string.Empty;
    public decimal PrecioUnitario { get; init; }
    public decimal DescuentoPct { get; init; }
    public string? DescuentoOrigen { get; init; }
    public decimal Subtotal { get; init; }
    public decimal AlicuotaIva { get; init; }
    public decimal MontoIva { get; init; }
    public decimal Total { get; init; }
}

/// <summary>
/// DTO de moneda
/// </summary>
public record MonedaDto
{
    public Guid Id { get; init; }
    public string Codigo { get; init; } = string.Empty;
    public string Nombre { get; init; } = string.Empty;
    public string Simbolo { get; init; } = string.Empty;
    public string CodigoArca { get; init; } = string.Empty;
    public bool IsDefault { get; init; }
    public bool IsActive { get; init; }
}

/// <summary>
/// Request para emitir comprobante
/// </summary>
public record EmitirComprobanteRequest
{
    public Guid PuntoVentaId { get; init; }
    public Guid? ClienteId { get; init; }
    public ClienteOcasionalRequest? ClienteOcasional { get; init; }
    public DateTime Fecha { get; init; }
    public Guid? MonedaId { get; init; }
    public decimal TipoCambio { get; init; } = 1;
    public string? Observaciones { get; init; }
    public IEnumerable<EmitirDetalleRequest> Detalles { get; init; } = Enumerable.Empty<EmitirDetalleRequest>();
    public Guid? ComprobanteRelId { get; init; } // Para NC/ND
    public string? TipoComprobante { get; init; } // Solo para NC/ND

    /// <summary>
    /// IDs de remitos a asociar con esta factura (opcional)
    /// </summary>
    public IEnumerable<Guid>? RemitoIds { get; init; }
}

/// <summary>
/// Cliente ocasional (sin guardar en catálogo)
/// </summary>
public record ClienteOcasionalRequest
{
    public string TipoDocumento { get; init; } = string.Empty;
    public string NumeroDocumento { get; init; } = string.Empty;
    public string RazonSocial { get; init; } = string.Empty;
    public string CondicionIva { get; init; } = string.Empty;
    public string? Domicilio { get; init; }
    public bool GuardarCliente { get; init; } = false;
}

/// <summary>
/// Detalle para emisión de comprobante
/// </summary>
public record EmitirDetalleRequest
{
    public Guid? ProductoId { get; init; }
    // Si ProductoId es null, estos campos son requeridos:
    public string? Codigo { get; init; }
    public string? Descripcion { get; init; }
    public string? UnidadMedida { get; init; }
    public decimal? AlicuotaIva { get; init; }
    // Siempre requeridos:
    public decimal Cantidad { get; init; }
    public decimal PrecioUnitario { get; init; }
    public decimal? DescuentoPct { get; init; }
}

/// <summary>
/// Alias para compatibilidad con validadores
/// </summary>
public record ComprobanteDetalleRequest : EmitirDetalleRequest;

/// <summary>
/// Response de emisión exitosa
/// </summary>
public record EmitirComprobanteResponse
{
    public Guid Id { get; init; }
    public string TipoComprobante { get; init; } = string.Empty;
    public long NumeroComprobante { get; init; }
    public string NumeroFormateado { get; init; } = string.Empty;
    public DateTime Fecha { get; init; }
    public decimal Total { get; init; }
    public string? CAE { get; init; }
    public DateTime? CAEVencimiento { get; init; }
    public string Estado { get; init; } = string.Empty;
    public string? PdfUrl { get; init; }
}

/// <summary>
/// Request con filtros para listar comprobantes
/// </summary>
public record ComprobanteFilterRequest : PaginatedRequest
{
    public Guid? ClienteId { get; init; }
    public string? Tipo { get; init; }
    public string? Estado { get; init; }
    public DateTime? FechaDesde { get; init; }
    public DateTime? FechaHasta { get; init; }

    /// <summary>
    /// Incluir comprobantes archivados (ERROR). Por defecto false.
    /// </summary>
    public bool IncluirArchivados { get; init; } = false;

    /// <summary>
    /// Filtrar solo comprobantes totalmente anulados (SaldoPendiente = 0 y tiene NC)
    /// </summary>
    public bool? SoloAnuladas { get; init; }

    /// <summary>
    /// Filtrar solo comprobantes vigentes (SaldoPendiente > 0)
    /// </summary>
    public bool? SoloVigentes { get; init; }
}

/// <summary>
/// Request para enviar comprobante por email
/// </summary>
public record EnviarEmailRequest
{
    public string? Email { get; init; }
    public string? Mensaje { get; init; }
}

/// <summary>
/// DTO resumido de punto de venta para comprobantes
/// </summary>
public record PuntoVentaInfoDto(Guid Id, int Numero);

/// <summary>
/// DTO resumido de cliente para comprobantes
/// </summary>
public record ClienteInfoDto(
    Guid Id,
    TipoDocumento TipoDocumento,
    string NumeroDocumento,
    string RazonSocial,
    string CondicionIva,
    string? Domicilio);

/// <summary>
/// DTO resumido de moneda para comprobantes
/// </summary>
public record MonedaInfoDto(string Codigo, string Simbolo);

/// <summary>
/// Comprobante emitido exitosamente
/// </summary>
public record ComprobanteEmitidoDto
{
    public Guid Id { get; init; }
    public string NumeroFormateado { get; init; } = string.Empty;
    public DateTime Fecha { get; init; }
    public string TipoComprobante { get; init; } = string.Empty;
    public string ClienteRazonSocial { get; init; } = string.Empty;
    public string ClienteCuit { get; init; } = string.Empty;
    public decimal Subtotal { get; init; }
    public decimal TotalIva { get; init; }
    public decimal Total { get; init; }
    public string Estado { get; init; } = string.Empty;
    public string? Cae { get; init; }
    public DateTime? CaeVencimiento { get; init; }
}

/// <summary>
/// Datos de ARCA del comprobante
/// </summary>
public record ComprobanteArcaDto(
    string? Cae,
    DateTime? CaeVencimiento,
    string? CodigoBarras,
    string? QrData,
    DateTime? FechaAutorizacion,
    string? Observaciones
);

/// <summary>
/// Información sobre la situación fiscal del comprobante (NC/ND aplicadas)
/// </summary>
public record SituacionFiscalDto
{
    /// <summary>
    /// Total original del comprobante
    /// </summary>
    public decimal TotalOriginal { get; init; }

    /// <summary>
    /// Suma de totales de todas las NC asociadas
    /// </summary>
    public decimal TotalNotasCredito { get; init; }

    /// <summary>
    /// Suma de totales de todas las ND asociadas
    /// </summary>
    public decimal TotalNotasDebito { get; init; }

    /// <summary>
    /// Saldo pendiente: Total - TotalNC + TotalND
    /// </summary>
    public decimal SaldoPendiente { get; init; }

    /// <summary>
    /// Indica si el comprobante está totalmente anulado (saldo = 0 y tiene NC)
    /// </summary>
    public bool EstaTotalmenteAnulada => SaldoPendiente == 0 && TotalNotasCredito > 0;

    /// <summary>
    /// Indica si tiene anulación parcial (saldo > 0 pero menor al original)
    /// </summary>
    public bool TieneAnulacionParcial => SaldoPendiente > 0 && SaldoPendiente < TotalOriginal;

    /// <summary>
    /// Indica si tiene notas asociadas
    /// </summary>
    public bool TieneNotasAsociadas => NotasCredito.Count > 0 || NotasDebito.Count > 0;

    /// <summary>
    /// Lista de notas de crédito asociadas
    /// </summary>
    public List<NotaAsociadaDto> NotasCredito { get; init; } = new();

    /// <summary>
    /// Lista de notas de débito asociadas
    /// </summary>
    public List<NotaAsociadaDto> NotasDebito { get; init; } = new();
}

/// <summary>
/// DTO resumido de una NC/ND asociada a un comprobante
/// </summary>
public record NotaAsociadaDto
{
    /// <summary>
    /// ID del comprobante NC/ND
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Tipo de comprobante (NCA, NCB, NCC, NDA, NDB, NDC)
    /// </summary>
    public string TipoComprobante { get; init; } = string.Empty;

    /// <summary>
    /// Número formateado (ej: "A 0001-00000001")
    /// </summary>
    public string NumeroFormateado { get; init; } = string.Empty;

    /// <summary>
    /// Fecha de emisión
    /// </summary>
    public DateTime Fecha { get; init; }

    /// <summary>
    /// Total de la nota
    /// </summary>
    public decimal Total { get; init; }

    /// <summary>
    /// Observaciones de la nota
    /// </summary>
    public string? Observaciones { get; init; }
}

/// <summary>
/// DTO resumido de un remito asociado a una factura
/// </summary>
public record RemitoAsociadoDto
{
    /// <summary>
    /// ID del remito
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Número formateado (ej: "X 0001-00000001")
    /// </summary>
    public string NumeroFormateado { get; init; } = string.Empty;

    /// <summary>
    /// Fecha de emisión del remito
    /// </summary>
    public DateTime Fecha { get; init; }

    /// <summary>
    /// Total del remito
    /// </summary>
    public decimal Total { get; init; }

    /// <summary>
    /// Observaciones del remito
    /// </summary>
    public string? Observaciones { get; init; }
}

// ============================================
// DTOs para Remitos
// ============================================

/// <summary>
/// DTO resumido de un remito pendiente de facturar
/// </summary>
public record RemitoPendienteDto
{
    public Guid Id { get; init; }
    public string NumeroFormateado { get; init; } = string.Empty;
    public DateTime Fecha { get; init; }
    public string ClienteRazonSocial { get; init; } = string.Empty;
    public decimal Total { get; init; }
    public string? Observaciones { get; init; }
    public List<RemitoDetalleDto> Detalles { get; init; } = new();
}

/// <summary>
/// DTO de detalle de remito
/// </summary>
public record RemitoDetalleDto
{
    public Guid? ProductoId { get; init; }
    public string Descripcion { get; init; } = string.Empty;
    public decimal Cantidad { get; init; }
    public string UnidadMedida { get; init; } = string.Empty;
    public decimal PrecioUnitario { get; init; }
    public decimal AlicuotaIva { get; init; }
}

/// <summary>
/// Request para facturar remitos
/// </summary>
public record FacturarRemitosRequest
{
    /// <summary>
    /// IDs de los remitos a facturar
    /// </summary>
    public IEnumerable<Guid> RemitoIds { get; init; } = Enumerable.Empty<Guid>();

    /// <summary>
    /// Punto de venta para la factura
    /// </summary>
    public Guid PuntoVentaId { get; init; }

    /// <summary>
    /// Fecha de la factura (por defecto hoy)
    /// </summary>
    public DateTime? Fecha { get; init; }

    /// <summary>
    /// Observaciones para la factura
    /// </summary>
    public string? Observaciones { get; init; }
}