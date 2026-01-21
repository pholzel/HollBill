namespace HolBill.Application.DTOs.Auth;

/// <summary>
/// Request para login
/// </summary>
public record LoginRequest
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}

/// <summary>
/// Response del login exitoso
/// </summary>
public record LoginResponse
{
    public string AccessToken { get; init; } = string.Empty;
    public string RefreshToken { get; init; } = string.Empty;
    public int ExpiresIn { get; init; }
    public UserDto User { get; init; } = new();
    public TenantBasicDto Tenant { get; init; } = default!;
}

/// <summary>
/// Información del usuario autenticado
/// </summary>
public record UserDto
{
    public Guid Id { get; init; }
    public string Email { get; init; } = string.Empty;
    public string Nombre { get; init; } = string.Empty;
    public string Rol { get; init; } = string.Empty;
}

/// <summary>
/// Información básica del tenant (con constructor posicional)
/// </summary>
public record TenantBasicDto(Guid Id, string RazonSocial, string CondicionIva, string Plan);
