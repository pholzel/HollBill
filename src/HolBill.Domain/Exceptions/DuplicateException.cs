namespace HolBill.Domain.Exceptions;

/// <summary>
/// Excepción cuando se intenta crear un registro duplicado.
/// </summary>
public class DuplicateException : DomainException
{
    /// <summary>
    /// Nombre de la entidad
    /// </summary>
    public string? EntityName { get; }

    /// <summary>
    /// Campo que tiene el valor duplicado
    /// </summary>
    public string? FieldName { get; }

    /// <summary>
    /// Valor duplicado
    /// </summary>
    public string? Value { get; }

    public DuplicateException(string message)
        : base("DUPLICATE", message)
    {
    }

    public DuplicateException(string entityName, string fieldName, string value)
        : base("DUPLICATE", $"Ya existe un {entityName} con {fieldName} '{value}'")
    {
        EntityName = entityName;
        FieldName = fieldName;
        Value = value;
    }

    public DuplicateException(string code, string message)
        : base(code, message)
    {
    }
}
