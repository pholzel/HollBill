namespace HolBill.Application.Interfaces.External;

/// <summary>
/// Servicio de envío de emails
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Envía un email con adjuntos opcionales
    /// </summary>
    Task<bool> EnviarEmailAsync(EmailMessage mensaje, CancellationToken ct = default);
    
    /// <summary>
    /// Envía email de verificación de cuenta
    /// </summary>
    Task<bool> EnviarVerificacionEmailAsync(string email, string nombre, string token, CancellationToken ct = default);
    
    /// <summary>
    /// Envía email de recuperación de contraseña
    /// </summary>
    Task<bool> EnviarRecuperacionPasswordAsync(string email, string nombre, string token, CancellationToken ct = default);
    
    /// <summary>
    /// Envía comprobante por email
    /// </summary>
    Task<bool> EnviarComprobanteAsync(string email, string nombreCliente, string tipoComprobante, string numero, byte[] pdfBytes, string? mensajeAdicional = null, CancellationToken ct = default);
}

/// <summary>
/// Mensaje de email
/// </summary>
public record EmailMessage(
    string Para,
    string Asunto,
    string CuerpoHtml,
    string? CuerpoTexto = null,
    List<EmailAdjunto>? Adjuntos = null,
    string? ParaNombre = null,
    string? ResponderA = null
);

/// <summary>
/// Adjunto de email
/// </summary>
public record EmailAdjunto(
    string NombreArchivo,
    byte[] Contenido,
    string ContentType
);

/// <summary>
/// Servicio de generación de PDFs
/// </summary>
public interface IPdfService
{
    /// <summary>
    /// Genera el PDF de un comprobante
    /// </summary>
    Task<byte[]> GenerarComprobantePdfAsync(ComprobantePdfData datos, CancellationToken ct = default);
}

/// <summary>
/// Datos para generar PDF de comprobante
/// </summary>
public record ComprobantePdfData(
    // Datos del emisor
    string EmisorCuit,
    string EmisorRazonSocial,
    string? EmisorNombreFantasia,
    string EmisorCondicionIva,
    string EmisorDomicilio,
    DateTime EmisorInicioActividades,
    string? EmisorLogo,
    
    // Datos del comprobante
    string TipoComprobante,
    string TipoComprobanteDescripcion,
    int PuntoVenta,
    long Numero,
    DateTime Fecha,
    
    // Datos del cliente
    string ClienteTipoDoc,
    string ClienteNumeroDoc,
    string ClienteRazonSocial,
    string ClienteCondicionIva,
    string? ClienteDomicilio,
    
    // Detalles
    List<DetallePdfData> Detalles,
    
    // Totales
    decimal Subtotal,
    decimal TotalIva,
    decimal Total,
    string MonedaSimbolo,
    string MonedaCodigo,
    decimal TipoCambio,
    
    // CAE
    string CAE,
    DateTime CAEVencimiento,
    string QrUrl,
    
    // Otros
    string? Observaciones,
    ComprobanteRelacionadoPdfData? ComprobanteRelacionado
);

/// <summary>
/// Detalle para PDF
/// </summary>
public record DetallePdfData(
    string? Codigo,
    string Descripcion,
    decimal Cantidad,
    string UnidadMedida,
    decimal PrecioUnitario,
    decimal DescuentoPct,
    decimal Subtotal,
    decimal AlicuotaIva,
    decimal MontoIva,
    decimal Total
);

/// <summary>
/// Comprobante relacionado para PDF
/// </summary>
public record ComprobanteRelacionadoPdfData(
    string Tipo,
    int PuntoVenta,
    long Numero,
    DateTime Fecha
);

/// <summary>
/// Servicio de almacenamiento de archivos
/// </summary>
public interface IStorageService
{
    /// <summary>
    /// Guarda un archivo y retorna la URL
    /// </summary>
    Task<string> GuardarArchivoAsync(string carpeta, string nombreArchivo, byte[] contenido, string contentType, CancellationToken ct = default);
    
    /// <summary>
    /// Obtiene un archivo por su URL
    /// </summary>
    Task<byte[]?> ObtenerArchivoAsync(string url, CancellationToken ct = default);
    
    /// <summary>
    /// Elimina un archivo
    /// </summary>
    Task<bool> EliminarArchivoAsync(string url, CancellationToken ct = default);
    
    /// <summary>
    /// Guarda el logo de un tenant
    /// </summary>
    Task<string> GuardarLogoAsync(Guid tenantId, byte[] contenido, string extension, CancellationToken ct = default);
    
    /// <summary>
    /// Guarda el certificado de un tenant (cifrado)
    /// </summary>
    Task<string> GuardarCertificadoAsync(Guid tenantId, byte[] contenido, CancellationToken ct = default);
    
    /// <summary>
    /// Obtiene el certificado de un tenant (descifrado)
    /// </summary>
    Task<byte[]?> ObtenerCertificadoAsync(Guid tenantId, CancellationToken ct = default);
    
    /// <summary>
    /// Obtiene el certificado y password de un tenant para autenticación ARCA
    /// </summary>
    Task<CertificadoTenant?> ObtenerCertificadoConPasswordAsync(Guid tenantId, CancellationToken ct = default);

    /// <summary>
    /// Guarda el password del certificado de un tenant (cifrado)
    /// </summary>
    Task GuardarPasswordCertificadoAsync(Guid tenantId, string password, CancellationToken ct = default);
}

/// <summary>
/// Certificado de tenant con su password
/// </summary>
public record CertificadoTenant(
    byte[] Contenido,
    string Password
);

/// <summary>
/// Servicio de generación de códigos QR
/// </summary>
public interface IQrCodeService
{
    /// <summary>
    /// Genera la URL del código QR para un comprobante según especificación ARCA
    /// </summary>
    string GenerarUrlQr(QrComprobanteData datos);
    
    /// <summary>
    /// Genera la imagen del código QR como bytes PNG
    /// </summary>
    byte[] GenerarImagenQr(string contenido, int tamanio = 200);
}

/// <summary>
/// Datos para generar QR de comprobante
/// </summary>
public record QrComprobanteData(
    DateTime Fecha,
    long Cuit,
    int PuntoVenta,
    int TipoComprobante,
    long NumeroComprobante,
    decimal Importe,
    string Moneda,
    decimal Cotizacion,
    int TipoDocReceptor,
    long NumeroDocReceptor,
    string CodigoAutorizacion
);

/// <summary>
/// Servicio de autenticaci�n con WSAA de ARCA
/// </summary>
public interface IArcaAuthService
{
    /// <summary>
    /// Obtiene un ticket de acceso para el servicio especificado
    /// </summary>
    Task<TicketAcceso> ObtenerTicketAsync(Guid tenantId, string servicio, CancellationToken ct = default);
    
    /// <summary>
    /// Invalida el ticket cacheado para un tenant y servicio
    /// </summary>
    Task InvalidarTicketAsync(Guid tenantId, string servicio, CancellationToken ct = default);
}

/// <summary>
/// Ticket de acceso obtenido del WSAA de ARCA
/// </summary>
public record TicketAcceso(
    string Token,
    string Sign,
    string Cuit,
    DateTime Expiracion
);

/// <summary>
/// Servicio de facturaci�n electr�nica con WSFEv1 de ARCA
/// </summary>
public interface IArcaFacturacionService
{
    /// <summary>
    /// Emite un comprobante a trav�s de ARCA y obtiene el CAE
    /// </summary>
    Task<ResultadoEmision> EmitirComprobanteAsync(Guid tenantId, ComprobanteParaEmitir comprobante, CancellationToken ct = default);
    
    /// <summary>
    /// Obtiene el �ltimo n�mero de comprobante autorizado
    /// </summary>
    Task<long> ObtenerUltimoNumeroAsync(Guid tenantId, int puntoVenta, int tipoComprobante, CancellationToken ct = default);
    
    /// <summary>
    /// Consulta un comprobante emitido
    /// </summary>
    Task<ComprobanteArca?> ConsultarComprobanteAsync(Guid tenantId, int puntoVenta, int tipoComprobante, long numero, CancellationToken ct = default);
    
    /// <summary>
    /// Verifica el estado del servicio ARCA (FEDummy)
    /// </summary>
    Task<bool> VerificarEstadoServicioAsync(CancellationToken ct = default);
}

/// <summary>
/// Resultado de emisi�n de comprobante en ARCA
/// </summary>
public record ResultadoEmision(
    bool Exitoso,
    string? CAE,
    DateTime? CAEVencimiento,
    long? NumeroComprobante,
    string? ErrorCodigo,
    string? ErrorMensaje
);

/// <summary>
/// Comprobante consultado de ARCA
/// </summary>
public record ComprobanteArca(
    int TipoComprobante,
    int PuntoVenta,
    long Numero,
    DateTime Fecha,
    decimal Total,
    string CAE,
    DateTime CAEVencimiento
);