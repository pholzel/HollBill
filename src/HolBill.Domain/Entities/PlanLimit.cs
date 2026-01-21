using HolBill.Domain.Entities.Base;

namespace HolBill.Domain.Entities;

/// <summary>
/// Define los límites y funcionalidades habilitadas para cada plan (gratuito, pagos).
/// </summary>
public class PlanLimit : BaseEntity
{
    /// <summary>
    /// Nombre del plan (Gratuito, Profesional, Enterprise, etc.)
    /// </summary>
    public string Nombre { get; set; } = null!;

    /// <summary>
    /// Código interno del plan (FREE, PRO, ENTERPRISE)
    /// </summary>
    public string Codigo { get; set; } = null!;

    /// <summary>
    /// Máximo de clientes permitidos
    /// </summary>
    public int MaxClientes { get; set; }

    /// <summary>
    /// Máximo de productos permitidos
    /// </summary>
    public int MaxProductos { get; set; }

    /// <summary>
    /// Máximo de comprobantes por mes
    /// </summary>
    public int MaxFacturasMes { get; set; }

    /// <summary>
    /// Máximo de puntos de venta
    /// </summary>
    public int MaxPuntosVenta { get; set; } = 1;

    /// <summary>
    /// Máximo de usuarios por tenant
    /// </summary>
    public int MaxUsuarios { get; set; } = 1;

    /// <summary>
    /// Habilita sistema de descuentos
    /// </summary>
    public bool PermiteDescuentos { get; set; } = false;

    /// <summary>
    /// Habilita emisión de remitos
    /// </summary>
    public bool PermiteRemitos { get; set; } = true;

    /// <summary>
    /// Habilita importación CSV/Excel
    /// </summary>
    public bool PermiteImportacion { get; set; } = true;

    /// <summary>
    /// Precio mensual del plan
    /// </summary>
    public decimal Precio { get; set; } = 0;

    /// <summary>
    /// Plan disponible para nuevos tenants
    /// </summary>
    public bool IsActive { get; set; } = true;

    // Navegación
    public ICollection<Tenant> Tenants { get; set; } = new List<Tenant>();
}
