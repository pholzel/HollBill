// ============================================
// ARCHIVO: src/HolBill.Domain/Exceptions/ConflictException.cs
// NUEVA: Excepción para conflictos (HTTP 409)
// ============================================

namespace HolBill.Domain.Exceptions;

/// <summary>
/// Excepción para conflictos de recursos (HTTP 409).
/// Se usa cuando una operación no puede completarse debido a un conflicto
/// con el estado actual del recurso.
/// </summary>
public class ConflictException : Exception
{
    public string Code { get; } = "CONFLICT";  // Ya no nullable
    
    public ConflictException(string message) 
        : base(message)
    {
        Code = "CONFLICT";
    }

    public ConflictException(string message, string code) 
        : base(message)
    {
        Code = code;
    }

    public ConflictException(string entity, object key) 
        : base($"Ya existe {entity} con identificador {key}")
    {
        Code = $"{entity.ToUpperInvariant()}_EXISTS";
    }

    public ConflictException(string message, Exception innerException) 
        : base(message, innerException)
    {
        Code = "CONFLICT";
    }
}