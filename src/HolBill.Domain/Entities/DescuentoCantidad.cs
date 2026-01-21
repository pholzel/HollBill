using HolBill.Domain.Entities.Base;

namespace HolBill.Domain.Entities;

/// <summary>
/// Descuentos escalonados por cantidad para productos.
/// Solo disponible en planes de suscripción.
/// </summary>
public class DescuentoCantidad : BaseEntity
{
    /// <summary>
    /// FK → Productos
    /// </summary>
    public Guid ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;

    /// <summary>
    /// Cantidad mínima para aplicar el descuento
    /// </summary>
    public decimal CantidadMinima { get; set; }

    /// <summary>
    /// Porcentaje de descuento
    /// </summary>
    public decimal DescuentoPct { get; set; }
}
