// ============================================
// ARCHIVO: src/HolBill.Api/Controllers/ImportController.cs
// ALINEADO CON: Especificación de APIs v1.0 - Sección 9
// ============================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HolBill.Application.DTOs.Import;
using HolBill.Application.Services.Import;

namespace HolBill.Api.Controllers;

/// <summary>
/// Controlador para importación de datos desde archivos.
/// </summary>
[ApiController]
[Route("api/v1/import")]
[Authorize]
public class ImportController : ControllerBase
{
    private readonly IImportService _importService;

    public ImportController(IImportService importService)
    {
        _importService = importService;
    }

    #region Clientes

    /// <summary>
    /// Vista previa de importación de clientes.
    /// </summary>
    /// <remarks>
    /// Procesa el archivo y retorna un preview con los registros válidos e inválidos.
    /// No persiste los datos hasta confirmar la importación.
    /// </remarks>
    [HttpPost("clientes/preview")]
    [ProducesResponseType(typeof(ImportPreviewResponse<ClienteImportRow>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ImportPreviewResponse<ClienteImportRow>>> PreviewClientes(
        IFormFile file,
        CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { error = new { code = "FILE_REQUIRED", message = "Debe proporcionar un archivo" } });

        using var stream = file.OpenReadStream();
        var result = await _importService.PreviewClientesAsync(stream, file.FileName, ct);
        return Ok(result);
    }

    /// <summary>
    /// Confirma la importación de clientes.
    /// </summary>
    /// <remarks>
    /// Persiste los registros válidos del preview.
    /// </remarks>
    [HttpPost("clientes/confirm")]
    [ProducesResponseType(typeof(ImportConfirmResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ImportConfirmResponse>> ConfirmClientes(
        [FromBody] ConfirmImportRequest request,
        CancellationToken ct)
    {
        var result = await _importService.ConfirmClientesAsync(request, ct);
        return Ok(result);
    }

    /// <summary>
    /// Descarga la plantilla para importación de clientes.
    /// </summary>
    /// <param name="formato">Formato del archivo: csv o xlsx (default: csv)</param>
    /// <param name="ct">Token de cancelación</param>
    [HttpGet("plantillas/clientes")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetPlantillaClientes(
        [FromQuery] string formato = "csv",
        CancellationToken ct = default)
    {
        var bytes = await _importService.GetPlantillaClientesAsync(formato, ct);
        var contentType = formato.ToLower() == "xlsx" 
            ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            : "text/csv";
        var extension = formato.ToLower() == "xlsx" ? "xlsx" : "csv";
        
        return File(bytes, contentType, $"plantilla_clientes.{extension}");
    }

    #endregion

    #region Productos (incluido para completitud, aunque MVP solo especifica clientes)

    /// <summary>
    /// Vista previa de importación de productos.
    /// </summary>
    [HttpPost("productos/preview")]
    [ProducesResponseType(typeof(ImportPreviewResponse<ProductoImportRow>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ImportPreviewResponse<ProductoImportRow>>> PreviewProductos(
        IFormFile file,
        CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { error = new { code = "FILE_REQUIRED", message = "Debe proporcionar un archivo" } });

        using var stream = file.OpenReadStream();
        var result = await _importService.PreviewProductosAsync(stream, file.FileName, ct);
        return Ok(result);
    }

    /// <summary>
    /// Confirma la importación de productos.
    /// </summary>
    [HttpPost("productos/confirm")]
    [ProducesResponseType(typeof(ImportConfirmResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ImportConfirmResponse>> ConfirmProductos(
        [FromBody] ConfirmImportRequest request,
        CancellationToken ct)
    {
        var result = await _importService.ConfirmProductosAsync(request, ct);
        return Ok(result);
    }

    /// <summary>
    /// Descarga la plantilla para importación de productos.
    /// </summary>
    [HttpGet("plantillas/productos")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetPlantillaProductos(
        [FromQuery] string formato = "csv",
        CancellationToken ct = default)
    {
        var bytes = await _importService.GetPlantillaProductosAsync(formato, ct);
        var contentType = formato.ToLower() == "xlsx" 
            ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            : "text/csv";
        var extension = formato.ToLower() == "xlsx" ? "xlsx" : "csv";
        
        return File(bytes, contentType, $"plantilla_productos.{extension}");
    }

    #endregion
}