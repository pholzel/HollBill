using HolBill.Domain.Entities;
using HolBill.Domain.Repositories;
using HolBill.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace HolBill.Infrastructure.Data.Repositories;

/// <summary>
/// Implementación del repositorio de usuarios.
/// </summary>
public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(HolBillDbContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        return await _dbSet
            .IgnoreQueryFilters()
            .Include(u => u.Tenant)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower(), ct);
    }

    /// <inheritdoc />
    public async Task<bool> ExisteEmailAsync(
        string email, 
        Guid? excludeId = null, 
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(u => u.Email.ToLower() == email.ToLower());

        if (excludeId.HasValue)
        {
            query = query.Where(u => u.Id != excludeId.Value);
        }

        return await query.AnyAsync(ct);
    }

    /// <inheritdoc />
    public async Task<User?> GetByTokenVerificacionAsync(string token, CancellationToken ct = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => 
                u.TokenVerificacion == token && 
                u.TokenExpiracion > DateTime.UtcNow, ct);
    }

    /// <inheritdoc />
    public async Task<User?> GetByTokenRecuperacionAsync(string token, CancellationToken ct = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => 
                u.TokenRecuperacion == token && 
                u.TokenExpiracion > DateTime.UtcNow, ct);
    }

    /// <inheritdoc />
    public async Task<User?> GetByRefreshTokenAsync(string refreshToken, CancellationToken ct = default)
    {
        return await _dbSet
            .Include(u => u.Tenant)
            .FirstOrDefaultAsync(u => 
                u.RefreshToken == refreshToken && 
                u.RefreshTokenExpiracion > DateTime.UtcNow, ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<User>> GetByTenantAsync(
        Guid tenantId, 
        bool includeInactive = false, 
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(u => u.TenantId == tenantId);

        if (!includeInactive)
        {
            query = query.Where(u => u.IsActive);
        }

        return await query
            .OrderBy(u => u.Nombre)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<int> CountByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await _dbSet
            .CountAsync(u => u.TenantId == tenantId && !u.IsDeleted, ct);
    }

    /// <inheritdoc />
    public async Task<int> CountActiveByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await _dbSet
            .CountAsync(u => u.TenantId == tenantId && u.IsActive && !u.IsDeleted, ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<User>> GetByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await GetByTenantAsync(tenantId, includeInactive: false, ct);
    }

    /// <inheritdoc />
    public async Task<User?> GetWithTenantAsync(Guid userId, CancellationToken ct = default)
    {
        return await _dbSet
            .Include(u => u.Tenant)
                .ThenInclude(t => t.Plan)
            .FirstOrDefaultAsync(u => u.Id == userId, ct);
    }

}
