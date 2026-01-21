using HolBill.Domain.Entities;

namespace HolBill.Domain.Repositories;

/// <summary>
/// Repositorio específico para Monedas.
/// </summary>
public interface IMonedaRepository : IRepository<Moneda>
{
    /// <summary>
    /// Obtiene una moneda por código ISO
    /// </summary>
    Task<Moneda?> GetByCodigoAsync(string codigo, CancellationToken ct = default);

    /// <summary>
    /// Obtiene la moneda por defecto del sistema
    /// </summary>
    Task<Moneda?> GetDefaultAsync(CancellationToken ct = default);

    /// <summary>
    /// Obtiene todas las monedas activas
    /// </summary>
    Task<IEnumerable<Moneda>> GetActivasAsync(CancellationToken ct = default);
}
