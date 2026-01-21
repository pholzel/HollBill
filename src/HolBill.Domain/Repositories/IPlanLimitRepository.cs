using HolBill.Domain.Entities;

namespace HolBill.Domain.Repositories;

/// <summary>
/// Repositorio específico para PlanLimits.
/// </summary>
public interface IPlanLimitRepository : IRepository<PlanLimit>
{
    /// <summary>
    /// Obtiene un plan por código
    /// </summary>
    Task<PlanLimit?> GetByCodigoAsync(string codigo, CancellationToken ct = default);

    /// <summary>
    /// Obtiene el plan gratuito
    /// </summary>
    Task<PlanLimit?> GetPlanGratuitoAsync(CancellationToken ct = default);

    /// <summary>
    /// Obtiene todos los planes activos
    /// </summary>
    Task<IEnumerable<PlanLimit>> GetActivosAsync(CancellationToken ct = default);

    /// <summary>
    /// Obtiene todos los planes ordenados por precio
    /// </summary>
    Task<IEnumerable<PlanLimit>> GetAllOrderedByPrecioAsync(CancellationToken ct = default);
}
