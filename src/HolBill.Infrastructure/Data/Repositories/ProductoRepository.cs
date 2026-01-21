using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using HolBill.Domain.Repositories;
using HolBill.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace HolBill.Infrastructure.Data.Repositories;

/// <summary>
/// Implementación del repositorio de productos.
/// </summary>
public class ProductoRepository : Repository<Producto>, IProductoRepository
{
    public ProductoRepository(HolBillDbContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<Producto?> GetByCodigoAsync(
        Guid tenantId, 
        string codigo, 
        CancellationToken ct = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(p => 
                p.TenantId == tenantId && 
                p.Codigo == codigo, ct);
    }

    /// <inheritdoc />
    public async Task<bool> ExisteCodigoAsync(
        Guid tenantId, 
        string codigo, 
        Guid? excludeId = null, 
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(p => 
            p.TenantId == tenantId && 
            p.Codigo == codigo);

        if (excludeId.HasValue)
        {
            query = query.Where(p => p.Id != excludeId.Value);
        }

        return await query.AnyAsync(ct);
    }

    /// <inheritdoc />
    public async Task<int> CountByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await _dbSet
            .CountAsync(p => p.TenantId == tenantId && !p.IsDeleted, ct);
    }

    /// <inheritdoc />
    public async Task<int> CountActiveByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await _dbSet
            .CountAsync(p => p.TenantId == tenantId && p.IsActive && !p.IsDeleted, ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Producto>> SearchAsync(
        Guid tenantId, 
        string? search, 
        TipoProducto? tipo, 
        bool? isActive, 
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(p => p.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(p => 
                p.Descripcion.ToLower().Contains(searchLower) ||
                (p.Codigo != null && p.Codigo.ToLower().Contains(searchLower)));
        }

        if (tipo.HasValue)
        {
            query = query.Where(p => p.Tipo == tipo.Value);
        }

        if (isActive.HasValue)
        {
            query = query.Where(p => p.IsActive == isActive.Value);
        }

        return await query
            .OrderBy(p => p.Descripcion)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Producto>> GetByTenantAsync(
        Guid tenantId, 
        bool includeInactive = false, 
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(p => p.TenantId == tenantId);

        if (!includeInactive)
        {
            query = query.Where(p => p.IsActive);
        }

        return await query
            .OrderBy(p => p.Descripcion)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<Producto?> GetWithDescuentosAsync(Guid id, CancellationToken ct = default)
    {
        return await _dbSet
            .Include(p => p.DescuentosCantidad.OrderBy(d => d.CantidadMinima))
            .FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    /// <inheritdoc />
    public async Task<bool> TieneComprobantesAsync(Guid productoId, CancellationToken ct = default)
    {
        return await _context.ComprobanteDetalles
            .AnyAsync(d => d.ProductoId == productoId, ct);
    }

    public async Task<bool> TieneDetallesAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Set<ComprobanteDetalle>()
            .AnyAsync(d => d.ProductoId == id, ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Producto>> GetActivosParaSelectorAsync(
        Guid tenantId, 
        string? search, 
        int limit = 10, 
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(p => 
            p.TenantId == tenantId && 
            p.IsActive && 
            !p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(p => 
                p.Descripcion.ToLower().Contains(searchLower) ||
                (p.Codigo != null && p.Codigo.ToLower().Contains(searchLower)));
        }

        return await query
            .OrderBy(p => p.Descripcion)
            .Take(limit)
            .ToListAsync(ct);
    }

}