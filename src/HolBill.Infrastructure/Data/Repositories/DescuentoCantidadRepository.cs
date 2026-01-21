using HolBill.Domain.Entities;
using HolBill.Domain.Repositories;
using HolBill.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace HolBill.Infrastructure.Data.Repositories;

/// <summary>
/// Implementación del repositorio de descuentos por cantidad.
/// </summary>
public class DescuentoCantidadRepository : Repository<DescuentoCantidad>, IDescuentoCantidadRepository
{
    public DescuentoCantidadRepository(HolBillDbContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<IEnumerable<DescuentoCantidad>> GetByProductoIdAsync(
        Guid productoId, 
        CancellationToken ct = default)
    {
        return await _dbSet
            .Where(d => d.ProductoId == productoId)
            .OrderBy(d => d.CantidadMinima)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<DescuentoCantidad?> GetAplicableAsync(
        Guid productoId, 
        decimal cantidad, 
        CancellationToken ct = default)
    {
        // Obtener el descuento con la cantidad mínima más alta que sea <= cantidad solicitada
        return await _dbSet
            .Where(d => d.ProductoId == productoId && d.CantidadMinima <= cantidad)
            .OrderByDescending(d => d.CantidadMinima)
            .FirstOrDefaultAsync(ct);
    }

    /// <inheritdoc />
    public async Task<bool> ExisteCantidadMinimaAsync(
        Guid productoId, 
        decimal cantidadMinima, 
        Guid? excludeId = null, 
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(d => 
            d.ProductoId == productoId && 
            d.CantidadMinima == cantidadMinima);

        if (excludeId.HasValue)
        {
            query = query.Where(d => d.Id != excludeId.Value);
        }

        return await query.AnyAsync(ct);
    }

    /// <inheritdoc />
    public async Task DeleteByProductoAsync(Guid productoId, CancellationToken ct = default)
    {
        var descuentos = await _dbSet
            .Where(d => d.ProductoId == productoId)
            .ToListAsync(ct);

        _dbSet.RemoveRange(descuentos);
    }

    public async Task<DescuentoCantidad?> GetByProductoYCantidadAsync(
        Guid productoId, 
        decimal cantidadMinima, 
        CancellationToken ct = default)
    {
        return await _context.Set<DescuentoCantidad>()
            .FirstOrDefaultAsync(d => 
                d.ProductoId == productoId && 
                d.CantidadMinima == cantidadMinima, ct);
    }

}
