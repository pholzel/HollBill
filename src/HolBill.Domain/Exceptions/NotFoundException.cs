namespace HolBill.Domain.Exceptions;

/// <summary>
/// Excepción cuando un recurso no es encontrado.
/// </summary>
public class NotFoundException : DomainException
{
    public NotFoundException(string entity, Guid id)
        : base("NOT_FOUND", $"{entity} con ID {id} no encontrado")
    {
    }

    public NotFoundException(string entity, string identifier)
        : base("NOT_FOUND", $"{entity} '{identifier}' no encontrado")
    {
    }

    public NotFoundException(string message)
        : base("NOT_FOUND", message)
    {
    }
}
