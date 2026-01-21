using System.ComponentModel;

namespace HolBill.Domain.Enums;

/// <summary>
/// Tipo de ítem: Producto o Servicio.
/// </summary>
public enum TipoProducto
{
    [Description("Producto")]
    P,

    [Description("Servicio")]
    S
}
