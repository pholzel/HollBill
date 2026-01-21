// ============================================
// ARCHIVO: src/HolBill.Api/Controllers/CatalogosController.cs
// ALINEADO CON: Especificación de APIs v1.0 - Sección 10
// ============================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HolBill.Application.DTOs.Catalogos;
using HolBill.Application.Services.Catalogos;

namespace HolBill.Api.Controllers;

/// <summary>
/// Controlador para catálogos y datos de referencia.
/// </summary>
[ApiController]
[Route("api/v1/catalogos")]
[Authorize]
public class CatalogosController : ControllerBase
{
    private readonly ICatalogoService _catalogoService;

    public CatalogosController(ICatalogoService catalogoService)
    {
        _catalogoService = catalogoService;
    }

    /// <summary>
    /// Obtiene el catálogo de monedas.
    /// </summary>
    [HttpGet("monedas")]
    [ProducesResponseType(typeof(IEnumerable<MonedaCatalogoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<MonedaCatalogoDto>>> GetMonedas(CancellationToken ct)
    {
        var result = await _catalogoService.GetMonedasAsync(ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene el catálogo de condiciones de IVA.
    /// </summary>
    [HttpGet("condiciones-iva")]
    [ProducesResponseType(typeof(IEnumerable<CondicionIvaCatalogoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<CondicionIvaCatalogoDto>>> GetCondicionesIva(CancellationToken ct)
    {
        var result = await _catalogoService.GetCondicionesIvaAsync(ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene el catálogo de tipos de documento.
    /// </summary>
    [HttpGet("tipos-documento")]
    [ProducesResponseType(typeof(IEnumerable<TipoDocumentoCatalogoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<TipoDocumentoCatalogoDto>>> GetTiposDocumento(CancellationToken ct)
    {
        var result = await _catalogoService.GetTiposDocumentoAsync(ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene el catálogo de unidades de medida.
    /// </summary>
    [HttpGet("unidades-medida")]
    [ProducesResponseType(typeof(IEnumerable<UnidadMedidaCatalogoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<UnidadMedidaCatalogoDto>>> GetUnidadesMedida(CancellationToken ct)
    {
        var result = await _catalogoService.GetUnidadesMedidaAsync(ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene el catálogo de alícuotas de IVA.
    /// </summary>
    [HttpGet("alicuotas-iva")]
    [ProducesResponseType(typeof(IEnumerable<AlicuotaIvaCatalogoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<AlicuotaIvaCatalogoDto>>> GetAlicuotasIva(CancellationToken ct)
    {
        var result = await _catalogoService.GetAlicuotasIvaAsync(ct);
        return Ok(result);
    }
}