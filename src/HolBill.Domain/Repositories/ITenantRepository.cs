using HolBill.Domain.Entities;

namespace HolBill.Domain.Repositories;

/// <summary>
/// Repositorio específico para Tenants.
/// </summary>
public interface ITenantRepository : IRepository<Tenant>
{
    /// <summary>
    /// Obtiene un tenant por CUIT
    /// </summary>
    Task<Tenant?> GetByCuitAsync(string cuit, CancellationToken ct = default);

    /// <summary>
    /// Verifica si existe un tenant con el CUIT especificado
    /// </summary>
    Task<bool> ExisteCuitAsync(string cuit, Guid? excludeId = null, CancellationToken ct = default);

    /// <summary>
    /// Obtiene un tenant con su plan
    /// </summary>
    Task<Tenant?> GetWithPlanAsync(Guid tenantId, CancellationToken ct = default);

    /// <summary>
    /// Obtiene un tenant con sus usuarios
    /// </summary>
    Task<Tenant?> GetWithUsersAsync(Guid tenantId, CancellationToken ct = default);

    /// <summary>
    /// Obtiene un tenant con sus puntos de venta
    /// </summary>
    Task<Tenant?> GetWithPuntosVentaAsync(Guid tenantId, CancellationToken ct = default);
}
