// ============================================
// ARCHIVO: src/HolBill.Api/Controllers/PuntosVentaController.cs
// ALINEADO CON: Especificación de APIs v1.0 - Sección 8
// ============================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HolBill.Application.DTOs.Configuracion;
using HolBill.Application.Services.PuntosVenta;

namespace HolBill.Api.Controllers;

/// <summary>
/// Controlador para gestión de puntos de venta.
/// </summary>
[ApiController]
[Route("api/v1/puntos-venta")]
[Authorize]
public class PuntosVentaController : ControllerBase
{
    private readonly IPuntoVentaService _puntoVentaService;

    public PuntosVentaController(IPuntoVentaService puntoVentaService)
    {
        _puntoVentaService = puntoVentaService;
    }

    /// <summary>
    /// Obtiene todos los puntos de venta del tenant.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PuntoVentaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<PuntoVentaDto>>> GetAll(CancellationToken ct)
    {
        var result = await _puntoVentaService.GetAllAsync(ct);
        return Ok(result);
    }

    /// <summary>
    /// Crea un nuevo punto de venta.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(PuntoVentaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PuntoVentaDto>> Create(
        [FromBody] CreatePuntoVentaRequest request,
        CancellationToken ct)
    {
        var result = await _puntoVentaService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetAll), result);
    }

    /// <summary>
    /// Actualiza un punto de venta existente.
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(PuntoVentaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PuntoVentaDto>> Update(
        [FromRoute] Guid id,
        [FromBody] UpdatePuntoVentaRequest request,
        CancellationToken ct)
    {
        var result = await _puntoVentaService.UpdateAsync(id, request, ct);
        return Ok(result);
    }

    /// <summary>
    /// Elimina un punto de venta (soft delete).
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid id,
        CancellationToken ct)
    {
        await _puntoVentaService.DeleteAsync(id, ct);
        return NoContent();
    }
}