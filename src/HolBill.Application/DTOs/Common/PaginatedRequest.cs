namespace HolBill.Application.DTOs.Common;

/// <summary>
/// Request base para consultas paginadas
/// </summary>
public record PaginatedRequest
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string? SortBy { get; init; }
    public string SortOrder { get; init; } = "asc";
    
    /// <summary>
    /// Calcula el número de registros a saltar para la paginación
    /// </summary>
    public int Skip => (Page - 1) * PageSize;
    
    /// <summary>
    /// Indica si el orden es descendente
    /// </summary>
    public bool IsDescending => SortOrder.Equals("desc", StringComparison.OrdinalIgnoreCase);
}
