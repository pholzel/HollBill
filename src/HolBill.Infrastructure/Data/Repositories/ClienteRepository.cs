using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using HolBill.Domain.Repositories;
using HolBill.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace HolBill.Infrastructure.Data.Repositories;

/// <summary>
/// Implementación del repositorio de clientes.
/// </summary>
public class ClienteRepository : Repository<Cliente>, IClienteRepository
{
    public ClienteRepository(HolBillDbContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<Cliente?> GetByDocumentoAsync(
        Guid tenantId, 
        TipoDocumento tipoDoc, 
        string numDoc, 
        CancellationToken ct = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(c => 
                c.TenantId == tenantId && 
                c.TipoDocumento == tipoDoc && 
                c.NumeroDocumento == numDoc, ct);
    }

    /// <inheritdoc />
    public async Task<bool> ExisteDocumentoAsync(
        Guid tenantId, 
        TipoDocumento tipoDoc, 
        string numDoc, 
        Guid? excludeId = null, 
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(c => 
            c.TenantId == tenantId && 
            c.TipoDocumento == tipoDoc && 
            c.NumeroDocumento == numDoc);

        if (excludeId.HasValue)
        {
            query = query.Where(c => c.Id != excludeId.Value);
        }

        return await query.AnyAsync(ct);
    }

    /// <inheritdoc />
    public async Task<int> CountByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await _dbSet
            .CountAsync(c => c.TenantId == tenantId && !c.IsDeleted, ct);
    }

    /// <inheritdoc />
    public async Task<int> CountActiveByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await _dbSet
            .CountAsync(c => c.TenantId == tenantId && c.IsActive && !c.IsDeleted, ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Cliente>> SearchAsync(
        Guid tenantId,
        string? search,
        CondicionIva? condicion,
        bool? isActive,
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(c => c.TenantId == tenantId && !c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(c => 
                c.RazonSocial.ToLower().Contains(searchLower) ||
                c.NumeroDocumento.Contains(search) ||
                (c.Email != null && c.Email.ToLower().Contains(searchLower)));
        }

        if (condicion.HasValue)
        {
            query = query.Where(c => c.CondicionIva == condicion.Value);
        }

        if (isActive.HasValue)
        {
            query = query.Where(c => c.IsActive == isActive.Value);
        }

        return await query
            .OrderBy(c => c.RazonSocial)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Cliente>> GetByTenantAsync(
        Guid tenantId, 
        bool includeInactive = false, 
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(c => c.TenantId == tenantId);

        if (!includeInactive)
        {
            query = query.Where(c => c.IsActive);
        }

        return await query
            .OrderBy(c => c.RazonSocial)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<bool> TieneComprobantesAsync(Guid clienteId, CancellationToken ct = default)
    {
        return await _context.Comprobantes
            .AnyAsync(c => c.ClienteId == clienteId, ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Cliente>> GetActivosParaSelectorAsync(
        Guid tenantId, 
        string? search, 
        int limit = 10, 
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(c => c.TenantId == tenantId && c.IsActive && !c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(c => 
                c.RazonSocial.ToLower().Contains(searchLower) ||
                c.NumeroDocumento.Contains(search));
        }

        return await query
            .OrderBy(c => c.RazonSocial)
            .Take(limit)
            .ToListAsync(ct);
    }
}
