using HolBill.Domain.Entities.Base;
using HolBill.Domain.Enums;

namespace HolBill.Domain.Entities;

/// <summary>
/// Catálogo de productos y servicios. Cada tenant tiene su propio catálogo.
/// </summary>
public class Producto : BaseEntity, IAuditableEntity, ITenantEntity
{
    /// <summary>
    /// FK → Tenants
    /// </summary>
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;

    /// <summary>
    /// Código interno (opcional)
    /// </summary>
    public string? Codigo { get; set; }

    /// <summary>
    /// Descripción del producto/servicio
    /// </summary>
    public string Descripcion { get; set; } = null!;

    /// <summary>
    /// Tipo: P=Producto, S=Servicio
    /// </summary>
    public TipoProducto Tipo { get; set; } = TipoProducto.P;

    /// <summary>
    /// Precio unitario (hasta 4 decimales)
    /// </summary>
    public decimal PrecioUnitario { get; set; }

    /// <summary>
    /// FK → Monedas
    /// </summary>
    public Guid MonedaId { get; set; }
    public Moneda Moneda { get; set; } = null!;

    /// <summary>
    /// Código unidad de medida (UN, HS, KG, etc.)
    /// </summary>
    public UnidadMedida UnidadMedida { get; set; } = UnidadMedida.UN;

    /// <summary>
    /// Alícuota IVA (21, 10.5, 27, 0)
    /// </summary>
    public decimal AlicuotaIva { get; set; } = 21.00m;

    /// <summary>
    /// % descuento fijo para este producto (suscripción)
    /// </summary>
    public decimal? DescuentoPct { get; set; }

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
    public ICollection<DescuentoCantidad> DescuentosCantidad { get; set; } = new List<DescuentoCantidad>();
    public ICollection<ComprobanteDetalle> ComprobanteDetalles { get; set; } = new List<ComprobanteDetalle>();
}
