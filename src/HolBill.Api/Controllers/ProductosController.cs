// ============================================
// ARCHIVO: src/HolBill.Api/Controllers/ProductosController.cs
// ALINEADO CON: Especificación de APIs v1.0 - Sección 5
// ============================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HolBill.Application.DTOs.Productos;
using HolBill.Application.DTOs.Common;
using HolBill.Application.Services.Productos;

namespace HolBill.Api.Controllers;

/// <summary>
/// Controlador para gestión del catálogo de productos y servicios.
/// </summary>
[ApiController]
[Route("api/v1/productos")]
[Authorize]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _productoService;
    private readonly ILogger<ProductosController> _logger;

    public ProductosController(IProductoService productoService, ILogger<ProductosController> logger)
    {
        _productoService = productoService;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene el listado paginado de productos/servicios.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<ProductoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PaginatedResponse<ProductoDto>>> GetAll(
        [FromQuery] ProductoFilterRequest request,
        CancellationToken ct)
    {
        var result = await _productoService.GetAllAsync(request, ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene un producto por su ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _productoService.GetByIdAsync(id, ct);
        return Ok(result);
    }

    /// <summary>
    /// Crea un nuevo producto o servicio.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "OWNER,ADMIN,USER")]
    [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ProductoDto>> Create(
        [FromBody] CreateProductoRequest request,
        CancellationToken ct)
    {
        var result = await _productoService.CreateAsync(request, ct);
        
        _logger.LogInformation("Producto creado: {ProductoId}", result.Id);
        
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Actualiza un producto existente.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "OWNER,ADMIN,USER")]
    [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductoDto>> Update(
        Guid id,
        [FromBody] UpdateProductoRequest request,
        CancellationToken ct)
    {
        var result = await _productoService.UpdateAsync(id, request, ct);
        
        _logger.LogInformation("Producto actualizado: {ProductoId}", id);
        
        return Ok(result);
    }

    /// <summary>
    /// Activa o desactiva un producto.
    /// </summary>
    [HttpPatch("{id:guid}/toggle-active")]
    [Authorize(Roles = "OWNER,ADMIN,USER")]
    [ProducesResponseType(typeof(ToggleActiveResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ToggleActiveResponse>> ToggleActive(Guid id, CancellationToken ct)
    {
        var result = await _productoService.ToggleActiveAsync(id, ct);

        _logger.LogInformation("Producto {ProductoId} {Estado}",
            id, result.IsActive ? "activado" : "desactivado");

        return Ok(result);
    }

    /// <summary>
    /// Elimina un producto.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "OWNER,ADMIN")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _productoService.DeleteAsync(id, ct);

        _logger.LogInformation("Producto eliminado: {ProductoId}", id);

        return NoContent();
    }

    // ==================== Descuentos por Cantidad ====================

    /// <summary>
    /// Obtiene los descuentos por cantidad de un producto.
    /// </summary>
    [HttpGet("{id:guid}/descuentos")]
    [ProducesResponseType(typeof(IEnumerable<DescuentoCantidadDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<DescuentoCantidadDto>>> GetDescuentos(
        Guid id,
        CancellationToken ct)
    {
        var result = await _productoService.GetDescuentosAsync(id, ct);
        return Ok(result);
    }

    /// <summary>
    /// Agrega un descuento por cantidad a un producto.
    /// </summary>
    [HttpPost("{id:guid}/descuentos")]
    [Authorize(Roles = "OWNER,ADMIN,USER")]
    [ProducesResponseType(typeof(DescuentoCantidadDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<DescuentoCantidadDto>> AddDescuento(
        Guid id,
        [FromBody] CreateDescuentoCantidadRequest request,
        CancellationToken ct)
    {
        var result = await _productoService.CreateDescuentoAsync(id, request, ct);
        
        _logger.LogInformation("Descuento creado para producto {ProductoId}", id);
        
        return CreatedAtAction(nameof(GetDescuentos), new { id }, result);
    }

    /// <summary>
    /// Elimina un descuento por cantidad.
    /// </summary>
    [HttpDelete("{productoId:guid}/descuentos/{descuentoId:guid}")]
    [Authorize(Roles = "OWNER,ADMIN,USER")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteDescuento(
        Guid productoId,
        Guid descuentoId,
        CancellationToken ct)
    {
        await _productoService.DeleteDescuentoAsync(productoId, descuentoId, ct);
        
        _logger.LogInformation("Descuento {DescuentoId} eliminado del producto {ProductoId}", 
            descuentoId, productoId);
        
        return NoContent();
    }
}