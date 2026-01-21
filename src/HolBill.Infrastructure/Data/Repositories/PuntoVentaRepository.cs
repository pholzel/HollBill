using HolBill.Domain.Entities;
using HolBill.Domain.Repositories;
using HolBill.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace HolBill.Infrastructure.Data.Repositories;

/// <summary>
/// Implementación del repositorio de puntos de venta.
/// </summary>
public class PuntoVentaRepository : Repository<PuntoVenta>, IPuntoVentaRepository
{
    public PuntoVentaRepository(HolBillDbContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<PuntoVenta?> GetByNumeroAsync(
        Guid tenantId, 
        int numero, 
        CancellationToken ct = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(pv => 
                pv.TenantId == tenantId && 
                pv.Numero == numero, ct);
    }

    /// <inheritdoc />
    public async Task<bool> ExisteNumeroAsync(
        Guid tenantId, 
        int numero, 
        Guid? excludeId = null, 
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(pv => 
            pv.TenantId == tenantId && 
            pv.Numero == numero);

        if (excludeId.HasValue)
        {
            query = query.Where(pv => pv.Id != excludeId.Value);
        }

        return await query.AnyAsync(ct);
    }

    /// <inheritdoc />
    public async Task<PuntoVenta?> GetDefaultAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(pv => 
                pv.TenantId == tenantId && 
                pv.IsDefault && 
                pv.IsActive, ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<PuntoVenta>> GetByTenantAsync(
        Guid tenantId, 
        bool includeInactive = false, 
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(pv => pv.TenantId == tenantId);

        if (!includeInactive)
        {
            query = query.Where(pv => pv.IsActive);
        }

        return await query
            .OrderBy(pv => pv.Numero)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<int> CountByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await _dbSet
            .CountAsync(pv => pv.TenantId == tenantId && !pv.IsDeleted, ct);
    }

    /// <inheritdoc />
    public async Task<int> CountActiveByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await _dbSet
            .CountAsync(pv => pv.TenantId == tenantId && pv.IsActive && !pv.IsDeleted, ct);
    }

    /// <inheritdoc />
    public async Task<bool> TieneComprobantesAsync(Guid puntoVentaId, CancellationToken ct = default)
    {
        return await _context.Comprobantes
            .AnyAsync(c => c.PuntoVentaId == puntoVentaId, ct);
    }

    public async Task<IEnumerable<PuntoVenta>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await _dbSet
            .Where(p => p.TenantId == tenantId && !p.IsDeleted)
            .OrderBy(p => p.Numero)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<PuntoVenta>> GetActivosByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await _dbSet
            .Where(p => p.TenantId == tenantId && p.IsActive && !p.IsDeleted)
            .OrderBy(p => p.Numero)
            .ToListAsync(ct);
    }    
    
    /// <inheritdoc />
    public async Task ClearDefaultAsync(Guid tenantId, CancellationToken ct = default)
    {
        var puntosVentaDefault = await _dbSet
            .Where(pv => pv.TenantId == tenantId && pv.IsDefault)
            .ToListAsync(ct);

        foreach (var pv in puntosVentaDefault)
        {
            pv.IsDefault = false;
        }
    }
}
