// ============================================
// ARCHIVO: src/HolBill.Domain/Enums/TipoGravamen.cs
// Enum para distinguir entre operaciones gravadas, exentas y no gravadas
// ============================================

using System.ComponentModel;

namespace HolBill.Domain.Enums;

/// <summary>
/// Tipo de gravamen aplicable a un producto o servicio según normativa AFIP/ARCA.
/// </summary>
public enum TipoGravamen
{
    /// <summary>
    /// Operación gravada con IVA (alícuotas: 10.5%, 21%, 27%)
    /// </summary>
    [Description("Gravado")]
    Gravado,

    /// <summary>
    /// Operación exenta de IVA (alícuota 0%).
    /// Ejemplos: libros, periódicos, algunos medicamentos, leche, pan
    /// </summary>
    [Description("Exento")]
    Exento,

    /// <summary>
    /// Operación no gravada (no alcanzada por IVA).
    /// Ejemplos: exportaciones, servicios prestados en el exterior, 
    /// servicios digitales a no residentes, servicios médicos y educativos
    /// </summary>
    [Description("No Gravado")]
    NoGravado
}
