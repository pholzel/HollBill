using HolBill.Domain.Entities.Base;
using HolBill.Domain.Enums;

namespace HolBill.Domain.Entities;

/// <summary>
/// Líneas de detalle de cada comprobante.
/// </summary>
public class ComprobanteDetalle : BaseEntity
{
    /// <summary>
    /// FK → Comprobantes
    /// </summary>
    public Guid ComprobanteId { get; set; }
    public Comprobante Comprobante { get; set; } = null!;

    /// <summary>
    /// FK → Productos (null si ocasional)
    /// </summary>
    public Guid? ProductoId { get; set; }
    public Producto? Producto { get; set; }

    /// <summary>
    /// Orden de la línea
    /// </summary>
    public int Orden { get; set; }

    /// <summary>
    /// Código producto (snapshot)
    /// </summary>
    public string? Codigo { get; set; }

    /// <summary>
    /// Descripción (snapshot)
    /// </summary>
    public string Descripcion { get; set; } = null!;

    /// <summary>
    /// Cantidad
    /// </summary>
    public decimal Cantidad { get; set; }

    /// <summary>
    /// Unidad de medida (snapshot)
    /// </summary>
    public UnidadMedida UnidadMedida { get; set; }

    /// <summary>
    /// Precio unitario sin IVA
    /// </summary>
    public decimal PrecioUnitario { get; set; }

    /// <summary>
    /// Porcentaje de descuento aplicado
    /// </summary>
    public decimal DescuentoPct { get; set; } = 0;

    /// <summary>
    /// Origen del descuento: C=Cliente, P=Producto, Q=Cantidad, M=Manual
    /// </summary>
    public OrigenDescuento? DescuentoOrigen { get; set; }

    /// <summary>
    /// Tipo de gravamen aplicable al item
    /// </summary>
    public TipoGravamen Gravamen { get; set; } = TipoGravamen.Gravado;

    /// <summary>
    /// Subtotal línea (sin IVA)
    /// </summary>
    public decimal Subtotal { get; set; }

    /// <summary>
    /// Alícuota IVA aplicada
    /// </summary>
    public decimal AlicuotaIva { get; set; }

    /// <summary>
    /// Monto IVA de la línea (0 en Factura B/C)
    /// </summary>
    public decimal MontoIva { get; set; } = 0;

    /// <summary>
    /// Total línea (con IVA si corresponde)
    /// </summary>
    public decimal Total { get; set; }

    #region Métodos de dominio

    /// <summary>
    /// Calcula el subtotal de la línea (cantidad * precio - descuento)
    /// </summary>
    public void CalcularSubtotal()
    {
        var subtotalBruto = Cantidad * PrecioUnitario;
        var montoDescuento = subtotalBruto * (DescuentoPct / 100);
        Subtotal = subtotalBruto - montoDescuento;
    }

    /// <summary>
    /// Calcula el IVA y total de la línea
    /// </summary>
    /// <param name="discriminaIva">True si el comprobante discrimina IVA (Factura A)</param>
    public void CalcularTotales(bool discriminaIva)
    {
        CalcularSubtotal();
        
        if (discriminaIva)
        {
            MontoIva = Subtotal * (AlicuotaIva / 100);
            Total = Subtotal + MontoIva;
        }
        else
        {
            // Factura B/C: el IVA está incluido en el precio
            MontoIva = 0;
            Total = Subtotal;
        }
    }

    #endregion
}
