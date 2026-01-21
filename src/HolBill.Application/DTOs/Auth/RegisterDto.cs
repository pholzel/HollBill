namespace HolBill.Application.DTOs.Auth;

/// <summary>
/// Request para registro de nuevo usuario y tenant
/// </summary>
public record RegisterRequest
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string Nombre { get; init; } = string.Empty;
    public TenantRegistroRequest Tenant { get; init; } = new();
}

/// <summary>
/// Datos del tenant para registro
/// </summary>
public record TenantRegistroRequest
{
    public string Cuit { get; init; } = string.Empty;
    public string RazonSocial { get; init; } = string.Empty;
    public string CondicionIva { get; init; } = string.Empty;
    public string Domicilio { get; init; } = string.Empty;
    public string? NombreFantasia { get; init; }
    public string? Localidad { get; init; }
    public string? Provincia { get; init; }
    public string? CodigoPostal { get; init; }
    public string? Email { get; init; }
    public string? Telefono { get; init; }
    public DateOnly FechaInicioActividades { get; init; }
}

/// <summary>
/// Response del registro
/// </summary>
public record RegisterResponse(
    Guid Id,
    string Email,
    string Nombre,
    Guid TenantId,
    string Message
);
