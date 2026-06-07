namespace HolBill.Application.DTOs.Reportes;

/// <summary>
/// Response del dashboard principal
/// </summary>
public record DashboardDto
{
    // ✅ CAMBIO: Aplanar estructura - eliminar MesActual y exponer campos directamente
    public decimal TotalFacturado { get; init; }
    public int CantidadComprobantes { get; init; }
    
    // ✅ NUEVO: Comparativa con mes anterior (porcentaje)
    public decimal ComparativaAnterior { get; init; }
    
    // ✅ NUEVO: Facturación últimos 6 meses
    public IEnumerable<FacturacionMensualResumenDto> FacturacionMensual { get; init; } = Enumerable.Empty<FacturacionMensualResumenDto>();
    
    // ✅ CAMBIO: Renombrar de UltimasFacturas a UltimosComprobantes
    public IEnumerable<ComprobanteResumenDto> UltimosComprobantes { get; init; } = Enumerable.Empty<ComprobanteResumenDto>();
    
    // ✅ OPCIONAL: Mantener por si se usa en el frontend después
    public LimitesPlanDto? LimitesPlan { get; init; }
}

/// <summary>
/// Resumen del mes actual
/// </summary>
// public record ResumenMesDto
// {
//     public string Mes { get; init; } = string.Empty;
//     public int CantidadFacturas { get; init; }
//     public decimal TotalFacturado { get; init; }
// }

/// <summary>
/// Factura resumida para dashboard
/// </summary>
public record ComprobanteResumenDto  // ✅ Renombrado de UltimaFacturaDto
{
    public Guid Id { get; init; }
    public string NumeroFormateado { get; init; } = string.Empty;
    public DateTime Fecha { get; init; }
    public string ClienteRazonSocial { get; init; } = string.Empty;
    public decimal Total { get; init; }
    public string Tipo { get; init; } = string.Empty;  // ✅ Agregar tipo de comprobante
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
/// Reporte de facturación mensual (12 meses de un año)
/// </summary>
public record FacturacionMensualDto  // ✅ MANTENER este nombre
{
    public int Anio { get; init; }
    public IEnumerable<MesFacturacionDto> Meses { get; init; } = Enumerable.Empty<MesFacturacionDto>();
    
    // ✅ CAMBIO: De objeto TotalAnualDto a propiedades directas
    public decimal TotalAnual { get; init; }        
    public int CantidadAnual { get; init; }         
}

public record MesFacturacionDto
{
    public int Mes { get; init; }
    public string NombreMes { get; init; } = string.Empty;
    public int Cantidad { get; init; }      // ✅ Antes: CantidadFacturas
    public decimal Total { get; init; }     // ✅ Antes: TotalFacturado
}

/// <summary>
/// Resumen mensual para dashboard (últimos 6 meses)
/// </summary>
public record FacturacionMensualResumenDto  // ✅ NUEVO - solo para Dashboard
{
    public string Mes { get; init; } = string.Empty;  // "Ene", "Feb", etc.
    public decimal Total { get; init; }
    public int Cantidad { get; init; }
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