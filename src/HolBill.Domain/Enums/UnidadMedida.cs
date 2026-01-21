using System.ComponentModel;

namespace HolBill.Domain.Enums;

/// <summary>
/// Unidades de medida para productos y servicios.
/// </summary>
public enum UnidadMedida
{
    [Description("Unidad")]
    UN,

    [Description("Hora")]
    HS,

    [Description("Mes")]
    MES,

    [Description("Kilogramo")]
    KG,

    [Description("Litro")]
    LT,

    [Description("Metro")]
    MT,

    [Description("Metro cuadrado")]
    M2,

    [Description("Servicio")]
    SRV
}
