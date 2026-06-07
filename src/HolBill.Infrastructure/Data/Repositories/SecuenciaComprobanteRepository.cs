using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using HolBill.Domain.Repositories;
using HolBill.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace HolBill.Infrastructure.Data.Repositories;

/// <summary>
/// Implementación del repositorio de secuencias de comprobante.
/// </summary>
public class SecuenciaComprobanteRepository : Repository<SecuenciaComprobante>, ISecuenciaComprobanteRepository
{
    public SecuenciaComprobanteRepository(HolBillDbContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<SecuenciaComprobante?> GetByPuntoVentaYTipoAsync(
        Guid puntoVentaId, 
        TipoComprobante tipo, 
        CancellationToken ct = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(s => 
                s.PuntoVentaId == puntoVentaId && 
                s.TipoComprobante == tipo, ct);
    }

    /// <inheritdoc />
    public async Task<long> GetProximoNumeroAsync(
        Guid puntoVentaId, 
        TipoComprobante tipo, 
        CancellationToken ct = default)
    {
        var secuencia = await GetByPuntoVentaYTipoAsync(puntoVentaId, tipo, ct);
        
        if (secuencia == null)
        {
            return 1;
        }

        return secuencia.UltimoNumero + 1;
    }

    /// <inheritdoc />
    public async Task<long> IncrementarYObtenerAsync(
        Guid puntoVentaId,
        TipoComprobante tipo,
        CancellationToken ct = default)
    {
        var secuencia = await GetByPuntoVentaYTipoAsync(puntoVentaId, tipo, ct);

        if (secuencia == null)
        {
            // Buscar el último número usado en la tabla de comprobantes
            // para sincronizar la secuencia con los datos existentes
            var ultimoNumeroExistente = await _context.Set<Comprobante>()
                .Where(c => c.PuntoVentaId == puntoVentaId &&
                            c.TipoComprobante == tipo &&
                            c.NumeroComprobante.HasValue)
                .MaxAsync(c => (long?)c.NumeroComprobante, ct) ?? 0;

            var nuevoNumero = ultimoNumeroExistente + 1;

            secuencia = new SecuenciaComprobante
            {
                PuntoVentaId = puntoVentaId,
                TipoComprobante = tipo,
                UltimoNumero = nuevoNumero
            };
            await AddAsync(secuencia, ct);
            return nuevoNumero;
        }

        secuencia.UltimoNumero++;
        return secuencia.UltimoNumero;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<SecuenciaComprobante>> GetByPuntoVentaAsync(
        Guid puntoVentaId, 
        CancellationToken ct = default)
    {
        return await _dbSet
            .Where(s => s.PuntoVentaId == puntoVentaId)
            .OrderBy(s => s.TipoComprobante)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task ActualizarUltimoNumeroAsync(
        Guid puntoVentaId, 
        TipoComprobante tipo, 
        long nuevoNumero, 
        CancellationToken ct = default)
    {
        var secuencia = await GetByPuntoVentaYTipoAsync(puntoVentaId, tipo, ct);

        if (secuencia == null)
        {
            secuencia = new SecuenciaComprobante
            {
                PuntoVentaId = puntoVentaId,
                TipoComprobante = tipo,
                UltimoNumero = nuevoNumero
            };
            await AddAsync(secuencia, ct);
        }
        else
        {
            secuencia.UltimoNumero = nuevoNumero;
        }
    }

    /// <inheritdoc />
    public async Task<long> GetNextNumeroAsync(
        Guid puntoVentaId, 
        TipoComprobante tipo, 
        CancellationToken ct = default)
    {
        return await IncrementarYObtenerAsync(puntoVentaId, tipo, ct);
    }

    /// <inheritdoc />
    public async Task<long> GetUltimoNumeroAsync(
        Guid puntoVentaId, 
        TipoComprobante tipo, 
        CancellationToken ct = default)
    {
        var secuencia = await GetByPuntoVentaYTipoAsync(puntoVentaId, tipo, ct);
        return secuencia?.UltimoNumero ?? 0;
    }

    /// <inheritdoc />
    public async Task SincronizarConArcaAsync(
        Guid puntoVentaId, 
        TipoComprobante tipo, 
        long ultimoNumeroArca, 
        CancellationToken ct = default)
    {
        await ActualizarUltimoNumeroAsync(puntoVentaId, tipo, ultimoNumeroArca, ct);
    }
}
