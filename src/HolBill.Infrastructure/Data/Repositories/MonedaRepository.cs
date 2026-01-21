using HolBill.Domain.Entities;
using HolBill.Domain.Repositories;
using HolBill.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace HolBill.Infrastructure.Data.Repositories;

/// <summary>
/// Implementación del repositorio de monedas.
/// </summary>
public class MonedaRepository : Repository<Moneda>, IMonedaRepository
{
    public MonedaRepository(HolBillDbContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<Moneda?> GetByCodigoAsync(string codigo, CancellationToken ct = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(m => m.Codigo == codigo, ct);
    }

    /// <inheritdoc />
    public async Task<bool> ExisteCodigoAsync(
        string codigo, 
        Guid? excludeId = null, 
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(m => m.Codigo == codigo);

        if (excludeId.HasValue)
        {
            query = query.Where(m => m.Id != excludeId.Value);
        }

        return await query.AnyAsync(ct);
    }

    /// <inheritdoc />
    public async Task<Moneda?> GetDefaultAsync(CancellationToken ct = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(m => m.IsDefault && m.IsActive, ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Moneda>> GetActivasAsync(CancellationToken ct = default)
    {
        return await _dbSet
            .Where(m => m.IsActive)
            .OrderByDescending(m => m.IsDefault)
            .ThenBy(m => m.Nombre)
            .ToListAsync(ct);
    }
}
