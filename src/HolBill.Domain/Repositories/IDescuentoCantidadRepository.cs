using HolBill.Domain.Entities;

namespace HolBill.Domain.Repositories;

public interface IDescuentoCantidadRepository : IRepository<DescuentoCantidad>
{
    Task<IEnumerable<DescuentoCantidad>> GetByProductoIdAsync(Guid productoId, CancellationToken ct = default);
    Task<DescuentoCantidad?> GetAplicableAsync(Guid productoId, decimal cantidad, CancellationToken ct = default);
    /// <summary>
    /// Obtiene un descuento por cantidad específico para un producto y cantidad mínima
    /// </summary>
    Task<DescuentoCantidad?> GetByProductoYCantidadAsync(
        Guid productoId, 
        decimal cantidadMinima, 
        CancellationToken ct = default);    
}