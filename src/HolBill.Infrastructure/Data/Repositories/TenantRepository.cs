using HolBill.Domain.Entities;
using HolBill.Domain.Repositories;
using HolBill.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace HolBill.Infrastructure.Data.Repositories;

/// <summary>
/// Implementación del repositorio de tenants.
/// </summary>
public class TenantRepository : Repository<Tenant>, ITenantRepository
{
    public TenantRepository(HolBillDbContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<Tenant?> GetByCuitAsync(string cuit, CancellationToken ct = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(t => t.Cuit == cuit, ct);
    }

    /// <inheritdoc />
    public async Task<bool> ExisteCuitAsync(
        string cuit, 
        Guid? excludeId = null, 
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(t => t.Cuit == cuit);

        if (excludeId.HasValue)
        {
            query = query.Where(t => t.Id != excludeId.Value);
        }

        return await query.AnyAsync(ct);
    }

    /// <inheritdoc />
    public async Task<Tenant?> GetWithPlanAsync(Guid id, CancellationToken ct = default)
    {
        return await _dbSet
            .Include(t => t.Plan)
            .FirstOrDefaultAsync(t => t.Id == id, ct);
    }

    /// <inheritdoc />
    public async Task<Tenant?> GetWithUsersAsync(Guid id, CancellationToken ct = default)
    {
        return await _dbSet
            .Include(t => t.Users.Where(u => !u.IsDeleted))
            .FirstOrDefaultAsync(t => t.Id == id, ct);
    }

    /// <inheritdoc />
    public async Task<PlanLimit?> GetPlanAsync(Guid tenantId, CancellationToken ct = default)
    {
        var tenant = await _dbSet
            .Include(t => t.Plan)
            .FirstOrDefaultAsync(t => t.Id == tenantId, ct);

        return tenant?.Plan;
    }

    /// <inheritdoc />
    public async Task<Tenant?> GetWithPuntosVentaAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await _dbSet
            .Include(t => t.PuntosVenta.Where(p => !p.IsDeleted))
            .FirstOrDefaultAsync(t => t.Id == tenantId, ct);
    }    
}
