namespace HolBill.Domain.Entities.Base;

/// <summary>
/// Clase base para todas las entidades del dominio.
/// Incluye Id y campos de auditoría de fechas.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
