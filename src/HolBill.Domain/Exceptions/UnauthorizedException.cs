namespace HolBill.Domain.Exceptions;

/// <summary>
/// Excepción cuando el usuario no está autenticado o las credenciales son inválidas.
/// </summary>
public class UnauthorizedException : DomainException
{
    public UnauthorizedException(string message = "No autorizado")
        : base("UNAUTHORIZED", message)
    {
    }

    public UnauthorizedException(string code, string message)
        : base(code, message)
    {
    }
}
