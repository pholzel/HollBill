using AutoMapper;
using HolBill.Application.DTOs.Configuracion;
using HolBill.Application.Interfaces;
using HolBill.Application.Services.Configuracion;
using HolBill.Domain.Entities;
using HolBill.Domain.Exceptions;
using HolBill.Domain.Repositories;

using Microsoft.Extensions.Logging;

namespace HolBill.Application.Services.PuntosVenta;

/// <summary>
/// Servicio para gestión de puntos de venta.
/// </summary>
public class PuntoVentaService : IPuntoVentaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly ITenantService _tenantService;
    private readonly ILogger<PuntoVentaService> _logger;

    public PuntoVentaService(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        ITenantService tenantService,
        ILogger<PuntoVentaService> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _tenantService = tenantService;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<PuntoVentaDto>> GetAllAsync(CancellationToken ct = default)
    {
        var puntosVenta = await _unitOfWork.PuntosVenta.GetActivosByTenantAsync(_currentUser.TenantId, ct);
        return puntosVenta
            .OrderBy(pv => pv.Numero)
            .Select(pv => MapToDto(pv));
    }

    /// <inheritdoc />
    public async Task<PuntoVentaDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var puntoVenta = await _unitOfWork.PuntosVenta.GetByIdAsync(id, ct);
        if (puntoVenta == null || puntoVenta.TenantId != _currentUser.TenantId || puntoVenta.IsDeleted)
        {
            throw new NotFoundException("PuntoVenta", id);
        }

        return MapToDto(puntoVenta);
    }

    /// <inheritdoc />
    public async Task<PuntoVentaDto> CreateAsync(CreatePuntoVentaRequest request, CancellationToken ct = default)
    {
        var tenantId = _currentUser.TenantId;

        // Verificar límite del plan
        var plan = await _tenantService.GetPlanAsync(tenantId, ct);
        var count = await _unitOfWork.PuntosVenta.CountByTenantAsync(tenantId, ct);
        if (count >= plan.MaxPuntosVenta)
        {
            throw new PlanLimitException("Se alcanzó el límite de puntos de venta del plan");
        }

        // Verificar número duplicado
        if (await _unitOfWork.PuntosVenta.ExisteNumeroAsync(tenantId, request.Numero, null, ct))
        {
            throw new ValidationException("DUPLICATE_NUMERO", $"Ya existe un punto de venta con el número {request.Numero}");
        }

        var puntoVenta = new PuntoVenta
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Numero = request.Numero,
            Nombre = request.Nombre,
            Domicilio = request.Domicilio,
            IsDefault = request.IsDefault,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _currentUser.UserId
        };

        // Si es default, quitar default de los demás
        if (request.IsDefault)
        {
            await QuitarDefaultOtrosAsync(tenantId, puntoVenta.Id, ct);
        }

        // Si es el primer punto de venta, hacerlo default
        if (count == 0)
        {
            puntoVenta.IsDefault = true;
        }

        await _unitOfWork.PuntosVenta.AddAsync(puntoVenta, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Punto de venta creado: {PuntoVentaId}, Número: {Numero}", puntoVenta.Id, puntoVenta.Numero);

        return MapToDto(puntoVenta);
    }

    /// <inheritdoc />
    public async Task<PuntoVentaDto> UpdateAsync(Guid id, UpdatePuntoVentaRequest request, CancellationToken ct = default)
    {
        var puntoVenta = await _unitOfWork.PuntosVenta.GetByIdAsync(id, ct);
        if (puntoVenta == null || puntoVenta.TenantId != _currentUser.TenantId || puntoVenta.IsDeleted)
        {
            throw new NotFoundException("PuntoVenta", id);
        }

        // UpdatePuntoVentaRequest no permite cambiar Numero, solo Nombre, Domicilio e IsDefault
        puntoVenta.Nombre = request.Nombre;
        puntoVenta.Domicilio = request.Domicilio;
        puntoVenta.UpdatedAt = DateTime.UtcNow;
        puntoVenta.UpdatedBy = _currentUser.UserId;

        // Manejar IsDefault
        if (request.IsDefault && !puntoVenta.IsDefault)
        {
            await QuitarDefaultOtrosAsync(_currentUser.TenantId, id, ct);
            puntoVenta.IsDefault = true;
        }

        await _unitOfWork.PuntosVenta.UpdateAsync(puntoVenta, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Punto de venta actualizado: {PuntoVentaId}", id);

        return MapToDto(puntoVenta);
    }

    /// <inheritdoc />
    public async Task<PuntoVentaToggleResponse> ToggleActiveAsync(Guid id, CancellationToken ct = default)
    {
        var puntoVenta = await _unitOfWork.PuntosVenta.GetByIdAsync(id, ct);
        if (puntoVenta == null || puntoVenta.TenantId != _currentUser.TenantId || puntoVenta.IsDeleted)
        {
            throw new NotFoundException("PuntoVenta", id);
        }

        puntoVenta.IsActive = !puntoVenta.IsActive;
        puntoVenta.UpdatedAt = DateTime.UtcNow;
        puntoVenta.UpdatedBy = _currentUser.UserId;

        await _unitOfWork.PuntosVenta.UpdateAsync(puntoVenta, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Punto de venta {Estado}: {PuntoVentaId}", 
            puntoVenta.IsActive ? "activado" : "desactivado", id);

        return new PuntoVentaToggleResponse(puntoVenta.Id, puntoVenta.IsActive);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var puntoVenta = await _unitOfWork.PuntosVenta.GetByIdAsync(id, ct);
        if (puntoVenta == null || puntoVenta.TenantId != _currentUser.TenantId || puntoVenta.IsDeleted)
        {
            throw new NotFoundException("PuntoVenta", id);
        }

        // Verificar si tiene comprobantes asociados
        var tieneComprobantes = await _unitOfWork.PuntosVenta.TieneComprobantesAsync(id, ct);
        
        if (tieneComprobantes)
        {
            // Soft delete
            puntoVenta.IsDeleted = true;
            puntoVenta.IsActive = false;
            puntoVenta.UpdatedAt = DateTime.UtcNow;
            puntoVenta.UpdatedBy = _currentUser.UserId;
            await _unitOfWork.PuntosVenta.UpdateAsync(puntoVenta, ct);
            _logger.LogInformation("Punto de venta marcado como eliminado (soft delete): {PuntoVentaId}", id);
        }
        else
        {
            // Hard delete
            await _unitOfWork.PuntosVenta.DeleteAsync(puntoVenta, ct);
            _logger.LogInformation("Punto de venta eliminado: {PuntoVentaId}", id);
        }

        await _unitOfWork.SaveChangesAsync(ct);

        // Si era default, asignar otro como default
        if (puntoVenta.IsDefault)
        {
            await AsignarNuevoDefaultAsync(_currentUser.TenantId, ct);
        }
    }

    /// <inheritdoc />
    public async Task<PuntoVentaDto> SetDefaultAsync(Guid id, CancellationToken ct = default)
    {
        var puntoVenta = await _unitOfWork.PuntosVenta.GetByIdAsync(id, ct);
        if (puntoVenta == null || puntoVenta.TenantId != _currentUser.TenantId || puntoVenta.IsDeleted)
        {
            throw new NotFoundException("PuntoVenta", id);
        }

        if (!puntoVenta.IsActive)
        {
            throw new ValidationException("INACTIVE_PUNTO_VENTA", 
                "No se puede establecer como default un punto de venta inactivo");
        }

        await QuitarDefaultOtrosAsync(_currentUser.TenantId, id, ct);

        puntoVenta.IsDefault = true;
        puntoVenta.UpdatedAt = DateTime.UtcNow;
        puntoVenta.UpdatedBy = _currentUser.UserId;

        await _unitOfWork.PuntosVenta.UpdateAsync(puntoVenta, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Punto de venta establecido como default: {PuntoVentaId}", id);

        return MapToDto(puntoVenta);
    }

    /// <inheritdoc />
    public async Task<PuntoVentaDto?> GetDefaultAsync(CancellationToken ct = default)
    {
        var puntoVenta = await _unitOfWork.PuntosVenta.GetDefaultAsync(_currentUser.TenantId, ct);
        
        if (puntoVenta == null)
        {
            return null;
        }

        return MapToDto(puntoVenta);
    }

    private async Task QuitarDefaultOtrosAsync(Guid tenantId, Guid exceptId, CancellationToken ct)
    {
        var puntosVenta = await _unitOfWork.PuntosVenta.GetActivosByTenantAsync(tenantId, ct);
        foreach (var pv in puntosVenta.Where(p => p.Id != exceptId && p.IsDefault))
        {
            pv.IsDefault = false;
            pv.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.PuntosVenta.UpdateAsync(pv, ct);
        }
    }

    private async Task AsignarNuevoDefaultAsync(Guid tenantId, CancellationToken ct)
    {
        var puntosVenta = await _unitOfWork.PuntosVenta.GetActivosByTenantAsync(tenantId, ct);
        var primerActivo = puntosVenta
            .Where(pv => !pv.IsDeleted)
            .OrderBy(pv => pv.Numero)
            .FirstOrDefault();

        if (primerActivo != null)
        {
            primerActivo.IsDefault = true;
            primerActivo.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.PuntosVenta.UpdateAsync(primerActivo, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }

    private static PuntoVentaDto MapToDto(PuntoVenta pv)
    {
        return new PuntoVentaDto( 
            pv.Id,
            pv.Numero,
            pv.Nombre,
            pv.Domicilio,
            pv.IsDefault,
            pv.IsActive
        );
    }
}