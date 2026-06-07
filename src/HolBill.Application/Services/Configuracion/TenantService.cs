using System.Security.Cryptography.X509Certificates;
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
    private readonly IStorageService _fileStorage;  // ✅ Inyectar servicio
    private readonly ILogger<TenantService> _logger;

    public TenantService(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IStorageService fileStorage,
        ILogger<TenantService> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _fileStorage = fileStorage;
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
            MonedaDefaultId = tenant.MonedaDefaultId,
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
        tenant.FechaInicioActividades = request.FechaInicioActividades;
//        tenant.Logo = request.Logo;
        tenant.MonedaDefaultId = request.MonedaDefaultId;

        await ProcessLogoAsync(tenant, request.Logo, ct);

        tenant.UpdatedAt = DateTime.UtcNow;
        tenant.UpdatedBy = _currentUser.UserId;

        await _unitOfWork.Tenants.UpdateAsync(tenant, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Tenant actualizado: {TenantId}", tenant.Id);

        return await GetCurrentAsync(ct);
    }

    /// <summary>
    /// Procesa el logo: elimina anterior, guarda nuevo si viene Base64
    /// </summary>
    private async Task ProcessLogoAsync(Tenant tenant, string? logoData, CancellationToken ct)
    {
        // Caso 1: null o vacío → Eliminar logo
        if (string.IsNullOrWhiteSpace(logoData))
        {
            if (!string.IsNullOrWhiteSpace(tenant.Logo))
            {
                await _fileStorage.EliminarArchivoAsync(tenant.Logo, ct);
                tenant.Logo = null;
                _logger.LogInformation("Logo eliminado para tenant {TenantId}", tenant.Id);
            }
            return;
        }

        // Caso 2: Es Base64 (empieza con "data:image/")
        if (logoData.StartsWith("data:image/"))
        {
            try
            {
                // Parsear Base64
                var base64Data = logoData.Split(',')[1];
                var bytes = Convert.FromBase64String(base64Data);

                // Detectar extensión desde el MIME type
                var mimeType = logoData.Substring(5, logoData.IndexOf(';') - 5); // "image/png"
                var extension = mimeType.Split('/')[1]; // "png"
                extension = $".{extension}";

                // Validar tamaño (máximo 2MB)
                if (bytes.Length > 2 * 1024 * 1024)
                {
                    throw new InvalidOperationException("El logo no puede superar 2MB");
                }

                // Eliminar logo anterior si existe
                if (!string.IsNullOrWhiteSpace(tenant.Logo))
                {
                    await _fileStorage.EliminarArchivoAsync(tenant.Logo, ct);
                }

                // Guardar nuevo logo
                var logoUrl = await _fileStorage.GuardarLogoAsync(tenant.Id, bytes, extension, ct);
                tenant.Logo = logoUrl;

                _logger.LogInformation(
                    "Logo guardado para tenant {TenantId}: {Size} bytes, URL: {Url}", 
                    tenant.Id, bytes.Length, logoUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error procesando logo Base64 para tenant {TenantId}", tenant.Id);
                throw new InvalidOperationException("Error procesando el logo", ex);
            }
        }
        // Caso 3: Es URL (ya guardado anteriormente) → No hacer nada
        else if (logoData.StartsWith("http://") || logoData.StartsWith("https://") || logoData.StartsWith("/"))
        {
            // Ya es una URL válida, mantener
            _logger.LogDebug("Logo ya guardado, manteniendo URL: {Url}", logoData);
        }
        else
        {
            throw new InvalidOperationException("Formato de logo inválido. Debe ser Base64 o URL");
        }
    }    

    /// <inheritdoc />
    public async Task<CertificadoArcaDto> ConfigurarCertificadoArcaAsync(
        byte[] archivoPfx,
        string password,
        CancellationToken ct = default)
    {
        var tenantId = _currentUser.TenantId;

        // Validar que el .p12 sea válido y extraer vencimiento
        DateTime? vencimiento;
        try
        {
            using var cert = new X509Certificate2(archivoPfx, password, X509KeyStorageFlags.EphemeralKeySet);
            vencimiento = cert.NotAfter;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Certificado inválido para tenant {TenantId}", tenantId);
            throw new InvalidOperationException("El archivo o la contraseña del certificado son incorrectos.");
        }

        // Guardar el .p12 cifrado en storage y el password por separado
        await _fileStorage.GuardarCertificadoAsync(tenantId, archivoPfx, ct);
        await _fileStorage.GuardarPasswordCertificadoAsync(tenantId, password, ct);

        // Marcar el tenant como configurado
        var tenant = await _unitOfWork.Tenants.GetByIdAsync(tenantId, ct)
            ?? throw new NotFoundException("Tenant", tenantId);

        tenant.ArcaConfigurado = true;
        tenant.ArcaCertificadoVencimiento = vencimiento;
        tenant.UpdatedAt = DateTime.UtcNow;
        tenant.UpdatedBy = _currentUser.UserId;

        await _unitOfWork.Tenants.UpdateAsync(tenant, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Certificado ARCA configurado para tenant {TenantId}, vence: {Vencimiento}",
            tenantId, vencimiento);

        return new CertificadoArcaDto(
            Configurado: true,
            Vencimiento: vencimiento,
            Mensaje: $"Certificado configurado correctamente. Vence el {vencimiento:dd/MM/yyyy}."
        );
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

        var inicioMes = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);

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
        var inicioMes = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        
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
