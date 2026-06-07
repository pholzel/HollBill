using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Xml;
using HolBill.Application.Interfaces.External;
using HolBill.Infrastructure.Configuration;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HolBill.Infrastructure.Services.Arca;

/// <summary>
/// Servicio de autenticación con WSAA de ARCA
/// </summary>
public class ArcaAuthService : IArcaAuthService
{
    private readonly ILogger<ArcaAuthService> _logger;
    private readonly IStorageService _storageService;
    private readonly IMemoryCache _cache;
    private readonly ArcaSettings _settings;
    private readonly IHttpClientFactory _httpClientFactory;

    private const string CACHE_KEY_PREFIX = "arca_ticket_";

    public ArcaAuthService(
        ILogger<ArcaAuthService> logger,
        IStorageService storageService,
        IMemoryCache cache,
        IOptions<ArcaSettings> settings,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _storageService = storageService;
        _cache = cache;
        _settings = settings.Value;
        _httpClientFactory = httpClientFactory;
    }

    /// <summary>
    /// Obtiene un ticket de acceso para el servicio especificado
    /// </summary>
    public async Task<TicketAcceso> ObtenerTicketAsync(
        Guid tenantId,
        string servicio,
        CancellationToken ct = default)
    {
        var cacheKey = $"{CACHE_KEY_PREFIX}{tenantId}_{servicio}";

        // Intentar obtener del cache
        if (_cache.TryGetValue<TicketAcceso>(cacheKey, out var cachedTicket) && cachedTicket != null)
        {
            // Verificar que no esté por expirar (margen de 5 minutos)
            if (cachedTicket.Expiracion > DateTime.UtcNow.AddMinutes(5))
            {
                _logger.LogDebug("Usando ticket cacheado para tenant {TenantId}, servicio {Servicio}", 
                    tenantId, servicio);
                return cachedTicket;
            }
        }

        // Obtener nuevo ticket
        _logger.LogInformation("Solicitando nuevo ticket WSAA para tenant {TenantId}, servicio {Servicio}", 
            tenantId, servicio);

        var ticket = await SolicitarNuevoTicketAsync(tenantId, servicio, ct);

        // Cachear el ticket
        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(ticket.Expiracion.AddMinutes(-5));

        _cache.Set(cacheKey, ticket, cacheOptions);

        return ticket;
    }

    /// <summary>
    /// Invalida el ticket cacheado para un tenant y servicio
    /// </summary>
    public Task InvalidarTicketAsync(Guid tenantId, string servicio, CancellationToken ct = default)
    {
        var cacheKey = $"{CACHE_KEY_PREFIX}{tenantId}_{servicio}";
        _cache.Remove(cacheKey);
        
        _logger.LogInformation("Ticket invalidado para tenant {TenantId}, servicio {Servicio}", 
            tenantId, servicio);
        
        return Task.CompletedTask;
    }

    #region Métodos privados

    private async Task<TicketAcceso> SolicitarNuevoTicketAsync(
        Guid tenantId, 
        string servicio, 
        CancellationToken ct)
    {
        try
        {
            // Obtener certificado del tenant
            var certData = await _storageService.ObtenerCertificadoConPasswordAsync(tenantId, ct);

            if (certData == null)
            {
                throw new InvalidOperationException($"No se encontró certificado para tenant {tenantId}");
            }

            var certBytes = certData.Contenido;
            var certPassword = certData.Password;

            using var certificate = new X509Certificate2(certBytes, certPassword,
                X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable);

            // Generar TRA (Ticket de Requerimiento de Acceso)
            var tra = GenerarTRA(servicio);

            // Firmar TRA con el certificado
            var traFirmado = FirmarTRA(tra, certificate);

            // Enviar a WSAA
            var response = await EnviarLoginCmsAsync(traFirmado, ct);

            // Parsear respuesta
            var ticket = ParsearTicketAcceso(response, certificate);

            _logger.LogInformation(
                "Ticket WSAA obtenido exitosamente. Expira: {Expiracion}",
                ticket.Expiracion);

            return ticket;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error obteniendo ticket WSAA para tenant {TenantId}", tenantId);
            throw;
        }
    }

    /// <summary>
    /// Genera el XML del Ticket de Requerimiento de Acceso
    /// </summary>
    private string GenerarTRA(string servicio)
    {
        var uniqueId = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var generationTime = DateTime.UtcNow.AddMinutes(-10);
        var expirationTime = DateTime.UtcNow.AddMinutes(10);

        return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<loginTicketRequest version=""1.0"">
    <header>
        <uniqueId>{uniqueId}</uniqueId>
        <generationTime>{generationTime:yyyy-MM-ddTHH:mm:ss}</generationTime>
        <expirationTime>{expirationTime:yyyy-MM-ddTHH:mm:ss}</expirationTime>
    </header>
    <service>{servicio}</service>
</loginTicketRequest>";
    }

    /// <summary>
    /// Firma el TRA usando CMS (Cryptographic Message Syntax)
    /// </summary>
    private string FirmarTRA(string tra, X509Certificate2 certificate)
    {
        var traBytes = Encoding.UTF8.GetBytes(tra);

        // Crear el contenido CMS
        var contentInfo = new System.Security.Cryptography.Pkcs.ContentInfo(traBytes);
        var signedCms = new System.Security.Cryptography.Pkcs.SignedCms(contentInfo);

        // Crear el firmante
        var signer = new System.Security.Cryptography.Pkcs.CmsSigner(certificate)
        {
            IncludeOption = X509IncludeOption.EndCertOnly
        };

        // Firmar
        signedCms.ComputeSignature(signer);

        // Obtener el mensaje firmado en Base64
        return Convert.ToBase64String(signedCms.Encode());
    }

    /// <summary>
    /// Envía el TRA firmado al WSAA y obtiene la respuesta
    /// </summary>
    private async Task<string> EnviarLoginCmsAsync(string traFirmado, CancellationToken ct)
    {
        var soapEnvelope = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:wsaa=""http://wsaa.view.sua.dvadac.desein.afip.gov"">
    <soapenv:Header/>
    <soapenv:Body>
        <wsaa:loginCms>
            <wsaa:in0>{traFirmado}</wsaa:in0>
        </wsaa:loginCms>
    </soapenv:Body>
</soapenv:Envelope>";

        var content = new StringContent(soapEnvelope, Encoding.UTF8, "text/xml");
        content.Headers.Add("SOAPAction", "");

        var httpClient = _httpClientFactory.CreateClient("ARCA");
        var response = await httpClient.PostAsync(_settings.WsaaUrl, content, ct);
        var responseContent = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Error WSAA: {StatusCode} - {Response}", 
                response.StatusCode, responseContent);
            throw new InvalidOperationException($"Error en WSAA: {response.StatusCode}");
        }

        // Extraer el contenido de la respuesta SOAP
        var doc = new XmlDocument();
        doc.LoadXml(responseContent);

        var nsManager = new XmlNamespaceManager(doc.NameTable);
        nsManager.AddNamespace("soap", "http://schemas.xmlsoap.org/soap/envelope/");

        var returnNode = doc.SelectSingleNode("//loginCmsReturn", nsManager) 
            ?? doc.SelectSingleNode("//*[local-name()='loginCmsReturn']");

        if (returnNode == null)
        {
            // Buscar error
            var faultNode = doc.SelectSingleNode("//faultstring", nsManager)
                ?? doc.SelectSingleNode("//*[local-name()='faultstring']");
            
            if (faultNode != null)
            {
                throw new InvalidOperationException($"Error WSAA: {faultNode.InnerText}");
            }

            throw new InvalidOperationException("Respuesta WSAA inválida");
        }

        return returnNode.InnerText;
    }

    /// <summary>
    /// Parsea el Ticket de Acceso desde la respuesta del WSAA
    /// </summary>
    private TicketAcceso ParsearTicketAcceso(string taXml, X509Certificate2 certificate)
    {
        var doc = new XmlDocument();
        doc.LoadXml(taXml);

        var tokenNode = doc.SelectSingleNode("//token");
        var signNode = doc.SelectSingleNode("//sign");
        var expirationNode = doc.SelectSingleNode("//expirationTime");

        if (tokenNode == null || signNode == null)
        {
            throw new InvalidOperationException("Ticket de acceso inválido: faltan token o sign");
        }

        // Obtener CUIT del certificado
        var subject = certificate.Subject;
        var cuitMatch = System.Text.RegularExpressions.Regex.Match(subject, @"SERIALNUMBER=CUIT (\d+)");
        var cuit = cuitMatch.Success ? cuitMatch.Groups[1].Value : "";

        var expiracion = DateTime.UtcNow.AddHours(12); // Default 12 horas
        if (expirationNode != null && DateTime.TryParse(expirationNode.InnerText, out var parsedExp))
        {
            expiracion = parsedExp.ToUniversalTime();
        }

        return new TicketAcceso(
            Token: tokenNode.InnerText,
            Sign: signNode.InnerText,
            Cuit: cuit,
            Expiracion: expiracion
        );
    }

    #endregion
}
