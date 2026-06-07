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

    /// <summary>
    /// Reintenta la emisión de un comprobante en estado ERROR.
    /// </summary>
    /// <remarks>
    /// Solo se pueden reintentar comprobantes en estado ERROR.
    /// Reenvía el comprobante a ARCA para obtener el CAE.
    /// </remarks>
    [HttpPut("{id:guid}/reintentar")]
    [ProducesResponseType(typeof(ComprobanteEmitidoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ComprobanteEmitidoResponse>> ReintentarEmision(Guid id, CancellationToken ct)
    {
        var result = await _comprobanteService.ReintentarEmisionAsync(id, ct);
        return Ok(result);
    }

    /// <summary>
    /// Archiva un comprobante en estado ERROR.
    /// </summary>
    /// <remarks>
    /// Los comprobantes archivados se ocultan de la lista principal.
    /// Solo se pueden archivar comprobantes en estado ERROR.
    /// </remarks>
    [HttpPut("{id:guid}/archivar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ArchivarError(Guid id, CancellationToken ct)
    {
        await _comprobanteService.ArchivarErrorAsync(id, ct);
        return NoContent();
    }

    /// <summary>
    /// Desarchiva un comprobante en estado ERROR.
    /// </summary>
    /// <remarks>
    /// Restaura un comprobante archivado para que aparezca en la lista principal.
    /// </remarks>
    [HttpPut("{id:guid}/desarchivar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DesarchivarError(Guid id, CancellationToken ct)
    {
        await _comprobanteService.DesarchivarErrorAsync(id, ct);
        return NoContent();
    }

    /// <summary>
    /// Obtiene la situación fiscal de un comprobante.
    /// </summary>
    /// <remarks>
    /// Retorna información sobre NC/ND aplicadas al comprobante.
    /// Retorna 204 No Content si el comprobante no tiene notas asociadas.
    /// </remarks>
    [HttpGet("{id:guid}/situacion-fiscal")]
    [ProducesResponseType(typeof(SituacionFiscalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSituacionFiscal(Guid id, CancellationToken ct)
    {
        var situacion = await _comprobanteService.GetSituacionFiscalAsync(id, ct);

        if (situacion == null)
            return NoContent();

        return Ok(situacion);
    }

    // ============================================
    // Endpoints para Remitos
    // ============================================

    /// <summary>
    /// Obtiene los remitos pendientes de facturar para un cliente.
    /// </summary>
    /// <remarks>
    /// Retorna los remitos emitidos que aún no han sido asociados a una factura.
    /// </remarks>
    [HttpGet("remitos-pendientes/{clienteId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<RemitoPendienteDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<RemitoPendienteDto>>> GetRemitosPendientes(
        Guid clienteId,
        CancellationToken ct)
    {
        var remitos = await _comprobanteService.GetRemitosPendientesAsync(clienteId, ct);
        return Ok(remitos);
    }

    /// <summary>
    /// Genera una factura a partir de remitos seleccionados.
    /// </summary>
    /// <remarks>
    /// Consolida los detalles de los remitos seleccionados y genera una factura.
    /// Los remitos quedan asociados a la factura generada.
    /// </remarks>
    [HttpPost("facturar-remitos")]
    [ProducesResponseType(typeof(ComprobanteEmitidoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ComprobanteEmitidoResponse>> FacturarRemitos(
        [FromBody] FacturarRemitosRequest request,
        CancellationToken ct)
    {
        var result = await _comprobanteService.FacturarRemitosAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
}