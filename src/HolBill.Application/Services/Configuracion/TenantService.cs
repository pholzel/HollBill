using AutoMapper;
using HolBill.Application.DTOs.Configuracion;
using HolBill.Application.Interfaces;
using HolBill.Application.Interfaces.External;
using HolBill.Domain.Entities;
using HolBill.Domain.Exceptions;
using HolBill.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace HolBill.Application.Services.Configuracion;

/// <summary>
/// Servicio para gesti�n de datos del tenant (datos fiscales).
/// </summary>
public class TenantService : ITenantService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IMapper _mapper;
    private readonly ILogger<TenantService> _logger;

    public TenantService(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IMapper mapper,
        ILogger<TenantService> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _mapper = mapper;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<TenantDto> GetCurrentAsync(CancellationToken ct = default)
    {
        var tenant = await _unitOfWork.Tenants.GetWithPlanAsync(_currentUser.TenantId, ct);
        if (tenant == null)
        {
            throw new NotFoundException("Tenant", _currentUser.TenantId);
        }

        return new TenantDto
        {
            Id = tenant.Id,
            Cuit = tenant.Cuit,
            RazonSocial = tenant.RazonSocial,
            NombreFantasia = tenant.NombreFantasia,
            CondicionIva = tenant.CondicionIva.ToString(),
            Domicilio = tenant.Domicilio,
            Localidad = tenant.Localidad,
            Provincia = tenant.Provincia,
            CodigoPostal = tenant.CodigoPostal,
            Email = tenant.Email,
            Telefono = tenant.Telefono,
            FechaInicioActividades = tenant.FechaInicioActividades,
            Logo = tenant.Logo,
            Plan = tenant.Plan != null
                ? new PlanInfoDto(
                    tenant.Plan.Id,
                    tenant.Plan.Codigo,
                    tenant.Plan.Nombre,
                    tenant.Plan.MaxClientes,
                    tenant.Plan.MaxProductos,
                    tenant.Plan.MaxFacturasMes,
                    tenant.Plan.MaxPuntosVenta,
                    tenant.Plan.MaxUsuarios,
                    tenant.Plan.PermiteDescuentos,
                    tenant.Plan.PermiteRemitos,
                    tenant.Plan.PermiteImportacion,
                    tenant.Plan.Precio)
                : null
        };
    }

    /// <inheritdoc />
    public async Task<TenantDto> UpdateAsync(UpdateTenantRequest request, CancellationToken ct = default)
    {
        var tenant = await _unitOfWork.Tenants.GetByIdAsync(_currentUser.TenantId, ct);
        if (tenant == null)
        {
            throw new NotFoundException("Tenant", _currentUser.TenantId);
        }

        // Actualizar solo campos editables (CUIT y CondicionIva no son editables)
        tenant.RazonSocial = request.RazonSocial ?? tenant.RazonSocial;
        tenant.NombreFantasia = request.NombreFantasia;
        tenant.Domicilio = request.Domicilio ?? tenant.Domicilio;
        tenant.Localidad = request.Localidad;
        tenant.Provincia = request.Provincia;
        tenant.CodigoPostal = request.CodigoPostal;
        tenant.Email = request.Email;
        tenant.Telefono = request.Telefono;
        tenant.Logo = request.Logo;
        tenant.UpdatedAt = DateTime.UtcNow;
        tenant.UpdatedBy = _currentUser.UserId;

        await _unitOfWork.Tenants.UpdateAsync(tenant, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Tenant actualizado: {TenantId}", tenant.Id);

        return await GetCurrentAsync(ct);
    }

    /// <inheritdoc />
    public async Task<PlanLimit> GetPlanAsync(Guid tenantId, CancellationToken ct = default)
    {
        var tenant = await _unitOfWork.Tenants.GetWithPlanAsync(tenantId, ct);
        if (tenant?.Plan == null)
        {
            throw new NotFoundException("Plan del tenant", tenantId);
        }
        return tenant.Plan;
    }

    /// <inheritdoc />
    public async Task<LimitesPlanDto> GetLimitesAsync(CancellationToken ct = default)
    {
        return await GetLimitesAsync(_currentUser.TenantId, ct);
    }

    /// <inheritdoc />
    public async Task<LimitesPlanDto> GetLimitesAsync(Guid tenantId, CancellationToken ct = default)
    {
        var tenant = await _unitOfWork.Tenants.GetWithPlanAsync(tenantId, ct);
        if (tenant?.Plan == null)
        {
            throw new NotFoundException("Tenant", tenantId);
        }

        var clientesUsados = await _unitOfWork.Clientes.CountByTenantAsync(tenantId, ct);
        var productosUsados = await _unitOfWork.Productos.CountByTenantAsync(tenantId, ct);
        var puntosVentaUsados = await _unitOfWork.PuntosVenta.CountByTenantAsync(tenantId, ct);
        var usuariosUsados = await _unitOfWork.Users.CountByTenantAsync(tenantId, ct);

        var inicioMes = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        var facturasUsadas = await _unitOfWork.Comprobantes.CountByTenantMesAsync(tenantId, inicioMes, ct);

        return new LimitesPlanDto
        (
            clientesUsados,
            tenant.Plan.MaxClientes,
            productosUsados,
            tenant.Plan.MaxProductos,
            facturasUsadas,
            tenant.Plan.MaxFacturasMes,
            puntosVentaUsados,
            tenant.Plan.MaxPuntosVenta,
            usuariosUsados,
            tenant.Plan.MaxUsuarios
        );
    }

    /// <inheritdoc />
    public async Task<bool> CanAddClienteAsync(Guid tenantId, CancellationToken ct = default)
    {
        var tenant = await _unitOfWork.Tenants.GetWithPlanAsync(tenantId, ct);
        if (tenant?.Plan == null)
        {
            return false;
        }

        var count = await _unitOfWork.Clientes.CountByTenantAsync(tenantId, ct);
        return count < tenant.Plan.MaxClientes;
    }

    /// <inheritdoc />
    public async Task<bool> CanAddProductoAsync(Guid tenantId, CancellationToken ct = default)
    {
        var tenant = await _unitOfWork.Tenants.GetWithPlanAsync(tenantId, ct);
        if (tenant?.Plan == null)
        {
            return false;
        }

        var count = await _unitOfWork.Productos.CountByTenantAsync(tenantId, ct);
        return count < tenant.Plan.MaxProductos;
    }

    /// <inheritdoc />
    public async Task<bool> CanAddComprobanteAsync(Guid tenantId, CancellationToken ct = default)
    {
        var tenant = await _unitOfWork.Tenants.GetWithPlanAsync(tenantId, ct);
        if (tenant?.Plan == null)
        {
            return false;
        }

        // Contar comprobantes del mes actual
        var inicioMes = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        var count = await _unitOfWork.Comprobantes.CountByTenantMesAsync(tenantId, inicioMes, ct);
        return count < tenant.Plan.MaxFacturasMes;
    }

    /// <inheritdoc />
    public async Task<bool> CanAddPuntoVentaAsync(Guid tenantId, CancellationToken ct = default)
    {
        var tenant = await _unitOfWork.Tenants.GetWithPlanAsync(tenantId, ct);
        if (tenant?.Plan == null)
        {
            return false;
        }

        var count = await _unitOfWork.PuntosVenta.CountByTenantAsync(tenantId, ct);
        return count < tenant.Plan.MaxPuntosVenta;
    }

    /// <inheritdoc />
    public async Task<bool> CanAddUserAsync(Guid tenantId, CancellationToken ct = default)
    {
        var tenant = await _unitOfWork.Tenants.GetWithPlanAsync(tenantId, ct);
        if (tenant?.Plan == null)
        {
            return false;
        }

        var count = await _unitOfWork.Users.CountByTenantAsync(tenantId, ct);
        return count < tenant.Plan.MaxUsuarios;
    }

    /// <inheritdoc />
    public async Task<bool> PermiteDescuentosAsync(Guid tenantId, CancellationToken ct = default)
    {
        var tenant = await _unitOfWork.Tenants.GetWithPlanAsync(tenantId, ct);
        return tenant?.Plan?.PermiteDescuentos ?? false;
    }

    /// <inheritdoc />
    public async Task<bool> PermiteRemitosAsync(Guid tenantId, CancellationToken ct = default)
    {
        var tenant = await _unitOfWork.Tenants.GetWithPlanAsync(tenantId, ct);
        return tenant?.Plan?.PermiteRemitos ?? false;
    }

    /// <inheritdoc />
    public async Task<bool> PermiteImportacionAsync(Guid tenantId, CancellationToken ct = default)
    {
        var tenant = await _unitOfWork.Tenants.GetWithPlanAsync(tenantId, ct);
        return tenant?.Plan?.PermiteImportacion ?? false;
    }
}
