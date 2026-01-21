using System.Text;
using System.Text.Json;
using HolBill.Application.Interfaces.External;
using Microsoft.Extensions.Logging;
using QRCoder;

namespace HolBill.Infrastructure.Services.QrCode;

/// <summary>
/// Servicio de generación de códigos QR según especificación ARCA
/// </summary>
public class QrCodeService : IQrCodeService
{
    private readonly ILogger<QrCodeService> _logger;
    private const string ARCA_QR_BASE_URL = "https://www.afip.gob.ar/fe/qr/?p=";

    public QrCodeService(ILogger<QrCodeService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Genera la URL del código QR para un comprobante según especificación ARCA
    /// El formato es: https://www.afip.gob.ar/fe/qr/?p={datos_base64}
    /// </summary>
    public string GenerarUrlQr(QrComprobanteData datos)
    {
        try
        {
            // Construir objeto JSON según especificación ARCA
            var qrData = new
            {
                ver = 1,
                fecha = datos.Fecha.ToString("yyyy-MM-dd"),
                cuit = datos.Cuit,
                ptoVta = datos.PuntoVenta,
                tipoCmp = datos.TipoComprobante,
                nroCmp = datos.NumeroComprobante,
                importe = datos.Importe,
                moneda = ConvertirCodigoMoneda(datos.Moneda),
                ctz = datos.Cotizacion,
                tipoDocRec = datos.TipoDocReceptor,
                nroDocRec = datos.NumeroDocReceptor,
                tipoCodAut = "E", // E = CAE
                codAut = long.Parse(datos.CodigoAutorizacion)
            };

            // Serializar a JSON
            var json = JsonSerializer.Serialize(qrData, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null, // Mantener nombres como están
                WriteIndented = false
            });

            // Codificar en Base64
            var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));

            var url = $"{ARCA_QR_BASE_URL}{base64}";
            
            _logger.LogDebug("QR URL generada para comprobante {Tipo}-{PV}-{Numero}", 
                datos.TipoComprobante, datos.PuntoVenta, datos.NumeroComprobante);

            return url;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generando URL QR para comprobante");
            throw;
        }
    }

    /// <summary>
    /// Genera la imagen del código QR como bytes PNG
    /// </summary>
    public byte[] GenerarImagenQr(string contenido, int tamanio = 200)
    {
        try
        {
            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(contenido, QRCodeGenerator.ECCLevel.M);
            using var qrCode = new PngByteQRCode(qrCodeData);
            
            // El tamaño se define por píxeles por módulo
            // Para obtener aproximadamente el tamaño deseado, calculamos los píxeles por módulo
            int moduleCount = qrCodeData.ModuleMatrix.Count;
            int pixelsPerModule = Math.Max(1, tamanio / moduleCount);
            
            return qrCode.GetGraphic(pixelsPerModule);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generando imagen QR");
            throw;
        }
    }

    /// <summary>
    /// Convierte código de moneda interno a código ARCA
    /// </summary>
    private static string ConvertirCodigoMoneda(string codigo)
    {
        return codigo.ToUpperInvariant() switch
        {
            "ARS" => "PES",
            "USD" => "DOL",
            "EUR" => "EUR",
            _ => codigo
        };
    }
}
