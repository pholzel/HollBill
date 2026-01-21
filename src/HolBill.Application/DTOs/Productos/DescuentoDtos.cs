namespace HolBill.Application.DTOs.Productos;

public record DescuentoCantidadDto(
    Guid Id,
    decimal CantidadMinima,
    decimal DescuentoPct,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record CreateDescuentoCantidadRequest(
    decimal CantidadMinima,
    decimal DescuentoPct
);
