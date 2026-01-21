// ============================================
// ARCHIVO: src/HolBill.Api/Controllers/ComprobantesController.cs
// ALINEADO CON: Especificación de APIs v1.0 - Sección 6
// ============================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HolBill.Application.DTOs.Comprobantes;
using HolBill.Application.DTOs.Common;
using HolBill.Application.Services.Comprobantes;

namespace HolBill.Api.Controllers;

/// <summary>
/// Controlador para gestión de comprobantes.
/// </summary>
[ApiController]
[Route("api/v1/comprobantes")]
[Authorize]
public class ComprobantesController : ControllerBase
{
    private readonly IComprobanteService _comprobanteService;

    public ComprobantesController(IComprobanteService comprobanteService)
    {
        _comprobanteService = comprobanteService;
    }

    /// <summary>
    /// Obtiene el listado paginado de comprobantes.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<ComprobanteListDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PaginatedResponse<ComprobanteListDto>>> GetAll(
        [FromQuery] ComprobanteFilterRequest request,
        CancellationToken ct)
    {
        var result = await _comprobanteService.GetAllAsync(request, ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene un comprobante por su ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ComprobanteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ComprobanteDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _comprobanteService.GetByIdAsync(id, ct);
        return Ok(result);
    }

    /// <summary>
    /// Emite un nuevo comprobante.
    /// </summary>
    /// <remarks>
    /// Crea y emite un comprobante electrónico, comunicándose con ARCA para obtener el CAE.
    /// </remarks>
    [HttpPost]
    [ProducesResponseType(typeof(ComprobanteEmitidoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ComprobanteEmitidoResponse>> Emitir(
        [FromBody] EmitirComprobanteRequest request,
        CancellationToken ct)
    {
        var result = await _comprobanteService.EmitirAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Descarga el PDF del comprobante.
    /// </summary>
    [HttpGet("{id:guid}/pdf")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPdf(Guid id, CancellationToken ct)
    {
        var pdfBytes = await _comprobanteService.GetPdfAsync(id, ct);
        return File(pdfBytes, "application/pdf", $"comprobante_{id}.pdf");
    }

    /// <summary>
    /// Envía el comprobante por email.
    /// </summary>
    [HttpPost("{id:guid}/enviar-email")]
    [ProducesResponseType(typeof(EnviarEmailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EnviarEmailResponse>> EnviarEmail(
        Guid id,
        [FromBody] EnviarEmailRequest? request,
        CancellationToken ct)
    {
        var result = await _comprobanteService.EnviarEmailAsync(id, request, ct);
        return Ok(result);
    }

    /// <summary>
    /// Elimina un comprobante borrador.
    /// </summary>
    /// <remarks>
    /// Solo se pueden eliminar comprobantes en estado BORRADOR.
    /// Los comprobantes emitidos (con CAE) no pueden eliminarse.
    /// </remarks>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _comprobanteService.DeleteAsync(id, ct);
        return NoContent();
    }
}