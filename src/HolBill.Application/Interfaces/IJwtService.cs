using System.Security.Claims;
using HolBill.Domain.Entities;

namespace HolBill.Application.Interfaces;

/// <summary>
/// Servicio para generación y validación de tokens JWT.
/// </summary>
public interface IJwtService
{
    /// <summary>
    /// Genera un access token para el usuario.
    /// </summary>
    string GenerateAccessToken(User user, Tenant tenant);

    /// <summary>
    /// Genera un refresh token.
    /// </summary>
    string GenerateRefreshToken();

    /// <summary>
    /// Valida un access token y retorna los claims.
    /// </summary>
    ClaimsPrincipal? ValidateToken(string token);

    /// <summary>
    /// Obtiene el ID de usuario de un token.
    /// </summary>
    Guid? GetUserIdFromToken(string token);

    /// <summary>
    /// Obtiene el ID de tenant de un token.
    /// </summary>
    Guid? GetTenantIdFromToken(string token);
}
