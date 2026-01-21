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

        // Obtener fecha actual
        var ahora = DateTime.UtcNow;
        var inicioMes = new DateTime(ahora.Year, ahora.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var finMes = inicioMes.AddMonths(1).AddSeconds(-1);

        // Obtener comprobantes del mes actual (solo emitidas y enviadas)
        var comprobantesQuery = _unitOfWork.Comprobantes.Query()
            .Where(c => c.TenantId == tenantId &&
                        c.Fecha >= inicioMes &&
                        c.Fecha <= finMes &&
                        (c.Estado == EstadoComprobante.EMITIDA || c.Estado == EstadoComprobante.ENVIADA));

        var comprobantes = await Task.Run(() => comprobantesQuery.ToList(), ct);

        // Calcular totales del mes
        var cantidadFacturas = comprobantes.Count;
        var totalFacturado = comprobantes.Sum(c => c.Total);

        // Contar pendientes de envío
        var pendientesEnvio = comprobantes.Count(c => c.Estado == EstadoComprobante.EMITIDA);

        // Obtener últimas 5 facturas
        var ultimasFacturasQuery = _unitOfWork.Comprobantes.Query()
            .Where(c => c.TenantId == tenantId &&
                        (c.Estado == EstadoComprobante.EMITIDA || c.Estado == EstadoComprobante.ENVIADA))
            .OrderByDescending(c => c.Fecha)
            .ThenByDescending(c => c.CreatedAt)
            .Take(5);

        var ultimasFacturas = await Task.Run(() => ultimasFacturasQuery.ToList(), ct);

        var ultimasFacturasDto = ultimasFacturas.Select(c => new UltimaFacturaDto
        {
            Id = c.Id,
            Fecha = c.Fecha,
            NumeroFormateado = FormatearNumeroComprobante(c.TipoComprobante, c.PuntoVenta?.Numero ?? 1, c.NumeroComprobante ?? 0),
            ClienteRazonSocial = c.ClienteRazonSocial,
            Total = c.Total,
            Estado = c.Estado.ToString()
        }).ToList();

        // Obtener límites del plan
        var limites = await _tenantService.GetLimitesAsync(ct);

        // Contar uso actual
        var clientesUsados = await Task.Run(() => 
            _unitOfWork.Clientes.Query()
                .Count(c => c.TenantId == tenantId && !c.IsDeleted), ct);

        var productosUsados = await Task.Run(() => 
            _unitOfWork.Productos.Query()
                .Count(p => p.TenantId == tenantId && !p.IsDeleted), ct);

        var facturasUsadas = cantidadFacturas;

        _logger.LogInformation(
            "Dashboard generado para tenant {TenantId}: {CantidadFacturas} facturas, ${TotalFacturado} total",
            tenantId, cantidadFacturas, totalFacturado);

        return new DashboardDto
        {
            MesActual = new ResumenMesDto
            {
                Mes = ahora.ToString("MMMM yyyy", new System.Globalization.CultureInfo("es-AR")),
                CantidadFacturas = cantidadFacturas,
                TotalFacturado = totalFacturado
            },
            PendientesEnvio = pendientesEnvio,
            UltimasFacturas = ultimasFacturasDto,
            LimitesPlan = new LimitesPlanDto
            {
                ClientesUsados = clientesUsados,
                ClientesMax = limites.ClientesMax,
                ProductosUsados = productosUsados,
                ProductosMax = limites.ProductosMax,
                FacturasUsadas = facturasUsadas,
                FacturasMax = limites.FacturasMax,
                
            }
        };
    }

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
                CantidadFacturas = cantidadFacturas,
                TotalFacturado = totalFacturado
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
            TotalAnual = new TotalAnualDto
            {
                CantidadFacturas = totalFacturas,
                TotalFacturado = totalAnual
            }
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
            lineas.Add($"{mes.NombreMes},{mes.CantidadFacturas},{mes.TotalFacturado:F2}");
        }

        lineas.Add($"TOTAL,{reporte.TotalAnual.CantidadFacturas},{reporte.TotalAnual.TotalFacturado:F2}");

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
