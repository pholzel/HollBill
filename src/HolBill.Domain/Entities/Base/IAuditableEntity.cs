namespace HolBill.Domain.Entities.Base;

/// <summary>
/// Interfaz para entidades que registran qué usuario las creó y modificó.
/// </summary>
public interface IAuditableEntity
{
    Guid? CreatedBy { get; set; }
    Guid? UpdatedBy { get; set; }
}
