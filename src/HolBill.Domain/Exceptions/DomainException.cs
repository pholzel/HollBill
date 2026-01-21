namespace HolBill.Domain.Exceptions;

/// <summary>
/// Excepción base para errores de dominio.
/// </summary>
public class DomainException : Exception
{
    /// <summary>
    /// Código de error para identificación programática
    /// </summary>
    public string Code { get; }

    public DomainException(string code, string message) : base(message)
    {
        Code = code;
    }

    public DomainException(string code, string message, Exception innerException) 
        : base(message, innerException)
    {
        Code = code;
    }
}
