using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HolBill.Api.Controllers;

/// <summary>
/// Controller base para endpoints autenticados
/// </summary>
[ApiController]
[Authorize]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    /// <summary>
    /// ID del usuario actual
    /// </summary>
    protected Guid CurrentUserId => Guid.Parse(
        User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString()
    );

    /// <summary>
    /// ID del tenant actual
    /// </summary>
    protected Guid CurrentTenantId => Guid.Parse(
        User.FindFirst("tenantId")?.Value ?? Guid.Empty.ToString()
    );

    /// <summary>
    /// Rol del usuario actual
    /// </summary>
    protected string CurrentUserRole => User.FindFirst(ClaimTypes.Role)?.Value ?? "USER";

    /// <summary>
    /// Verifica si el usuario tiene uno de los roles especificados
    /// </summary>
    protected bool HasRole(params string[] roles) => roles.Any(r => User.IsInRole(r));
}
