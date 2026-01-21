using HolBill.Domain.Entities;
using HolBill.Domain.Enums;

namespace HolBill.Domain.Repositories;

/// <summary>
/// Repositorio específico para Productos.
/// </summary>
public interface IProductoRepository : IRepository<Producto>
{
    /// <summary>
    /// Obtiene un producto por código
    /// </summary>
    Task<Producto?> GetByCodigoAsync(
        Guid tenantId, 
        string codigo, 
        CancellationToken ct = default);

    /// <summary>
    /// Verifica si existe un producto con el código especificado
    /// </summary>
    Task<bool> ExisteCodigoAsync(
        Guid tenantId, 
        string codigo, 
        Guid? excludeId = null, 
        CancellationToken ct = default);

    /// <summary>
    /// Cuenta los productos de un tenant (excluyendo eliminados)
    /// </summary>
    Task<int> CountByTenantAsync(Guid tenantId, CancellationToken ct = default);

    /// <summary>
    /// Busca productos por término de búsqueda y filtros
    /// </summary>
    Task<IEnumerable<Producto>> SearchAsync(
        Guid tenantId, 
        string? search, 
        TipoProducto? tipo, 
        bool? isActive, 
        CancellationToken ct = default);

    /// <summary>
    /// Obtiene productos activos para selector (búsqueda rápida)
    /// </summary>
    Task<IEnumerable<Producto>> GetActivosParaSelectorAsync(
        Guid tenantId, 
        string? search, 
        int limit = 10, 
        CancellationToken ct = default);

    /// <summary>
    /// Obtiene un producto con sus descuentos por cantidad
    /// </summary>
    Task<Producto?> GetWithDescuentosAsync(
        Guid productoId, 
        CancellationToken ct = default);

    /// <summary>
    /// Verifica si el producto tiene comprobantes asociados
    /// </summary>
    Task<bool> TieneComprobantesAsync(Guid productoId, CancellationToken ct = default);

    /// <summary>
    /// Verifica si un producto tiene detalles de comprobantes asociados
    /// </summary>
    Task<bool> TieneDetallesAsync(Guid id, CancellationToken ct = default);    
}
