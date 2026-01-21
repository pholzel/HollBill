using HolBill.Domain.Entities;
using HolBill.Domain.Enums;

namespace HolBill.Domain.Repositories;

/// <summary>
/// Repositorio específico para Secuencias de Comprobante.
/// </summary>
public interface ISecuenciaComprobanteRepository : IRepository<SecuenciaComprobante>
{
    /// <summary>
    /// Obtiene la secuencia para un punto de venta y tipo de comprobante
    /// </summary>
    Task<SecuenciaComprobante?> GetByPuntoVentaYTipoAsync(
        Guid puntoVentaId, 
        TipoComprobante tipo, 
        CancellationToken ct = default);

    /// <summary>
    /// Obtiene el próximo número de comprobante y actualiza la secuencia atómicamente
    /// </summary>
    Task<long> GetNextNumeroAsync(
        Guid puntoVentaId, 
        TipoComprobante tipo, 
        CancellationToken ct = default);

    /// <summary>
    /// Obtiene el último número utilizado
    /// </summary>
    Task<long> GetUltimoNumeroAsync(
        Guid puntoVentaId, 
        TipoComprobante tipo, 
        CancellationToken ct = default);

    /// <summary>
    /// Sincroniza el último número con ARCA
    /// </summary>
    Task SincronizarConArcaAsync(
        Guid puntoVentaId, 
        TipoComprobante tipo, 
        long ultimoNumeroArca, 
        CancellationToken ct = default);
}
