using HolBill.Domain.Entities;
using HolBill.Domain.Repositories;
using HolBill.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace HolBill.Infrastructure.Data.Repositories;

/// <summary>
/// Implementación del repositorio de planes/límites.
/// </summary>
public class PlanLimitRepository : Repository<PlanLimit>, IPlanLimitRepository
{
    public PlanLimitRepository(HolBillDbContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<PlanLimit?> GetByCodigoAsync(string codigo, CancellationToken ct = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(p => p.Codigo == codigo, ct);
    }

    /// <inheritdoc />
    public async Task<bool> ExisteCodigoAsync(
        string codigo, 
        Guid? excludeId = null, 
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(p => p.Codigo == codigo);

        if (excludeId.HasValue)
        {
            query = query.Where(p => p.Id != excludeId.Value);
        }

        return await query.AnyAsync(ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<PlanLimit>> GetActivosAsync(CancellationToken ct = default)
    {
        return await _dbSet
            .Where(p => p.IsActive)
            .OrderBy(p => p.Precio)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<PlanLimit?> GetGratuitoAsync(CancellationToken ct = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(p => p.Codigo == "FREE" && p.IsActive, ct);
    }

    /// <inheritdoc />
    public async Task<PlanLimit?> GetPlanGratuitoAsync(CancellationToken ct = default)
    {
        return await GetGratuitoAsync(ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<PlanLimit>> GetAllOrderedByPrecioAsync(CancellationToken ct = default)
    {
        return await _dbSet
            .OrderBy(p => p.Precio)
            .ToListAsync(ct);
    }
}
