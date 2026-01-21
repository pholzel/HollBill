using System.Net;
using System.Net.Mail;
using HolBill.Application.Interfaces.External;
using HolBill.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HolBill.Infrastructure.Services.Email;

/// <summary>
/// Servicio de envío de emails usando SMTP
/// </summary>
public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly EmailSettings _settings;

    public EmailService(
        ILogger<EmailService> logger,
        IOptions<EmailSettings> settings)
    {
        _logger = logger;
        _settings = settings.Value;
    }

    /// <summary>
    /// Envía un email con adjuntos opcionales
    /// </summary>
    public async Task<bool> EnviarEmailAsync(EmailMessage mensaje, CancellationToken ct = default)
    {
        try
        {
            using var client = CreateSmtpClient();
            using var mailMessage = new MailMessage
            {
                From = new MailAddress(_settings.FromEmail, _settings.FromName),
                Subject = mensaje.Asunto,
                Body = mensaje.CuerpoHtml,
                IsBodyHtml = true
            };

            mailMessage.To.Add(new MailAddress(mensaje.Para, mensaje.ParaNombre));

            if (!string.IsNullOrEmpty(mensaje.ResponderA))
            {
                mailMessage.ReplyToList.Add(new MailAddress(mensaje.ResponderA));
            }

            // Agregar adjuntos
            if (mensaje.Adjuntos != null)
            {
                foreach (var adjunto in mensaje.Adjuntos)
                {
                    var attachment = new Attachment(
                        new MemoryStream(adjunto.Contenido),
                        adjunto.NombreArchivo,
                        adjunto.ContentType);
                    mailMessage.Attachments.Add(attachment);
                }
            }

            await client.SendMailAsync(mailMessage, ct);

            _logger.LogInformation("Email enviado a {Para}: {Asunto}", mensaje.Para, mensaje.Asunto);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enviando email a {Para}", mensaje.Para);
            return false;
        }
    }

    /// <summary>
    /// Envía email de verificación de cuenta
    /// </summary>
    public async Task<bool> EnviarVerificacionEmailAsync(
        string email, 
        string nombre, 
        string token, 
        CancellationToken ct = default)
    {
        var verificationUrl = $"{_settings.AppBaseUrl}/auth/verify-email?token={token}";

        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #2563eb; color: white; padding: 20px; text-align: center; }}
        .content {{ padding: 30px; background: #f9fafb; }}
        .button {{ display: inline-block; padding: 12px 24px; background: #2563eb; color: white; text-decoration: none; border-radius: 6px; margin: 20px 0; }}
        .footer {{ padding: 20px; text-align: center; color: #6b7280; font-size: 12px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>HolBill</h1>
        </div>
        <div class=""content"">
            <h2>¡Hola {nombre}!</h2>
            <p>Gracias por registrarte en HolBill. Para completar tu registro, por favor verifica tu dirección de email haciendo clic en el siguiente botón:</p>
            <p style=""text-align: center;"">
                <a href=""{verificationUrl}"" class=""button"">Verificar Email</a>
            </p>
            <p>O copia y pega este enlace en tu navegador:</p>
            <p style=""word-break: break-all; color: #6b7280;"">{verificationUrl}</p>
            <p>Este enlace expirará en 24 horas.</p>
            <p>Si no creaste una cuenta en HolBill, puedes ignorar este email.</p>
        </div>
        <div class=""footer"">
            <p>© {DateTime.Now.Year} HolBill - Sistema de Facturación Electrónica</p>
        </div>
    </div>
</body>
</html>";

        var mensaje = new EmailMessage(
            Para: email,
            Asunto: "Verifica tu cuenta de HolBill",
            CuerpoHtml: html,
            ParaNombre: nombre
        );

        return await EnviarEmailAsync(mensaje, ct);
    }

    /// <summary>
    /// Envía email de recuperación de contraseña
    /// </summary>
    public async Task<bool> EnviarRecuperacionPasswordAsync(
        string email, 
        string nombre, 
        string token, 
        CancellationToken ct = default)
    {
        var resetUrl = $"{_settings.AppBaseUrl}/auth/reset-password?token={token}";

        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #2563eb; color: white; padding: 20px; text-align: center; }}
        .content {{ padding: 30px; background: #f9fafb; }}
        .button {{ display: inline-block; padding: 12px 24px; background: #2563eb; color: white; text-decoration: none; border-radius: 6px; margin: 20px 0; }}
        .footer {{ padding: 20px; text-align: center; color: #6b7280; font-size: 12px; }}
        .warning {{ background: #fef3c7; border: 1px solid #f59e0b; padding: 15px; border-radius: 6px; margin: 20px 0; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>HolBill</h1>
        </div>
        <div class=""content"">
            <h2>Hola {nombre}</h2>
            <p>Recibimos una solicitud para restablecer la contraseña de tu cuenta de HolBill.</p>
            <p style=""text-align: center;"">
                <a href=""{resetUrl}"" class=""button"">Restablecer Contraseña</a>
            </p>
            <p>O copia y pega este enlace en tu navegador:</p>
            <p style=""word-break: break-all; color: #6b7280;"">{resetUrl}</p>
            <div class=""warning"">
                <strong>⚠️ Importante:</strong> Este enlace expirará en 24 horas. Si no solicitaste restablecer tu contraseña, ignora este email. Tu cuenta permanecerá segura.
            </div>
        </div>
        <div class=""footer"">
            <p>© {DateTime.Now.Year} HolBill - Sistema de Facturación Electrónica</p>
        </div>
    </div>
</body>
</html>";

        var mensaje = new EmailMessage(
            Para: email,
            Asunto: "Restablecer contraseña de HolBill",
            CuerpoHtml: html,
            ParaNombre: nombre
        );

        return await EnviarEmailAsync(mensaje, ct);
    }

    /// <summary>
    /// Envía comprobante por email
    /// </summary>
    public async Task<bool> EnviarComprobanteAsync(
        string email, 
        string nombreCliente, 
        string tipoComprobante, 
        string numero, 
        byte[] pdfBytes, 
        string? mensajeAdicional = null, 
        CancellationToken ct = default)
    {
        var tipoDescripcion = GetTipoComprobanteDescripcion(tipoComprobante);

        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: #2563eb; color: white; padding: 20px; text-align: center; }}
        .content {{ padding: 30px; background: #f9fafb; }}
        .comprobante-info {{ background: white; border: 1px solid #e5e7eb; padding: 20px; border-radius: 8px; margin: 20px 0; }}
        .footer {{ padding: 20px; text-align: center; color: #6b7280; font-size: 12px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>HolBill</h1>
        </div>
        <div class=""content"">
            <h2>Estimado/a {nombreCliente}</h2>
            <p>Adjuntamos el siguiente comprobante electrónico:</p>
            <div class=""comprobante-info"">
                <p><strong>{tipoDescripcion}</strong></p>
                <p>Número: {numero}</p>
            </div>
            {(string.IsNullOrEmpty(mensajeAdicional) ? "" : $"<p>{mensajeAdicional}</p>")}
            <p>El comprobante se encuentra adjunto en formato PDF.</p>
            <p>Saludos cordiales.</p>
        </div>
        <div class=""footer"">
            <p>Este comprobante fue generado a través de HolBill</p>
            <p>Sistema de Facturación Electrónica</p>
        </div>
    </div>
</body>
</html>";

        var adjunto = new EmailAdjunto(
            NombreArchivo: $"{tipoComprobante}_{numero.Replace("-", "_")}.pdf",
            Contenido: pdfBytes,
            ContentType: "application/pdf"
        );

        var mensaje = new EmailMessage(
            Para: email,
            Asunto: $"{tipoDescripcion} {numero}",
            CuerpoHtml: html,
            ParaNombre: nombreCliente,
            Adjuntos: new List<EmailAdjunto> { adjunto }
        );

        return await EnviarEmailAsync(mensaje, ct);
    }

    #region Helpers

    private SmtpClient CreateSmtpClient()
    {
        var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
        {
            EnableSsl = _settings.EnableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network
        };

        if (!string.IsNullOrEmpty(_settings.SmtpUser))
        {
            client.Credentials = new NetworkCredential(
                _settings.SmtpUser,
                _settings.SmtpPassword);
        }

        return client;
    }

    private static string GetTipoComprobanteDescripcion(string tipo)
    {
        return tipo.ToUpperInvariant() switch
        {
            "FA" => "Factura A",
            "FB" => "Factura B",
            "FC" => "Factura C",
            "NCA" => "Nota de Crédito A",
            "NCB" => "Nota de Crédito B",
            "NCC" => "Nota de Crédito C",
            "NDA" => "Nota de Débito A",
            "NDB" => "Nota de Débito B",
            "NDC" => "Nota de Débito C",
            "RX" => "Remito X",
            _ => tipo
        };
    }

    #endregion
}
