namespace HolBill.Application.DTOs.Reportes;

/// <summary>
/// Response del dashboard principal
/// </summary>
public record DashboardDto
{
    public ResumenMesDto MesActual { get; init; } = new();
    public int PendientesEnvio { get; init; }
    public IEnumerable<UltimaFacturaDto> UltimasFacturas { get; init; } = Enumerable.Empty<UltimaFacturaDto>();
    public LimitesPlanDto LimitesPlan { get; init; } = new();
}

/// <summary>
/// Resumen del mes actual
/// </summary>
public record ResumenMesDto
{
    public string Mes { get; init; } = string.Empty;
    public int CantidadFacturas { get; init; }
    public decimal TotalFacturado { get; init; }
}

/// <summary>
/// Factura resumida para dashboard
/// </summary>
public record UltimaFacturaDto
{
    public Guid Id { get; init; }
    public DateTime Fecha { get; init; }
    public string NumeroFormateado { get; init; } = string.Empty;
    public string ClienteRazonSocial { get; init; } = string.Empty;
    public decimal Total { get; init; }
    public string Estado { get; init; } = string.Empty;
}

/// <summary>
/// Uso de límites del plan
/// </summary>
public record LimitesPlanDto
{
    public int ClientesUsados { get; init; }
    public int ClientesMax { get; init; }
    public int ProductosUsados { get; init; }
    public int ProductosMax { get; init; }
    public int FacturasUsadas { get; init; }
    public int FacturasMax { get; init; }
    public decimal ClientesPorcentaje => ClientesMax > 0 ? (decimal)ClientesUsados / ClientesMax * 100 : 0;
    public decimal ProductosPorcentaje => ProductosMax > 0 ? (decimal)ProductosUsados / ProductosMax * 100 : 0;
    public decimal FacturasPorcentaje => FacturasMax > 0 ? (decimal)FacturasUsadas / FacturasMax * 100 : 0;
}

/// <summary>
/// Response de facturación mensual
/// </summary>
public record FacturacionMensualDto
{
    public int Anio { get; init; }
    public IEnumerable<MesFacturacionDto> Meses { get; init; } = Enumerable.Empty<MesFacturacionDto>();
    public TotalAnualDto TotalAnual { get; init; } = new();
}

/// <summary>
/// Facturación de un mes
/// </summary>
public record MesFacturacionDto
{
    public int Mes { get; init; }
    public string NombreMes { get; init; } = string.Empty;
    public int CantidadFacturas { get; init; }
    public decimal TotalFacturado { get; init; }
}

/// <summary>
/// Total anual
/// </summary>
public record TotalAnualDto
{
    public int CantidadFacturas { get; init; }
    public decimal TotalFacturado { get; init; }
}

/// <summary>
/// Request para reporte de facturación mensual
/// </summary>
public record FacturacionMensualRequest
{
    public int? Anio { get; init; }
}

/// <summary>
/// Response de estadísticas de clientes
/// </summary>
public record EstadisticasClientesDto
{
    public int TotalClientes { get; init; }
    public int ClientesConComprobantes { get; init; }
    public IEnumerable<ClienteEstadisticaDto> TopClientes { get; init; } = Enumerable.Empty<ClienteEstadisticaDto>();
}

/// <summary>
/// Estadística de un cliente
/// </summary>
public record ClienteEstadisticaDto
{
    public Guid ClienteId { get; init; }
    public string RazonSocial { get; init; } = string.Empty;
    public int CantidadComprobantes { get; init; }
    public decimal TotalFacturado { get; init; }
}

/// <summary>
/// Response de estadísticas de productos
/// </summary>
public record EstadisticasProductosDto
{
    public int TotalProductos { get; init; }
    public int ProductosVendidos { get; init; }
    public IEnumerable<ProductoEstadisticaDto> TopProductos { get; init; } = Enumerable.Empty<ProductoEstadisticaDto>();
}

/// <summary>
/// Estadística de un producto
/// </summary>
public record ProductoEstadisticaDto
{
    public Guid? ProductoId { get; init; }
    public string Descripcion { get; init; } = string.Empty;
    public decimal CantidadVendida { get; init; }
    public decimal TotalVendido { get; init; }
}

/// <summary>
/// Facturación por cliente
/// </summary>
public record FacturacionClienteDto(
    Guid ClienteId,
    string RazonSocial,
    string Cuit,
    int CantidadComprobantes,
    decimal TotalFacturado,
    DateTime? UltimaFactura
);

/// <summary>
/// Facturación por producto
/// </summary>
public record FacturacionProductoDto(
    Guid? ProductoId,
    string Codigo,
    string Descripcion,
    decimal CantidadVendida,
    decimal TotalVendido,
    int VecesFacturado
);

/// <summary>
/// Estadísticas generales
/// </summary>
public record EstadisticasDto
{
    public int TotalClientes { get; init; }
    public int TotalProductos { get; init; }
    public int ComprobantesEsteMes { get; init; }
    public decimal FacturadoEsteMes { get; init; }
    public int ComprobantesMesAnterior { get; init; }
    public decimal FacturadoMesAnterior { get; init; }
    public decimal CrecimientoPorcentaje { get; init; }
    public IEnumerable<FacturacionDiariaDto> FacturacionUltimos30Dias { get; init; } = [];
}

public record FacturacionDiariaDto(
    DateOnly Fecha,
    int Cantidad,
    decimal Total
);