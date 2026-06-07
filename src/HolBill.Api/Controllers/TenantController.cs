// ============================================
// ARCHIVO: src/HolBill.Api/Controllers/TenantController.cs
// ALINEADO CON: Especificación de APIs v1.0 - Sección 8
// ============================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HolBill.Application.DTOs.Configuracion;
using HolBill.Application.Services.Configuracion;

namespace HolBill.Api.Controllers;

/// <summary>
/// Controlador para datos fiscales del tenant.
/// </summary>
[ApiController]
[Route("api/v1/tenant")]
[Authorize]
public class TenantController : ControllerBase
{
    private readonly ITenantService _tenantService;

    public TenantController(ITenantService tenantService)
    {
        _tenantService = tenantService;
    }

    /// <summary>
    /// Obtiene los datos fiscales del tenant actual.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(TenantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TenantDto>> GetCurrent(CancellationToken ct)
    {
        var result = await _tenantService.GetCurrentAsync(ct);
        return Ok(result);
    }

    /// <summary>
    /// Sube y configura el certificado digital .p12 para ARCA.
    /// </summary>
    [HttpPost("certificado-arca")]
    [ProducesResponseType(typeof(CertificadoArcaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<CertificadoArcaDto>> SubirCertificadoArca(
        IFormFile archivo,
        [FromForm] string password,
        CancellationToken ct)
    {
        if (archivo == null || archivo.Length == 0)
            return BadRequest("Debe proporcionar un archivo .p12.");

        if (!archivo.FileName.EndsWith(".p12", StringComparison.OrdinalIgnoreCase) &&
            !archivo.FileName.EndsWith(".pfx", StringComparison.OrdinalIgnoreCase))
            return BadRequest("El archivo debe ser .p12 o .pfx.");

        using var ms = new MemoryStream();
        await archivo.CopyToAsync(ms, ct);
        var bytes = ms.ToArray();

        var result = await _tenantService.ConfigurarCertificadoArcaAsync(bytes, password, ct);
        return Ok(result);
    }

    /// <summary>
    /// Actualiza los datos fiscales del tenant.
    /// </summary>
    [HttpPut]
    [ProducesResponseType(typeof(TenantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<TenantDto>> Update(
        [FromBody] UpdateTenantRequest request,
        CancellationToken ct)
    {
        var result = await _tenantService.UpdateAsync(request, ct);
        return Ok(result);
    }
}