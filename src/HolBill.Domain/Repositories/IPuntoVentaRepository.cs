using HolBill.Domain.Entities;

namespace HolBill.Domain.Repositories;

/// <summary>
/// Repositorio específico para Puntos de Venta.
/// </summary>
public interface IPuntoVentaRepository : IRepository<PuntoVenta>
{
    /// <summary>
    /// Obtiene un punto de venta por número
    /// </summary>
    Task<PuntoVenta?> GetByNumeroAsync(
        Guid tenantId, 
        int numero, 
        CancellationToken ct = default);

    /// <summary>
    /// Verifica si existe un punto de venta con el número especificado
    /// </summary>
    Task<bool> ExisteNumeroAsync(
        Guid tenantId, 
        int numero, 
        Guid? excludeId = null, 
        CancellationToken ct = default);

    /// <summary>
    /// Cuenta los puntos de venta de un tenant (excluyendo eliminados)
    /// </summary>
    Task<int> CountByTenantAsync(Guid tenantId, CancellationToken ct = default);

    /// <summary>
    /// Obtiene el punto de venta por defecto del tenant
    /// </summary>
    Task<PuntoVenta?> GetDefaultAsync(Guid tenantId, CancellationToken ct = default);

    /// <summary>
    /// Obtiene todos los puntos de venta de un tenant (incluyendo inactivos, excluyendo eliminados)
    /// </summary>
    Task<IEnumerable<PuntoVenta>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default);

    /// <summary>
    /// Obtiene todos los puntos de venta activos de un tenant
    /// </summary>
    Task<IEnumerable<PuntoVenta>> GetActivosByTenantAsync(
        Guid tenantId, 
        CancellationToken ct = default);

    /// <summary>
    /// Verifica si el punto de venta tiene comprobantes asociados
    /// </summary>
    Task<bool> TieneComprobantesAsync(Guid puntoVentaId, CancellationToken ct = default);
}
