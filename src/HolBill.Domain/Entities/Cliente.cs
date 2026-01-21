using HolBill.Domain.Entities.Base;
using HolBill.Domain.Enums;

namespace HolBill.Domain.Entities;

/// <summary>
/// Clientes/receptores de comprobantes. Cada tenant tiene su propio catálogo.
/// </summary>
public class Cliente : BaseEntity, IAuditableEntity, ITenantEntity
{
    /// <summary>
    /// FK → Tenants
    /// </summary>
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;

    /// <summary>
    /// Tipo de documento: CUIT, CUIL, DNI
    /// </summary>
    public TipoDocumento TipoDocumento { get; set; }

    /// <summary>
    /// Número de documento (sin guiones ni puntos)
    /// </summary>
    public string NumeroDocumento { get; set; } = null!;

    /// <summary>
    /// Razón social o nombre
    /// </summary>
    public string RazonSocial { get; set; } = null!;

    public string? NombreFantasia { get; set; }

    /// <summary>
    /// Condición frente al IVA
    /// </summary>
    public CondicionIva CondicionIva { get; set; }

    /// <summary>
    /// Domicilio
    /// </summary>
    public string? Domicilio { get; set; }

    /// <summary>
    /// Localidad
    /// </summary>
    public string? Localidad { get; set; }

    /// <summary>
    /// Provincia
    /// </summary>
    public string? Provincia { get; set; }

    /// <summary>
    /// Código postal
    /// </summary>
    public string? CodigoPostal { get; set; }

    /// <summary>
    /// Email para envío de comprobantes
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Teléfono
    /// </summary>
    public string? Telefono { get; set; }

    /// <summary>
    /// % descuento fijo para este cliente (suscripción)
    /// </summary>
    public decimal? DescuentoPct { get; set; }

    /// <summary>
    /// Notas internas
    /// </summary>
    public string? Notas { get; set; }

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
    public ICollection<Comprobante> Comprobantes { get; set; } = new List<Comprobante>();
}
