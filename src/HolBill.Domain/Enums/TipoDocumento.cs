using System.ComponentModel;

namespace HolBill.Domain.Enums;

/// <summary>
/// Tipos de documento de identidad aceptados.
/// </summary>
public enum TipoDocumento
{
    [Description("CUIT")]
    CUIT,

    [Description("CUIL")]
    CUIL,

    [Description("DNI")]
    DNI
}
