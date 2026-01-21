using HolBill.Application.DTOs.Common;

namespace HolBill.Application.DTOs.Productos;

/// <summary>
/// DTO completo de producto
/// </summary>
public record ProductoDto
{
    public Guid Id { get; init; }
    public string? Codigo { get; init; }
    public string Descripcion { get; init; } = string.Empty;
    public string Tipo { get; init; } = string.Empty;
    public decimal PrecioUnitario { get; init; }
    public Guid MonedaId { get; init; }
    public string MonedaCodigo { get; init; } = "ARS";
    public string UnidadMedida { get; init; } = string.Empty;
    public decimal AlicuotaIva { get; init; }
    public decimal? DescuentoPct { get; init; }
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public IEnumerable<DescuentoCantidadDto> DescuentosCantidad { get; init; } = Enumerable.Empty<DescuentoCantidadDto>();
}

/// <summary>
/// DTO resumido para listados
/// </summary>
public record ProductoListDto
{
    public Guid Id { get; init; }
    public string? Codigo { get; init; }
    public string Descripcion { get; init; } = string.Empty;
    public string Tipo { get; init; } = string.Empty;
    public decimal PrecioUnitario { get; init; }
    public string MonedaCodigo { get; init; } = "ARS";
    public string UnidadMedida { get; init; } = string.Empty;
    public decimal AlicuotaIva { get; init; }
    public decimal? DescuentoPct { get; init; }
    public bool IsActive { get; init; }
}

/// <summary>
/// Request para crear producto
/// </summary>
public record CreateProductoRequest
{
    public string? Codigo { get; init; }
    public string Descripcion { get; init; } = string.Empty;
    public string Tipo { get; init; } = string.Empty;
    public decimal PrecioUnitario { get; init; }
    public Guid? MonedaId { get; init; }
    public string UnidadMedida { get; init; } = string.Empty;
    public decimal AlicuotaIva { get; init; }
    public decimal? DescuentoPct { get; init; }
}

/// <summary>
/// Request para actualizar producto
/// </summary>
public record UpdateProductoRequest : CreateProductoRequest;

/// <summary>
/// Request con filtros para listar productos
/// </summary>
public record ProductoFilterRequest : PaginatedRequest
{
    public string? Search { get; init; }
    public string? Tipo { get; init; }
    public bool? IsActive { get; init; }
}
