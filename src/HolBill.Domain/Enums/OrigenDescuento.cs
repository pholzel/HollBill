using System.ComponentModel;

namespace HolBill.Domain.Enums;

/// <summary>
/// Indica el origen del descuento aplicado a una línea de detalle.
/// </summary>
public enum OrigenDescuento
{
    [Description("Descuento por cliente")]
    C,

    [Description("Descuento por producto")]
    P,

    [Description("Descuento por cantidad")]
    Q,

    [Description("Descuento manual")]
    M
}
