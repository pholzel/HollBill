// ============================================
// ARCHIVO: src/HolBill.Api/Controllers/ClientesController.cs
// ALINEADO CON: Especificación de APIs v1.0 - Sección 4
// ============================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HolBill.Application.DTOs.Clientes;
using HolBill.Application.DTOs.Common;
using HolBill.Application.Services.Clientes;

namespace HolBill.Api.Controllers;

/// <summary>
/// Controlador para gestión del catálogo de clientes.
/// </summary>
[ApiController]
[Route("api/v1/clientes")]
[Authorize]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;
    private readonly ILogger<ClientesController> _logger;

    public ClientesController(IClienteService clienteService, ILogger<ClientesController> logger)
    {
        _clienteService = clienteService;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene el listado paginado de clientes.
    /// </summary>
    /// <param name="request">Filtros y paginación</param>
    /// <param name="ct">Token de cancelación</param>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<ClienteDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PaginatedResponse<ClienteDto>>> GetAll(
        [FromQuery] ClienteFilterRequest request, 
        CancellationToken ct)
    {
        var result = await _clienteService.GetAllAsync(request, ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene un cliente por su ID.
    /// </summary>
    /// <param name="id">ID del cliente</param>
    /// <param name="ct">Token de cancelación</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _clienteService.GetByIdAsync(id, ct);
        return Ok(result);
    }

    /// <summary>
    /// Crea un nuevo cliente.
    /// </summary>
    /// <param name="request">Datos del cliente</param>
    /// <param name="ct">Token de cancelación</param>
    [HttpPost]
    [Authorize(Roles = "OWNER,ADMIN,USER")]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ClienteDto>> Create(
        [FromBody] CreateClienteRequest request, 
        CancellationToken ct)
    {
        var result = await _clienteService.CreateAsync(request, ct);
        
        _logger.LogInformation("Cliente creado: {ClienteId}", result.Id);
        
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Actualiza un cliente existente.
    /// </summary>
    /// <param name="id">ID del cliente</param>
    /// <param name="request">Datos actualizados</param>
    /// <param name="ct">Token de cancelación</param>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "OWNER,ADMIN,USER")]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ClienteDto>> Update(
        Guid id, 
        [FromBody] UpdateClienteRequest request, 
        CancellationToken ct)
    {
        var result = await _clienteService.UpdateAsync(id, request, ct);
        
        _logger.LogInformation("Cliente actualizado: {ClienteId}", id);
        
        return Ok(result);
    }

    /// <summary>
    /// Activa o desactiva un cliente.
    /// </summary>
    /// <param name="id">ID del cliente</param>
    /// <param name="ct">Token de cancelación</param>
    [HttpPatch("{id:guid}/toggle-active")]
    [Authorize(Roles = "OWNER,ADMIN,USER")]
    [ProducesResponseType(typeof(ToggleActiveResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ToggleActiveResponse>> ToggleActive(Guid id, CancellationToken ct)
    {
        var result = await _clienteService.ToggleActiveAsync(id, ct);
        
        _logger.LogInformation("Cliente {ClienteId} {Estado}", 
            id, result.IsActive ? "activado" : "desactivado");
        
        return Ok(result);
    }

    /// <summary>
    /// Elimina un cliente.
    /// </summary>
    /// <param name="id">ID del cliente</param>
    /// <param name="ct">Token de cancelación</param>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "OWNER,ADMIN")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _clienteService.DeleteAsync(id, ct);
        
        _logger.LogInformation("Cliente eliminado: {ClienteId}", id);
        
        return NoContent();
    }
}

/// <summary>
/// Respuesta de cambio de estado activo
/// </summary>
public record ToggleActiveResponse(Guid Id, bool IsActive);