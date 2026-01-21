namespace HolBill.Infrastructure.Configuration;

/// <summary>
/// Configuración para integración con ARCA (ex AFIP).
/// </summary>
public class ArcaSettings
{
    public const string SectionName = "Arca";

    /// <summary>
    /// URL del servicio de autenticación WSAA.
    /// </summary>
    public string WsaaUrl { get; set; } = string.Empty;

    /// <summary>
    /// URL del servicio de facturación WSFEv1.
    /// </summary>
    public string WsfeUrl { get; set; } = string.Empty;

    /// <summary>
    /// Ruta donde se almacenan los certificados.
    /// </summary>
    public string CertificatePath { get; set; } = "./certs/";

    /// <summary>
    /// Tiempo de caché del ticket de acceso en minutos.
    /// </summary>
    public int TicketCacheMinutes { get; set; } = 720;

    /// <summary>
    /// Timeout para requests en segundos.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Indica si es ambiente de producción.
    /// </summary>
    public bool IsProduction { get; set; } = false;
}
