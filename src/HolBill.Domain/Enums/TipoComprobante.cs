using System.ComponentModel;

namespace HolBill.Domain.Enums;

/// <summary>
/// Tipos de comprobantes fiscales soportados por el sistema.
/// </summary>
public enum TipoComprobante
{
    [Description("Factura A")]
    FA,

    [Description("Factura B")]
    FB,

    [Description("Factura C")]
    FC,

    [Description("Nota de Crédito A")]
    NCA,

    [Description("Nota de Crédito B")]
    NCB,

    [Description("Nota de Crédito C")]
    NCC,

    [Description("Nota de Débito A")]
    NDA,

    [Description("Nota de Débito B")]
    NDB,

    [Description("Nota de Débito C")]
    NDC,

    [Description("Remito X")]
    RX
}
