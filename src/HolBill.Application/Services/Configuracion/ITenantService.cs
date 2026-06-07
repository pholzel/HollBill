using HolBill.Application.DTOs.Configuracion;
using HolBill.Domain.Entities;

namespace HolBill.Application.Services.Configuracion;

public interface ITenantService
{
    // Datos del tenant
    Task<TenantDto> GetCurrentAsync(CancellationToken ct = default);
    Task<TenantDto> UpdateAsync(UpdateTenantRequest request, CancellationToken ct = default);
    Task<CertificadoArcaDto> ConfigurarCertificadoArcaAsync(byte[] archivoPfx, string password, CancellationToken ct = default);

    // Plan y l�mites
    Task<PlanLimit> GetPlanAsync(Guid tenantId, CancellationToken ct = default);
    Task<LimitesPlanDto> GetLimitesAsync(CancellationToken ct = default);
    Task<LimitesPlanDto> GetLimitesAsync(Guid tenantId, CancellationToken ct = default);

    // Verificaci�n de l�mites
    Task<bool> CanAddClienteAsync(Guid tenantId, CancellationToken ct = default);
    Task<bool> CanAddProductoAsync(Guid tenantId, CancellationToken ct = default);
    Task<bool> CanAddComprobanteAsync(Guid tenantId, CancellationToken ct = default);
    Task<bool> CanAddPuntoVentaAsync(Guid tenantId, CancellationToken ct = default);
    Task<bool> CanAddUserAsync(Guid tenantId, CancellationToken ct = default);

    // Permisos del plan
    Task<bool> PermiteDescuentosAsync(Guid tenantId, CancellationToken ct = default);
    Task<bool> PermiteRemitosAsync(Guid tenantId, CancellationToken ct = default);
    Task<bool> PermiteImportacionAsync(Guid tenantId, CancellationToken ct = default);
}
