namespace HolBill.Application.Interfaces;

/// <summary>
/// Servicio para obtener información del usuario autenticado actual.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>
    /// ID del usuario autenticado
    /// </summary>
    Guid UserId { get; }

    /// <summary>
    /// ID del tenant del usuario autenticado
    /// </summary>
    Guid TenantId { get; }

    /// <summary>
    /// Email del usuario autenticado
    /// </summary>
    string Email { get; }

    /// <summary>
    /// Rol del usuario autenticado
    /// </summary>
    string Rol { get; }

    /// <summary>
    /// Indica si el usuario está autenticado
    /// </summary>
    bool IsAuthenticated { get; }
}
