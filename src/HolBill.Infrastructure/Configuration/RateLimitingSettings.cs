namespace HolBill.Infrastructure.Configuration;

/// <summary>
/// Configuración de Rate Limiting para protección contra ataques.
/// </summary>
public class RateLimitingSettings
{
    /// <summary>
    /// Límite de requests permitidos globalmente.
    /// </summary>
    public int GlobalPermitLimit { get; set; } = 1000;

    /// <summary>
    /// Ventana de tiempo en minutos para el límite global.
    /// </summary>
    public int GlobalWindowMinutes { get; set; } = 1;

    /// <summary>
    /// Límite de intentos de login.
    /// </summary>
    public int LoginPermitLimit { get; set; } = 5;

    /// <summary>
    /// Ventana de tiempo en minutos para el límite de login.
    /// </summary>
    public int LoginWindowMinutes { get; set; } = 5;
}
