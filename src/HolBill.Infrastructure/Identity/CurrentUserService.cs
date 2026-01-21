using System.Security.Claims;
using HolBill.Application.Interfaces;
using HolBill.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace HolBill.Infrastructure.Identity;

/// <summary>
/// Implementación del servicio de usuario actual usando HttpContext.
/// </summary>
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <inheritdoc />
    public bool IsAuthenticated => 
        _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

    /// <inheritdoc />
    public Guid UserId
    {
        get
        {
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            return Guid.TryParse(userId, out var id) ? id : Guid.Empty;
        }
    }

    /// <inheritdoc />
    public Guid TenantId
    {
        get
        {
            var tenantId = _httpContextAccessor.HttpContext?.User?
                .FindFirst("tenantId")?.Value;
            
            return Guid.TryParse(tenantId, out var id) ? id : Guid.Empty;
        }
    }

    /// <inheritdoc />
    public string Rol
    {
        get
        {
            var role = _httpContextAccessor.HttpContext?.User?
                .FindFirst(ClaimTypes.Role)?.Value;
            
            return role ?? RolUsuario.USER.ToString();
        }
    }

    /// <inheritdoc />
    public string Email => 
        _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
}
