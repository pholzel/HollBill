using HolBill.Application.DTOs.Common;

namespace HolBill.Application.DTOs.Clientes;

/// <summary>
/// DTO completo de cliente
/// </summary>
public record ClienteDto
{
    public Guid Id { get; init; }
    public string TipoDocumento { get; init; } = string.Empty;
    public string NumeroDocumento { get; init; } = string.Empty;
    public string RazonSocial { get; init; } = string.Empty;
    public string CondicionIva { get; init; } = string.Empty;
    public string? Domicilio { get; init; }
    public string? Localidad { get; init; }
    public string? Provincia { get; init; }
    public string? CodigoPostal { get; init; }
    public string? Email { get; init; }
    public string? Telefono { get; init; }
    public decimal? DescuentoPct { get; init; }
    public string? Notas { get; init; }
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

/// <summary>
/// DTO resumido para listados
/// </summary>
public record ClienteListDto
{
    public Guid Id { get; init; }
    public string TipoDocumento { get; init; } = string.Empty;
    public string NumeroDocumento { get; init; } = string.Empty;
    public string RazonSocial { get; init; } = string.Empty;
    public string CondicionIva { get; init; } = string.Empty;
    public string? Email { get; init; }
    public string? Telefono { get; init; }
    public decimal? DescuentoPct { get; init; }
    public bool IsActive { get; init; }
}

/// <summary>
/// Request para crear cliente
/// </summary>
public record CreateClienteRequest
{
    public string TipoDocumento { get; init; } = string.Empty;
    public string NumeroDocumento { get; init; } = string.Empty;
    public string RazonSocial { get; init; } = string.Empty;
    public string? NombreFantasia { get; init; }
    public string CondicionIva { get; init; } = string.Empty;
    public string? Domicilio { get; init; }
    public string? Localidad { get; init; }
    public string? Provincia { get; init; }
    public string? CodigoPostal { get; init; }
    public string? Email { get; init; }
    public string? Telefono { get; init; }
    public decimal? DescuentoPct { get; init; }
    public string? Notas { get; init; }
}

/// <summary>
/// Request para actualizar cliente (igual que crear)
/// </summary>
public record UpdateClienteRequest : CreateClienteRequest;

/// <summary>
/// Request con filtros para listar clientes
/// </summary>
public record ClienteFilterRequest : PaginatedRequest
{
    public string? Search { get; init; }
    public string? CondicionIva { get; init; }
    public bool? IsActive { get; init; }
}
