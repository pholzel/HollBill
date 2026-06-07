using HolBill.Domain.Entities.Base;
using HolBill.Domain.Enums;

namespace HolBill.Domain.Entities;

/// <summary>
/// Comprobantes emitidos: facturas, notas de crédito, notas de débito y remitos.
/// </summary>
public class Comprobante : BaseEntity, IAuditableEntity, ITenantEntity
{
    /// <summary>
    /// FK → Tenants
    /// </summary>
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;

    /// <summary>
    /// FK → PuntosVenta
    /// </summary>
    public Guid PuntoVentaId { get; set; }
    public PuntoVenta PuntoVenta { get; set; } = null!;

    /// <summary>
    /// FK → Clientes (null si ocasional)
    /// </summary>
    public Guid? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    /// <summary>
    /// Tipo de comprobante: FA, FB, FC, NCA, NCB, NCC, NDA, NDB, NDC, RX
    /// </summary>
    public TipoComprobante TipoComprobante { get; set; }

    /// <summary>
    /// Número de comprobante (null si borrador)
    /// </summary>
    public long? NumeroComprobante { get; set; }

    /// <summary>
    /// Fecha de emisión
    /// </summary>
    public DateTime Fecha { get; set; }

    #region Snapshot datos del cliente (preserva info fiscal al momento de emisión)
    
    /// <summary>
    /// Tipo documento cliente (snapshot)
    /// </summary>
    public TipoDocumento ClienteTipoDoc { get; set; }

    /// <summary>
    /// Número documento cliente (snapshot)
    /// </summary>
    public string ClienteNumeroDoc { get; set; } = null!;

    /// <summary>
    /// Razón social cliente (snapshot)
    /// </summary>
    public string ClienteRazonSocial { get; set; } = null!;

    /// <summary>
    /// Condición IVA cliente (snapshot)
    /// </summary>
    public CondicionIva ClienteCondicionIva { get; set; }

    /// <summary>
    /// Domicilio cliente (snapshot)
    /// </summary>
    public string? ClienteDomicilio { get; set; }

    #endregion

    /// <summary>
    /// FK → Monedas
    /// </summary>
    public Guid MonedaId { get; set; }
    public Moneda Moneda { get; set; } = null!;

    /// <summary>
    /// Tipo de cambio a ARS
    /// </summary>
    public decimal TipoCambio { get; set; } = 1;

    /// <summary>
    /// Subtotal sin IVA
    /// </summary>
    public decimal Subtotal { get; set; }

    /// <summary>
    /// Total IVA discriminado (0 en Factura B/C)
    /// </summary>
    public decimal TotalIva { get; set; } = 0;

    /// <summary>
    /// Total del comprobante
    /// </summary>
    public decimal Total { get; set; }

    /// <summary>
    /// Código de Autorización Electrónico
    /// </summary>
    public string? CAE { get; set; }

    /// <summary>
    /// Fecha de vencimiento del CAE
    /// </summary>
    public DateOnly? CAEVencimiento { get; set; }

    /// <summary>
    /// Estado: BORRADOR, ERROR, EMITIDA, ENVIADA
    /// </summary>
    public EstadoComprobante Estado { get; set; } = EstadoComprobante.BORRADOR;

    /// <summary>
    /// Mensaje de error de ARCA
    /// </summary>
    public string? ErrorMensaje { get; set; }

    /// <summary>
    /// FK → Comprobantes. Referencia para NC/ND
    /// </summary>
    public Guid? ComprobanteRelId { get; set; }
    public Comprobante? ComprobanteRel { get; set; }

    /// <summary>
    /// Observaciones del comprobante
    /// </summary>
    public string? Observaciones { get; set; }

    /// <summary>
    /// URL del PDF generado
    /// </summary>
    public string? PdfUrl { get; set; }

    /// <summary>
    /// Saldo pendiente después de aplicar NC/ND.
    /// Inicialmente igual a Total, se reduce con NC y aumenta con ND.
    /// </summary>
    public decimal SaldoPendiente { get; set; }

    /// <summary>
    /// Indica si el comprobante en estado ERROR está archivado (oculto de lista principal).
    /// Solo aplica a comprobantes con Estado = ERROR.
    /// </summary>
    public bool IsArchivado { get; set; } = false;

    /// <summary>
    /// FK → Comprobantes. Referencia a la factura generada desde este remito.
    /// Solo aplica a remitos (TipoComprobante = RX).
    /// </summary>
    public Guid? FacturaId { get; set; }
    public Comprobante? Factura { get; set; }

    // Auditoría
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }

    // Navegación
    public ICollection<ComprobanteDetalle> Detalles { get; set; } = new List<ComprobanteDetalle>();
    public ICollection<Comprobante> ComprobantesRelacionados { get; set; } = new List<Comprobante>();
    public ICollection<Comprobante> RemitosFacturados { get; set; } = new List<Comprobante>();

    #region Métodos de dominio

    /// <summary>
    /// Obtiene el número formateado del comprobante (ej: "C 0001-00000123")
    /// </summary>
    public string NumeroFormateado => NumeroComprobante.HasValue
        ? $"{TipoComprobante.ToString().Last()} {PuntoVenta?.Numero:D4}-{NumeroComprobante:D8}"
        : "BORRADOR";

    /// <summary>
    /// Indica si el comprobante puede ser eliminado
    /// </summary>
    public bool PuedeEliminarse => Estado == EstadoComprobante.BORRADOR || Estado == EstadoComprobante.ERROR;

    /// <summary>
    /// Indica si el comprobante discrimina IVA (solo Factura A)
    /// </summary>
    public bool DiscriminaIva => TipoComprobante == Enums.TipoComprobante.FA ||
                                  TipoComprobante == Enums.TipoComprobante.NCA ||
                                  TipoComprobante == Enums.TipoComprobante.NDA;

    /// <summary>
    /// Indica si es una nota de crédito o débito
    /// </summary>
    public bool EsNotaCreditoDebito => TipoComprobante == Enums.TipoComprobante.NCA ||
                                        TipoComprobante == Enums.TipoComprobante.NCB ||
                                        TipoComprobante == Enums.TipoComprobante.NCC ||
                                        TipoComprobante == Enums.TipoComprobante.NDA ||
                                        TipoComprobante == Enums.TipoComprobante.NDB ||
                                        TipoComprobante == Enums.TipoComprobante.NDC;

    /// <summary>
    /// Indica si es un remito (no requiere ARCA)
    /// </summary>
    public bool EsRemito => TipoComprobante == Enums.TipoComprobante.RX;

    #endregion
}
