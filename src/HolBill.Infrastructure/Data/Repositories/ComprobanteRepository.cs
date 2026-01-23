using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using HolBill.Domain.Repositories;
using HolBill.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace HolBill.Infrastructure.Data.Repositories;

/// <summary>
/// Implementación del repositorio de comprobantes.
/// </summary>
public class ComprobanteRepository : Repository<Comprobante>, IComprobanteRepository
{
    public ComprobanteRepository(HolBillDbContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<Comprobante?> GetWithDetallesAsync(Guid id, CancellationToken ct = default)
    {
        return await _dbSet
            .Include(c => c.Detalles.OrderBy(d => d.Orden))
            .Include(c => c.PuntoVenta)
            .Include(c => c.Moneda)
            .Include(c => c.Cliente)
            .FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    /// <inheritdoc />
    public async Task<Comprobante?> GetByNumeroAsync(
        Guid puntoVentaId, 
        TipoComprobante tipo, 
        long numero, 
        CancellationToken ct = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(c => 
                c.PuntoVentaId == puntoVentaId && 
                c.TipoComprobante == tipo && 
                c.NumeroComprobante == numero, ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Comprobante>> GetByTenantAsync(
        Guid tenantId,
        Guid? clienteId = null,
        TipoComprobante? tipo = null,
        EstadoComprobante? estado = null,
        DateTime? fechaDesde = null,
        DateTime? fechaHasta = null,
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(c => c.TenantId == tenantId);

        if (clienteId.HasValue)
        {
            query = query.Where(c => c.ClienteId == clienteId.Value);
        }

        if (tipo.HasValue)
        {
            query = query.Where(c => c.TipoComprobante == tipo.Value);
        }

        if (estado.HasValue)
        {
            query = query.Where(c => c.Estado == estado.Value);
        }

        if (fechaDesde.HasValue)
        {
            query = query.Where(c => c.Fecha >= fechaDesde.Value);
        }

        if (fechaHasta.HasValue)
        {
            query = query.Where(c => c.Fecha <= fechaHasta.Value);
        }

        return await query
            .Include(c => c.PuntoVenta)
            .OrderByDescending(c => c.Fecha)
            .ThenByDescending(c => c.NumeroComprobante)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<int> CountByTenantMesAsync(
        Guid tenantId, 
        int anio, 
        int mes, 
        CancellationToken ct = default)
    {
        var fechaInicio = new DateTime(anio, mes, 1);
        var fechaFin = fechaInicio.AddMonths(1).AddDays(-1);

        return await _dbSet
            .CountAsync(c => 
                c.TenantId == tenantId && 
                c.Fecha >= fechaInicio && 
                c.Fecha <= fechaFin &&
                c.Estado != EstadoComprobante.BORRADOR &&
                c.Estado != EstadoComprobante.ERROR, ct);
    }

    /// <inheritdoc />
    public async Task<int> CountPendientesEnvioAsync(Guid tenantId, CancellationToken ct = default)
    {
        return await _dbSet
            .CountAsync(c => 
                c.TenantId == tenantId && 
                c.Estado == EstadoComprobante.EMITIDA, ct);
    }

    /// <inheritdoc />
    public async Task<decimal> GetTotalFacturadoMesAsync(
        Guid tenantId, 
        int anio, 
        int mes, 
        CancellationToken ct = default)
    {
        var fechaInicio = new DateTime(anio, mes, 1);
        var fechaFin = fechaInicio.AddMonths(1).AddDays(-1);

        return await _dbSet
            .Where(c => 
                c.TenantId == tenantId && 
                c.Fecha >= fechaInicio && 
                c.Fecha <= fechaFin &&
                c.Estado != EstadoComprobante.BORRADOR &&
                c.Estado != EstadoComprobante.ERROR)
            .SumAsync(c => c.Total, ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Comprobante>> GetUltimosAsync(
        Guid tenantId, 
        int cantidad, 
        CancellationToken ct = default)
    {
        return await _dbSet
            .Where(c => c.TenantId == tenantId)
            .OrderByDescending(c => c.CreatedAt)
            .Take(cantidad)
            .Include(c => c.PuntoVenta)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<(int Mes, int Cantidad, decimal Total)>> GetResumenAnualAsync(
        Guid tenantId, 
        int anio, 
        CancellationToken ct = default)
    {
        var fechaInicio = new DateTime(anio, 1, 1);
        var fechaFin = new DateTime(anio, 12, 31);

        var resultado = await _dbSet
            .Where(c => 
                c.TenantId == tenantId && 
                c.Fecha >= fechaInicio && 
                c.Fecha <= fechaFin &&
                c.Estado != EstadoComprobante.BORRADOR &&
                c.Estado != EstadoComprobante.ERROR)
            .GroupBy(c => c.Fecha.Month)
            .Select(g => new 
            { 
                Mes = g.Key, 
                Cantidad = g.Count(), 
                Total = g.Sum(c => c.Total) 
            })
            .OrderBy(x => x.Mes)
            .ToListAsync(ct);

        return resultado.Select(x => (x.Mes, x.Cantidad, x.Total));
    }

    /// <inheritdoc />
    public async Task<(IEnumerable<Comprobante> Items, int TotalCount)> GetPaginatedAsync(
        Guid tenantId,
        Guid? clienteId,
        TipoComprobante? tipo,
        EstadoComprobante? estado,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = _dbSet.Where(c => c.TenantId == tenantId);

        if (clienteId.HasValue)
            query = query.Where(c => c.ClienteId == clienteId.Value);

        if (tipo.HasValue)
            query = query.Where(c => c.TipoComprobante == tipo.Value);

        if (estado.HasValue)
            query = query.Where(c => c.Estado == estado.Value);

        if (fechaDesde.HasValue)
            query = query.Where(c => c.Fecha >= fechaDesde.Value);

        if (fechaHasta.HasValue)
            query = query.Where(c => c.Fecha <= fechaHasta.Value);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .Include(c => c.PuntoVenta)
            .Include(c => c.Cliente)
            .OrderByDescending(c => c.Fecha)
            .ThenByDescending(c => c.NumeroComprobante)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    /// <inheritdoc />
    public async Task<int> CountByMesAsync(
        Guid tenantId, 
        int anio, 
        int mes, 
        CancellationToken ct = default)
    {
        var fechaInicio = new DateTime(anio, mes, 1);
        var fechaFin = fechaInicio.AddMonths(1).AddDays(-1);

        return await _dbSet.CountAsync(c => 
            c.TenantId == tenantId && 
            c.Fecha >= fechaInicio && 
            c.Fecha <= fechaFin &&
            c.Estado != EstadoComprobante.BORRADOR &&
            c.Estado != EstadoComprobante.ERROR, ct);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Comprobante>> GetUltimasAsync(
        Guid tenantId, 
        int cantidad = 5, 
        CancellationToken ct = default)
    {
        return await _dbSet
            .Where(c => c.TenantId == tenantId)
            .OrderByDescending(c => c.CreatedAt)
            .Take(cantidad)
            .Include(c => c.PuntoVenta)
            .Include(c => c.Cliente)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<bool> ExistenPorPuntoVentaAsync(Guid puntoVentaId, CancellationToken ct = default)
    {
        return await _dbSet.AnyAsync(c => c.PuntoVentaId == puntoVentaId, ct);
    }

    /// <inheritdoc />
    public async Task<int> CountByTenantMesAsync(Guid tenantId, DateTime fecha, CancellationToken ct = default)
    {
        var fechaInicio = new DateTime(fecha.Year, fecha.Month, 1);
        var fechaFin = fechaInicio.AddMonths(1).AddDays(-1);

        return await _dbSet.CountAsync(c => 
            c.TenantId == tenantId && 
            c.Fecha >= fechaInicio && 
            c.Fecha <= fechaFin &&
            c.Estado != EstadoComprobante.BORRADOR &&
            c.Estado != EstadoComprobante.ERROR, ct);
    }

    /// <inheritdoc />
    public async Task<long> GetUltimoNumeroAsync(
        Guid tenantId,
        int puntoVenta,
        int tipoComprobante,
        CancellationToken ct = default)
    {
        var tipo = MapearCodigoArcaATipoComprobante(tipoComprobante);
        if (!tipo.HasValue)
        {
            return 0;
        }

        // Buscar el último número
        var ultimoNumero = await _dbSet
            .Where(c => c.TenantId == tenantId && 
                        c.PuntoVenta.Numero == puntoVenta && 
                        c.TipoComprobante == tipo)
            .OrderByDescending(c => c.NumeroComprobante)
            .Select(c => c.NumeroComprobante)
            .FirstOrDefaultAsync(ct);

        return ultimoNumero ?? 0;
    }

    /// <summary>
    /// Mapea código ARCA (int) a enum TipoComprobante
    /// </summary>
    private TipoComprobante? MapearCodigoArcaATipoComprobante(int codigoArca)
    {
        return codigoArca switch
        {
            1 => TipoComprobante.FA,    // Factura A
            6 => TipoComprobante.FB,    // Factura B
            11 => TipoComprobante.FC,   // Factura C
            2 => TipoComprobante.NDA,   // Nota de Débito A
            7 => TipoComprobante.NDB,   // Nota de Débito B
            12 => TipoComprobante.NDC,  // Nota de Débito C
            3 => TipoComprobante.NCA,   // Nota de Crédito A
            8 => TipoComprobante.NCB,   // Nota de Crédito B
            13 => TipoComprobante.NCC,  // Nota de Crédito C
            _ => null
        };
    }    
}
