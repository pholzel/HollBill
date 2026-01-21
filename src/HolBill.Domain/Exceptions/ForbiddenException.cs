namespace HolBill.Domain.Exceptions;

/// <summary>
/// Excepción cuando el usuario no tiene permisos para la operación.
/// </summary>
public class ForbiddenException : DomainException
{
    public ForbiddenException(string message = "No tiene permisos para realizar esta operación")
        : base("FORBIDDEN", message)
    {
    }

    public ForbiddenException(string code, string message)
        : base(code, message)
    {
    }
}
