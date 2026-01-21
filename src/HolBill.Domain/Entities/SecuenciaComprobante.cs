using HolBill.Domain.Entities.Base;
using HolBill.Domain.Enums;

namespace HolBill.Domain.Entities;

/// <summary>
/// Controla la numeración secuencial por punto de venta y tipo de comprobante.
/// </summary>
public class SecuenciaComprobante : BaseEntity
{
    /// <summary>
    /// FK → PuntosVenta
    /// </summary>
    public Guid PuntoVentaId { get; set; }
    public PuntoVenta PuntoVenta { get; set; } = null!;

    /// <summary>
    /// Tipo de comprobante (FA, FB, FC, NCA, etc.)
    /// </summary>
    public TipoComprobante TipoComprobante { get; set; }

    /// <summary>
    /// Último número utilizado
    /// </summary>
    public long UltimoNumero { get; set; } = 0;
}
