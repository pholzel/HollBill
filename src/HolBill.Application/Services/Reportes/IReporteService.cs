using HolBill.Application.DTOs.Reportes;

using HolBill.Application.Services.Reportes;
namespace HolBill.Application.Services.Reportes;

/// <summary>
/// Interfaz para el servicio de reportes y dashboard.
/// </summary>
public interface IReporteService
{
    /// <summary>
    /// Obtiene los datos para el dashboard principal.
    /// </summary>
    Task<DashboardDto> GetDashboardAsync(CancellationToken ct = default);

    /// <summary>
    /// Obtiene el reporte de facturación mensual para un año.
    /// </summary>
    Task<FacturacionMensualDto> GetFacturacionMensualAsync(int? anio, CancellationToken ct = default);

    /// <summary>
    /// Obtiene estadísticas de clientes (ranking por facturación).
    /// </summary>
    Task<EstadisticasClientesDto> GetEstadisticasClientesAsync(int? top, CancellationToken ct = default);

    /// <summary>
    /// Obtiene estadísticas de productos (ranking por ventas).
    /// </summary>
    Task<EstadisticasProductosDto> GetEstadisticasProductosAsync(int? top, CancellationToken ct = default);

    /// <summary>
    /// Exporta el reporte de facturación mensual a CSV.
    /// </summary>
    Task<byte[]> ExportarFacturacionMensualCsvAsync(int? anio, CancellationToken ct = default);
}