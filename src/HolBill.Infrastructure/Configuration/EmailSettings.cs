namespace HolBill.Infrastructure.Configuration;

/// <summary>
/// Configuración para envío de emails.
/// </summary>
public class EmailSettings
{
    public const string SectionName = "Email";

    /// <summary>
    /// URL base de la aplicación para links en emails
    /// </summary>
    public string AppBaseUrl { get; set; } = "https://app.holbill.com";

    /// <summary>
    /// Host del servidor SMTP.
    /// </summary>
    public string SmtpHost { get; set; } = string.Empty;

    /// <summary>
    /// Puerto del servidor SMTP.
    /// </summary>
    public int SmtpPort { get; set; } = 587;

    /// <summary>
    /// Usuario para autenticación SMTP.
    /// </summary>
    public string SmtpUser { get; set; } = string.Empty;

    /// <summary>
    /// Contraseña para autenticación SMTP.
    /// </summary>
    public string SmtpPassword { get; set; } = string.Empty;

    /// <summary>
    /// Email del remitente.
    /// </summary>
    public string FromEmail { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del remitente.
    /// </summary>
    public string FromName { get; set; } = "HolBill";

    /// <summary>
    /// Habilitar SSL/TLS.
    /// </summary>
    public bool EnableSsl { get; set; } = true;
}
