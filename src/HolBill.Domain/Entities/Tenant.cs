using HolBill.Domain.Entities.Base;
using HolBill.Domain.Enums;

namespace HolBill.Domain.Entities;

/// <summary>
/// Representa cada cuenta/empresa emisora de comprobantes.
/// Contiene los datos fiscales del contribuyente.
/// </summary>
public class Tenant : BaseEntity, IAuditableEntity
{
    /// <summary>
    /// FK → PlanLimits. Plan activo del tenant
    /// </summary>
    public Guid PlanId { get; set; }
    public PlanLimit Plan { get; set; } = null!;

    /// <summary>
    /// CUIT del contribuyente (sin guiones, 11 dígitos)
    /// </summary>
    public string Cuit { get; set; } = null!;

    /// <summary>
    /// Razón social o nombre del contribuyente
    /// </summary>
    public string RazonSocial { get; set; } = null!;

    /// <summary>
    /// Nombre de fantasía (opcional)
    /// </summary>
    public string? NombreFantasia { get; set; }

    /// <summary>
    /// Condición frente al IVA
    /// </summary>
    public CondicionIva CondicionIva { get; set; }

    /// <summary>
    /// Domicilio fiscal
    /// </summary>
    public string Domicilio { get; set; } = null!;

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
    /// Email de contacto del tenant
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Teléfono de contacto
    /// </summary>
    public string? Telefono { get; set; }

    /// <summary>
    /// Fecha inicio de actividades
    /// </summary>
    public DateOnly FechaInicioActividades { get; set; }

    /// <summary>
    /// URL del logo (para PDF)
    /// </summary>
    public string? Logo { get; set; }

    /// <summary>
    /// Moneda por defecto del tenant (FK → Monedas)
    /// </summary>
    public Guid? MonedaDefaultId { get; set; }
    public Moneda? MonedaDefault { get; set; }

    /// <summary>
    /// Indica si el tenant usa su propio certificado ARCA.
    /// Si es false, se usa el certificado global de HolSoft (Modelo B).
    /// </summary>
    public bool ArcaConfigurado { get; set; } = false;

    /// <summary>
    /// Ruta al certificado propio del tenant en Storage (opcional).
    /// Solo aplica cuando ArcaConfigurado = true.
    /// </summary>
    public string? ArcaCertificadoPath { get; set; }

    /// <summary>
    /// Password del certificado del tenant, encriptado con AES-256.
    /// </summary>
    public string? ArcaCertificadoPasswordEncriptado { get; set; }

    /// <summary>
    /// Fecha de vencimiento del certificado propio del tenant.
    /// </summary>
    public DateTime? ArcaCertificadoVencimiento { get; set; }

    /// <summary>
    /// Tenant activo
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Soft delete
    /// </summary>
    public bool IsDeleted { get; set; } = false;

    // Auditoría
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }

    // Navegación
    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    public ICollection<PuntoVenta> PuntosVenta { get; set; } = new List<PuntoVenta>();
    public ICollection<Comprobante> Comprobantes { get; set; } = new List<Comprobante>();
}
