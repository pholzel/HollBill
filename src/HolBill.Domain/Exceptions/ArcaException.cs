namespace HolBill.Domain.Exceptions;

/// <summary>
/// Excepción para errores de integración con ARCA (ex AFIP).
/// </summary>
public class ArcaException : DomainException
{
    /// <summary>
    /// Código de error de ARCA
    /// </summary>
    public string? ArcaErrorCode { get; }

    /// <summary>
    /// Mensaje original de ARCA
    /// </summary>
    public string? ArcaMessage { get; }

    /// <summary>
    /// Indica si el error es recuperable (puede reintentarse)
    /// </summary>
    public bool IsRetryable { get; }

    public ArcaException(string message)
        : base("ARCA_ERROR", message)
    {
        IsRetryable = false;
    }

    public ArcaException(string arcaErrorCode, string arcaMessage, bool isRetryable = false)
        : base("ARCA_ERROR", $"Error ARCA [{arcaErrorCode}]: {arcaMessage}")
    {
        ArcaErrorCode = arcaErrorCode;
        ArcaMessage = arcaMessage;
        IsRetryable = isRetryable;
    }

    public ArcaException(string message, Exception innerException)
        : base("ARCA_ERROR", message, innerException)
    {
        IsRetryable = true; // Errores de conexión generalmente son recuperables
    }

    /// <summary>
    /// Códigos de error de ARCA que pueden reintentarse
    /// </summary>
    public static readonly string[] RetryableCodes = { "600", "10048" };

    /// <summary>
    /// Determina si un código de error es recuperable
    /// </summary>
    public static bool IsCodeRetryable(string? code)
    {
        if (string.IsNullOrEmpty(code)) return false;
        return RetryableCodes.Contains(code);
    }
}
