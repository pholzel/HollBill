namespace HolBill.Infrastructure.Configuration;

/// <summary>
/// Configuración de CORS (Cross-Origin Resource Sharing).
/// </summary>
public class CorsSettings
{
    /// <summary>
    /// Orígenes permitidos para CORS.
    /// </summary>
    public string[] AllowedOrigins { get; set; } = Array.Empty<string>();
}
