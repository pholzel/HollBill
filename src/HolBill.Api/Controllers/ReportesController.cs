// ============================================
// ARCHIVO: src/HolBill.Api/Controllers/ReportesController.cs
// ALINEADO CON: Especificación de APIs v1.0 - Sección 7
// ============================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HolBill.Application.DTOs.Reportes;
using HolBill.Application.Services.Reportes;

namespace HolBill.Api.Controllers;

/// <summary>
/// Controlador para reportes y dashboard.
/// </summary>
[ApiController]
[Route("api/v1/reportes")]
[Authorize]
public class ReportesController : ControllerBase
{
    private readonly IReporteService _reporteService;

    public ReportesController(IReporteService reporteService)
    {
        _reporteService = reporteService;
    }

    /// <summary>
    /// Obtiene los datos del dashboard principal.
    /// </summary>
    /// <remarks>
    /// Incluye totales del mes actual, cantidad de comprobantes,
    /// y comparativas con el mes anterior.
    /// </remarks>
    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(DashboardDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<DashboardDto>> GetDashboard(CancellationToken ct)
    {
        var result = await _reporteService.GetDashboardAsync(ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene el reporte de facturación mensual.
    /// </summary>
    /// <param name="anio">Año a consultar (default: año actual)</param>
    /// <param name="ct">Token de cancelación</param>
    [HttpGet("facturacion-mensual")]
    [ProducesResponseType(typeof(FacturacionMensualDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<FacturacionMensualDto>> GetFacturacionMensual(
        [FromQuery] int? anio,
        CancellationToken ct)
    {
        var result = await _reporteService.GetFacturacionMensualAsync(anio, ct);
        return Ok(result);
    }
}