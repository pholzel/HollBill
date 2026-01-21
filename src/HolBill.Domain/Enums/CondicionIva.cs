using System.ComponentModel;

namespace HolBill.Domain.Enums;

/// <summary>
/// Condición del contribuyente frente al IVA.
/// </summary>
public enum CondicionIva
{
    [Description("Responsable Inscripto")]
    RI,

    [Description("Monotributista")]
    MO,

    [Description("Consumidor Final")]
    CF,

    [Description("Exento")]
    EX,

    [Description("No Responsable")]
    NR
}
