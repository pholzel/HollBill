using HolBill.Domain.Entities;
using HolBill.Domain.Repositories;
using HolBill.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace HolBill.Infrastructure.Data.Repositories;

/// <summary>
/// Implementación del repositorio de detalles de comprobante.
/// </summary>
public class ComprobanteDetalleRepository : Repository<ComprobanteDetalle>, IComprobanteDetalleRepository
{
    public ComprobanteDetalleRepository(HolBillDbContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ComprobanteDetalle>> GetByComprobanteAsync(
        Guid comprobanteId, 
        CancellationToken ct = default)
    {
        return await _dbSet
            .Where(d => d.ComprobanteId == comprobanteId)
            .OrderBy(d => d.Orden)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task DeleteByComprobanteAsync(Guid comprobanteId, CancellationToken ct = default)
    {
        var detalles = await _dbSet
            .Where(d => d.ComprobanteId == comprobanteId)
            .ToListAsync(ct);

        _dbSet.RemoveRange(detalles);
    }

    /// <inheritdoc />
    public async Task<int> GetMaxOrdenAsync(Guid comprobanteId, CancellationToken ct = default)
    {
        var maxOrden = await _dbSet
            .Where(d => d.ComprobanteId == comprobanteId)
            .MaxAsync(d => (int?)d.Orden, ct);

        return maxOrden ?? 0;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ComprobanteDetalle>> GetByComprobanteIdAsync(
        Guid comprobanteId, 
        CancellationToken ct = default)
    {
        return await GetByComprobanteAsync(comprobanteId, ct);
    }    
}
