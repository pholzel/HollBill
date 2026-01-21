namespace HolBill.Application.DTOs.Common;

/// <summary>
/// Response genérico para consultas paginadas
/// </summary>
public record PaginatedResponse<T>
{
    public IEnumerable<T> Data { get; init; } = Enumerable.Empty<T>();
    public PaginationInfo Pagination { get; init; } = new();
}

/// <summary>
/// Información de paginación
/// </summary>
public record PaginationInfo
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public int TotalPages { get; init; }
    public int TotalCount { get; init; }
    
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
    
    public static PaginationInfo Create(int page, int pageSize, int totalCount)
    {
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        return new PaginationInfo
        {
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages,
            TotalCount = totalCount
        };
    }
}
