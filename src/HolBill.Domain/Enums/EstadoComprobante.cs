using System.ComponentModel;

namespace HolBill.Domain.Enums;

/// <summary>
/// Estados posibles de un comprobante en el sistema.
/// </summary>
public enum EstadoComprobante
{
    [Description("Borrador - Pendiente de enviar a ARCA")]
    BORRADOR,

    [Description("Error - Error al enviar a ARCA")]
    ERROR,

    [Description("Emitida - Tiene CAE, no enviada al cliente")]
    EMITIDA,

    [Description("Enviada - Enviada al cliente por email")]
    ENVIADA
}
