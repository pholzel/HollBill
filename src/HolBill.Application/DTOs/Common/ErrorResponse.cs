namespace HolBill.Application.DTOs.Common;

/// <summary>
/// Response estándar para errores de API
/// </summary>
public record ErrorResponse
{
    public ErrorDetail Error { get; init; } = new();
    
    public static ErrorResponse Create(string code, string message, IEnumerable<FieldError>? details = null)
    {
        return new ErrorResponse
        {
            Error = new ErrorDetail
            {
                Code = code,
                Message = message,
                Details = details
            }
        };
    }
}

/// <summary>
/// Detalle del error
/// </summary>
public record ErrorDetail
{
    public string Code { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public IEnumerable<FieldError>? Details { get; init; }
}

/// <summary>
/// Error de campo específico (validación)
/// </summary>
public record FieldError(string Field, string Message);
