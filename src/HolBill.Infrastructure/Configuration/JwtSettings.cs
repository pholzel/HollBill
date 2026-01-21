namespace HolBill.Infrastructure.Configuration;

/// <summary>
/// Configuración de JWT para autenticación.
/// </summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";

    /// <summary>
    /// Clave secreta para firmar tokens (mínimo 32 caracteres).
    /// </summary>
    public string Secret { get; set; } = string.Empty;

    /// <summary>
    /// Emisor del token.
    /// </summary>
    public string Issuer { get; set; } = "HolBill";

    /// <summary>
    /// Audiencia del token.
    /// </summary>
    public string Audience { get; set; } = "HolBillApp";

    /// <summary>
    /// Duración del access token en minutos.
    /// </summary>
    public int AccessTokenExpirationMinutes { get; set; } = 60;

    /// <summary>
    /// Duración del refresh token en días.
    /// </summary>
    public int RefreshTokenExpirationDays { get; set; } = 7;
}
