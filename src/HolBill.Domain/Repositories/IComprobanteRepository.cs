using HolBill.Domain.Entities;
using HolBill.Domain.Enums;

namespace HolBill.Domain.Repositories;

/// <summary>
/// Repositorio específico para Comprobantes.
/// </summary>
public interface IComprobanteRepository : IRepository<Comprobante>
{
    /// <summary>
    /// Obtiene un comprobante con todos sus detalles
    /// </summary>
    Task<Comprobante?> GetWithDetallesAsync(
        Guid comprobanteId, 
        CancellationToken ct = default);

    /// <summary>
    /// Obtiene comprobantes por filtros con paginación
    /// </summary>
    Task<(IEnumerable<Comprobante> Items, int TotalCount)> GetPaginatedAsync(
        Guid tenantId,
        Guid? clienteId,
        TipoComprobante? tipo,
        EstadoComprobante? estado,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        int page,
        int pageSize,
        CancellationToken ct = default);

    /// <summary>
    /// Cuenta comprobantes emitidos en el mes para un tenant
    /// </summary>
    Task<int> CountByMesAsync(
        Guid tenantId, 
        int anio, 
        int mes, 
        CancellationToken ct = default);

    /// <summary>
    /// Obtiene el total facturado en un mes
    /// </summary>
    Task<decimal> GetTotalFacturadoMesAsync(
        Guid tenantId, 
        int anio, 
        int mes, 
        CancellationToken ct = default);

    /// <summary>
    /// Obtiene las últimas N facturas emitidas
    /// </summary>
    Task<IEnumerable<Comprobante>> GetUltimasAsync(
        Guid tenantId, 
        int cantidad = 5, 
        CancellationToken ct = default);

    /// <summary>
    /// Cuenta comprobantes pendientes de envío
    /// </summary>
    Task<int> CountPendientesEnvioAsync(
        Guid tenantId, 
        CancellationToken ct = default);

    /// <summary>
    /// Obtiene comprobante por punto de venta, tipo y número
    /// </summary>
    Task<Comprobante?> GetByNumeroAsync(
        Guid puntoVentaId,
        TipoComprobante tipo,
        long numero,
        CancellationToken ct = default);

    /// <summary>
    /// Obtiene resumen de facturación mensual para un año
    /// </summary>
    Task<IEnumerable<(int Mes, int Cantidad, decimal Total)>> GetResumenAnualAsync(
        Guid tenantId,
        int anio,
        CancellationToken ct = default);

    Task<bool> ExistenPorPuntoVentaAsync(Guid puntoVentaId, CancellationToken ct = default);
    
    Task<int> CountByTenantMesAsync(Guid tenantId, DateTime fecha, CancellationToken ct = default);        

    /// <summary>
    /// Obtiene el último número de comprobante autorizado para un punto de venta y tipo
    /// </summary>
    Task<long> GetUltimoNumeroAsync(
        Guid tenantId,
        int puntoVenta,
        string tipoComprobante,
        CancellationToken ct = default);
}
