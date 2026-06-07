using Microsoft.Extensions.Logging;
using HolBill.Application.DTOs.Reportes;
using HolBill.Application.Interfaces;
using HolBill.Domain.Enums;
using HolBill.Domain.Repositories;
using HolBill.Application.Services.Configuracion;

namespace HolBill.Application.Services.Reportes;

/// <summary>
/// Servicio para generación de reportes y dashboard.
/// </summary>
public class ReporteService : IReporteService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly ITenantService _tenantService;
    private readonly ILogger<ReporteService> _logger;

    public ReporteService(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        ITenantService tenantService,
        ILogger<ReporteService> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _tenantService = tenantService;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene los datos para el dashboard principal.
    /// </summary>
    public async Task<DashboardDto> GetDashboardAsync(CancellationToken ct = default)
    {
        var tenantId = _currentUser.TenantId;
        var ahora = DateTime.UtcNow;
        
        // ========== MES ACTUAL ==========
        var inicioMesActual = new DateTime(ahora.Year, ahora.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var finMesActual = inicioMesActual.AddMonths(1).AddSeconds(-1);

        var comprobantesActualesQuery = _unitOfWork.Comprobantes.Query()
            .Where(c => c.TenantId == tenantId &&
                        c.Fecha >= inicioMesActual &&
                        c.Fecha <= finMesActual &&
                        (c.Estado == EstadoComprobante.EMITIDA || c.Estado == EstadoComprobante.ENVIADA));

        var comprobantesActuales = await Task.Run(() => comprobantesActualesQuery.ToList(), ct);

        var cantidadComprobantes = comprobantesActuales.Count;
        var totalFacturado = comprobantesActuales.Sum(c => c.Total);

        // ========== MES ANTERIOR (para comparativa) ==========
        var inicioMesAnterior = inicioMesActual.AddMonths(-1);
        var finMesAnterior = inicioMesActual.AddSeconds(-1);

        var comprobantesAnterioresQuery = _unitOfWork.Comprobantes.Query()
            .Where(c => c.TenantId == tenantId &&
                        c.Fecha >= inicioMesAnterior &&
                        c.Fecha <= finMesAnterior &&
                        (c.Estado == EstadoComprobante.EMITIDA || c.Estado == EstadoComprobante.ENVIADA));

        var comprobantesAnteriores = await Task.Run(() => comprobantesAnterioresQuery.ToList(), ct);
        var totalMesAnterior = comprobantesAnteriores.Sum(c => c.Total);

        // Calcular porcentaje de comparativa
        decimal comparativaAnterior = 0;
        if (totalMesAnterior > 0)
        {
            comparativaAnterior = ((totalFacturado - totalMesAnterior) / totalMesAnterior) * 100;
        }

        // ========== FACTURACIÓN ÚLTIMOS 6 MESES ==========
        var mesesNombresCortos = new[] { "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
        var facturacionMensual = new List<FacturacionMensualResumenDto>();

        for (int i = 5; i >= 0; i--)
        {
            var mesReferencia = ahora.AddMonths(-i);
            var inicioMes = new DateTime(mesReferencia.Year, mesReferencia.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var finMes = inicioMes.AddMonths(1).AddSeconds(-1);

            var comprobantesMesQuery = _unitOfWork.Comprobantes.Query()
                .Where(c => c.TenantId == tenantId &&
                            c.Fecha >= inicioMes &&
                            c.Fecha <= finMes &&
                            (c.Estado == EstadoComprobante.EMITIDA || c.Estado == EstadoComprobante.ENVIADA));

            var comprobantesMes = await Task.Run(() => comprobantesMesQuery.ToList(), ct);

            facturacionMensual.Add(new FacturacionMensualResumenDto
            {
                Mes = mesesNombresCortos[mesReferencia.Month - 1],
                Total = comprobantesMes.Sum(c => c.Total),
                Cantidad = comprobantesMes.Count
            });
        }

        // ========== ÚLTIMOS 5 COMPROBANTES ==========
        var ultimosComprobantesQuery = _unitOfWork.Comprobantes.Query()
            .Where(c => c.TenantId == tenantId &&
                        (c.Estado == EstadoComprobante.EMITIDA || c.Estado == EstadoComprobante.ENVIADA))
            .OrderByDescending(c => c.Fecha)
            .ThenByDescending(c => c.CreatedAt)
            .Take(5);

        var ultimosComprobantes = await Task.Run(() => ultimosComprobantesQuery.ToList(), ct);

        var ultimosComprobantesDto = ultimosComprobantes.Select(c => new ComprobanteResumenDto
        {
            Id = c.Id,
            NumeroFormateado = FormatearNumeroComprobante(c.TipoComprobante, c.PuntoVenta?.Numero ?? 1, c.NumeroComprobante ?? 0),
            Fecha = c.Fecha,
            ClienteRazonSocial = c.ClienteRazonSocial,
            Total = c.Total,
            Tipo = c.TipoComprobante.ToString()  // ✅ Agregar tipo
        }).ToList();

        // ========== LÍMITES DEL PLAN (OPCIONAL) ==========
        var limites = await _tenantService.GetLimitesAsync(ct);

        var clientesUsados = await Task.Run(() => 
            _unitOfWork.Clientes.Query()
                .Count(c => c.TenantId == tenantId && !c.IsDeleted), ct);

        var productosUsados = await Task.Run(() => 
            _unitOfWork.Productos.Query()
                .Count(p => p.TenantId == tenantId && !p.IsDeleted), ct);

        _logger.LogInformation(
            "Dashboard generado para tenant {TenantId}: {CantidadFacturas} comprobantes, ${TotalFacturado} total, {Comparativa}% vs mes anterior",
            tenantId, cantidadComprobantes, totalFacturado, comparativaAnterior);

        // ========== RETORNO CON ESTRUCTURA APLANADA ==========
        return new DashboardDto
        {
            TotalFacturado = totalFacturado,                      // ✅ Directo
            CantidadComprobantes = cantidadComprobantes,          // ✅ Directo
            ComparativaAnterior = comparativaAnterior,            // ✅ Nuevo
            FacturacionMensual = facturacionMensual,              // ✅ Nuevo
            UltimosComprobantes = ultimosComprobantesDto,         // ✅ Renombrado
            LimitesPlan = new LimitesPlanDto                      // ✅ Opcional
            {
                ClientesUsados = clientesUsados,
                ClientesMax = limites.ClientesMax,
                ProductosUsados = productosUsados,
                ProductosMax = limites.ProductosMax,
                FacturasUsadas = cantidadComprobantes,
                FacturasMax = limites.FacturasMax
            }
        };
    }

    /// <summary>
    /// Obtiene el reporte de facturación mensual para un año.
    /// </summary>
/// <summary>
/// Obtiene el reporte de facturación mensual para un año.
/// </summary>
public async Task<FacturacionMensualDto> GetFacturacionMensualAsync(int? anio, CancellationToken ct = default)
{
    var tenantId = _currentUser.TenantId;
    var year = anio ?? DateTime.UtcNow.Year;

    var inicioAnio = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
    var finAnio = new DateTime(year, 12, 31, 23, 59, 59, DateTimeKind.Utc);

    // Obtener comprobantes del año (solo emitidas y enviadas)
    var comprobantesQuery = _unitOfWork.Comprobantes.Query()
        .Where(c => c.TenantId == tenantId &&
                    c.Fecha >= inicioAnio &&
                    c.Fecha <= finAnio &&
                    (c.Estado == EstadoComprobante.EMITIDA || c.Estado == EstadoComprobante.ENVIADA));

    var comprobantes = await Task.Run(() => comprobantesQuery.ToList(), ct);

    // Agrupar por mes
    var mesesNombres = new[]
    {
        "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
        "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"
    };

    var meses = new List<MesFacturacionDto>();
    decimal totalAnual = 0;
    int totalFacturas = 0;

    for (int mes = 1; mes <= 12; mes++)
    {
        var comprobantesMes = comprobantes
            .Where(c => c.Fecha.Month == mes)
            .ToList();

        var cantidadFacturas = comprobantesMes.Count;
        var totalFacturado = comprobantesMes.Sum(c => c.Total);

        meses.Add(new MesFacturacionDto
        {
            Mes = mes,
            NombreMes = mesesNombres[mes - 1],
            Cantidad = cantidadFacturas,        // ✅ Nombre corto
            Total = totalFacturado              // ✅ Nombre corto
        });

        totalAnual += totalFacturado;
        totalFacturas += cantidadFacturas;
    }

    _logger.LogInformation(
        "Reporte facturación mensual generado para tenant {TenantId}, año {Anio}: {TotalFacturas} facturas, ${TotalAnual}",
        tenantId, year, totalFacturas, totalAnual);

    return new FacturacionMensualDto
    {
        Anio = year,
        Meses = meses,
        TotalAnual = totalAnual,           // ✅ Decimal directo
        CantidadAnual = totalFacturas      // ✅ Int directo
    };
}
    /// <summary>
    /// Obtiene estadísticas de clientes.
    /// </summary>
    public async Task<EstadisticasClientesDto> GetEstadisticasClientesAsync(int? top, CancellationToken ct = default)
    {
        var tenantId = _currentUser.TenantId;
        var cantidad = top ?? 10;

        // Obtener comprobantes con sus clientes (solo emitidas y enviadas)
        var comprobantesQuery = _unitOfWork.Comprobantes.Query()
            .Where(c => c.TenantId == tenantId &&
                        c.ClienteId != null &&
                        (c.Estado == EstadoComprobante.EMITIDA || c.Estado == EstadoComprobante.ENVIADA));

        var comprobantes = await Task.Run(() => comprobantesQuery.ToList(), ct);

        // Agrupar por cliente
        var estadisticasPorCliente = comprobantes
            .GroupBy(c => new { c.ClienteId, c.ClienteRazonSocial })
            .Select(g => new ClienteEstadisticaDto
            {
                ClienteId = g.Key.ClienteId!.Value,
                RazonSocial = g.Key.ClienteRazonSocial,
                CantidadComprobantes = g.Count(),
                TotalFacturado = g.Sum(c => c.Total)
            })
            .OrderByDescending(c => c.TotalFacturado)
            .Take(cantidad)
            .ToList();

        var totalClientes = await Task.Run(() => 
            _unitOfWork.Clientes.Query()
                .Count(c => c.TenantId == tenantId && !c.IsDeleted), ct);

        var clientesConComprobantes = comprobantes
            .Where(c => c.ClienteId != null)
            .Select(c => c.ClienteId)
            .Distinct()
            .Count();

        return new EstadisticasClientesDto
        {
            TotalClientes = totalClientes,
            ClientesConComprobantes = clientesConComprobantes,
            TopClientes = estadisticasPorCliente
        };
    }

    /// <summary>
    /// Obtiene estadísticas de productos.
    /// </summary>
    public async Task<EstadisticasProductosDto> GetEstadisticasProductosAsync(int? top, CancellationToken ct = default)
    {
        var tenantId = _currentUser.TenantId;
        var cantidad = top ?? 10;

        // Obtener detalles de comprobantes emitidos
        var detallesQuery = _unitOfWork.ComprobanteDetalles.Query()
            .Where(d => d.Comprobante != null &&
                        d.Comprobante.TenantId == tenantId &&
                        (d.Comprobante.Estado == EstadoComprobante.EMITIDA || 
                         d.Comprobante.Estado == EstadoComprobante.ENVIADA));

        var detalles = await Task.Run(() => detallesQuery.ToList(), ct);

        // Agrupar por producto (usando descripción como clave para incluir productos ocasionales)
        var estadisticasPorProducto = detalles
            .GroupBy(d => new { d.ProductoId, d.Descripcion })
            .Select(g => new ProductoEstadisticaDto
            {
                ProductoId = g.Key.ProductoId,
                Descripcion = g.Key.Descripcion,
                CantidadVendida = g.Sum(d => d.Cantidad),
                TotalVendido = g.Sum(d => d.Total)
            })
            .OrderByDescending(p => p.TotalVendido)
            .Take(cantidad)
            .ToList();

        var totalProductos = await Task.Run(() => 
            _unitOfWork.Productos.Query()
                .Count(p => p.TenantId == tenantId && !p.IsDeleted), ct);

        var productosVendidos = detalles
            .Where(d => d.ProductoId != null)
            .Select(d => d.ProductoId)
            .Distinct()
            .Count();

        return new EstadisticasProductosDto
        {
            TotalProductos = totalProductos,
            ProductosVendidos = productosVendidos,
            TopProductos = estadisticasPorProducto
        };
    }

    /// <summary>
    /// Exporta el reporte de facturación mensual a CSV.
    /// </summary>
    public async Task<byte[]> ExportarFacturacionMensualCsvAsync(int? anio, CancellationToken ct = default)
    {
        var reporte = await GetFacturacionMensualAsync(anio, ct);

        var lineas = new List<string>
        {
            "Mes,Cantidad de Facturas,Total Facturado"
        };

        foreach (var mes in reporte.Meses)
        {
            lineas.Add($"{mes.NombreMes},{mes.Cantidad},{mes.Total:F2}");
        }

        lineas.Add($"TOTAL,{reporte.CantidadAnual},{reporte.TotalAnual:F2}");

        var contenido = string.Join(Environment.NewLine, lineas);
        return System.Text.Encoding.UTF8.GetBytes(contenido);
    }

    private static string FormatearNumeroComprobante(TipoComprobante tipo, int puntoVenta, long numero)
    {
        var letra = tipo switch
        {
            TipoComprobante.FA or TipoComprobante.NCA or TipoComprobante.NDA => "A",
            TipoComprobante.FB or TipoComprobante.NCB or TipoComprobante.NDB => "B",
            TipoComprobante.FC or TipoComprobante.NCC or TipoComprobante.NDC => "C",
            TipoComprobante.RX => "X",
            _ => "?"
        };

        var prefijo = tipo switch
        {
            TipoComprobante.FA or TipoComprobante.FB or TipoComprobante.FC => "F",
            TipoComprobante.NCA or TipoComprobante.NCB or TipoComprobante.NCC => "NC",
            TipoComprobante.NDA or TipoComprobante.NDB or TipoComprobante.NDC => "ND",
            TipoComprobante.RX => "R",
            _ => ""
        };

        return $"{prefijo}{letra} {puntoVenta:D4}-{numero:D8}";
    }
}
