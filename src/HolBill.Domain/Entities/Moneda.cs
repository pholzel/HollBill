using HolBill.Domain.Entities.Base;

namespace HolBill.Domain.Entities;

/// <summary>
/// Catálogo de monedas. Preparado para multi-moneda.
/// Inicialmente solo ARS.
/// </summary>
public class Moneda : BaseEntity
{
    /// <summary>
    /// Código ISO 4217 (ARS, USD, EUR)
    /// </summary>
    public string Codigo { get; set; } = null!;

    /// <summary>
    /// Nombre (Peso Argentino, Dólar, etc.)
    /// </summary>
    public string Nombre { get; set; } = null!;

    /// <summary>
    /// Símbolo ($, US$, €)
    /// </summary>
    public string Simbolo { get; set; } = null!;

    /// <summary>
    /// Código de moneda para ARCA (PES=Pesos, DOL=Dólares, etc.)
    /// </summary>
    public string CodigoArca { get; set; } = "PES";

    /// <summary>
    /// Decimales para mostrar
    /// </summary>
    public int DecimalesStr { get; set; } = 2;

    /// <summary>
    /// Moneda por defecto del sistema
    /// </summary>
    public bool IsDefault { get; set; } = false;

    /// <summary>
    /// Moneda habilitada
    /// </summary>
    public bool IsActive { get; set; } = true;

    // Navegación
    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    public ICollection<Comprobante> Comprobantes { get; set; } = new List<Comprobante>();
}
