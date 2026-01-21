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
}

/// <summary>
/// DTO de datos del cliente en comprobante (snapshot)
/// </summary>
public record ClienteComprobanteDto
{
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