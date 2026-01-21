using HolBill.Domain.Entities;

namespace HolBill.Domain.Repositories;

/// <summary>
/// Repositorio específico para Users.
/// </summary>
public interface IUserRepository : IRepository<User>
{
    /// <summary>
    /// Obtiene un usuario por email (global, no por tenant)
    /// </summary>
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);

    /// <summary>
    /// Verifica si existe un usuario con el email especificado
    /// </summary>
    Task<bool> ExisteEmailAsync(string email, Guid? excludeId = null, CancellationToken ct = default);

    /// <summary>
    /// Obtiene un usuario por token de verificación de email
    /// </summary>
    Task<User?> GetByTokenVerificacionAsync(string token, CancellationToken ct = default);

    /// <summary>
    /// Obtiene un usuario por token de recuperación de contraseña
    /// </summary>
    Task<User?> GetByTokenRecuperacionAsync(string token, CancellationToken ct = default);

    /// <summary>
    /// Obtiene un usuario por refresh token
    /// </summary>
    Task<User?> GetByRefreshTokenAsync(string refreshToken, CancellationToken ct = default);

    /// <summary>
    /// Cuenta los usuarios de un tenant
    /// </summary>
    Task<int> CountByTenantAsync(Guid tenantId, CancellationToken ct = default);

    /// <summary>
    /// Obtiene todos los usuarios de un tenant
    /// </summary>
    Task<IEnumerable<User>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default);

    /// <summary>
    /// Obtiene un usuario con su tenant
    /// </summary>
    Task<User?> GetWithTenantAsync(Guid userId, CancellationToken ct = default);
}
