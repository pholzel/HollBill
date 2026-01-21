namespace HolBill.Domain.Exceptions;

/// <summary>
/// Excepción para errores de validación.
/// </summary>
public class ValidationException : DomainException
{
    /// <summary>
    /// Detalles de los errores de validación por campo
    /// </summary>
    public IEnumerable<FieldError>? Details { get; }

    public ValidationException(string code, string message, IEnumerable<FieldError>? details = null)
        : base(code, message)
    {
        Details = details;
    }

    public ValidationException(string message)
        : base("VALIDATION_ERROR", message)
    {
    }

    public ValidationException(string field, string message)
        : base("VALIDATION_ERROR", message)
    {
        Details = new[] { new FieldError(field, message) };
    }

    public ValidationException(IEnumerable<FieldError> details)
        : base("VALIDATION_ERROR", "Error de validación")
    {
        Details = details;
    }
}

/// <summary>
/// Representa un error de validación en un campo específico.
/// </summary>
public record FieldError(string Field, string Message);
