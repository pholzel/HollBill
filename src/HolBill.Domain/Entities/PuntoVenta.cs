using HolBill.Domain.Entities.Base;

namespace HolBill.Domain.Entities;

/// <summary>
/// Puntos de venta habilitados en ARCA.
/// Plan gratuito permite uno.
/// </summary>
public class PuntoVenta : BaseEntity, IAuditableEntity, ITenantEntity
{
    /// <summary>
    /// FK → Tenants
    /// </summary>
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;

    /// <summary>
    /// Número de punto de venta (1-99999)
    /// </summary>
    public int Numero { get; set; }

    /// <summary>
    /// Nombre descriptivo
    /// </summary>
    public string? Nombre { get; set; }

    /// <summary>
    /// Domicilio del punto de venta
    /// </summary>
    public string? Domicilio { get; set; }

    /// <summary>
    /// Punto de venta por defecto
    /// </summary>
    public bool IsDefault { get; set; } = false;

    /// <summary>
    /// Activo (controlado por usuario)
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Soft delete (si tiene comprobantes)
    /// </summary>
    public bool IsDeleted { get; set; } = false;

    // Auditoría
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }

    // Navegación
    public ICollection<SecuenciaComprobante> Secuencias { get; set; } = new List<SecuenciaComprobante>();
    public ICollection<Comprobante> Comprobantes { get; set; } = new List<Comprobante>();
}
