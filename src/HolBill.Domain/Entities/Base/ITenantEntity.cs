namespace HolBill.Domain.Entities.Base;

/// <summary>
/// Interfaz para entidades que pertenecen a un tenant específico.
/// Se usa para aplicar filtros globales de multi-tenancy.
/// </summary>
public interface ITenantEntity
{
    Guid TenantId { get; set; }
    Tenant Tenant { get; set; }
}
