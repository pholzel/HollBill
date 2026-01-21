namespace HolBill.Application.Interfaces.External;

/// <summary>
/// Servicio de integración con ARCA (ex AFIP) para facturación electrónica
/// </summary>
public interface IArcaService
{
    /// <summary>
    /// Emite un comprobante electrónico y obtiene el CAE
    /// </summary>
    Task<ResultadoEmisionArca> EmitirComprobanteAsync(
        Guid tenantId,
        ComprobanteParaEmitir comprobante,
        CancellationToken ct = default);

    /// <summary>
    /// Obtiene el último número de comprobante autorizado para un punto de venta y tipo
    /// </summary>
    Task<long> ObtenerUltimoNumeroAsync(
        Guid tenantId,
        int puntoVenta,
        string tipoComprobante,
        CancellationToken ct = default);

    /// <summary>
    /// Consulta un comprobante emitido en ARCA
    /// </summary>
    Task<ComprobanteArcaInfo?> ConsultarComprobanteAsync(
        Guid tenantId,
        int puntoVenta,
        string tipoComprobante,
        long numero,
        CancellationToken ct = default);

    /// <summary>
    /// Verifica el estado del servicio de ARCA
    /// </summary>
    Task<bool> VerificarEstadoServicioAsync(CancellationToken ct = default);

    /// <summary>
    /// Obtiene los puntos de venta habilitados para el contribuyente
    /// </summary>
    Task<List<PuntoVentaArca>> ObtenerPuntosVentaAsync(
        Guid tenantId,
        CancellationToken ct = default);
}

/// <summary>
/// Resultado de emisión de comprobante en ARCA
/// </summary>
public record ResultadoEmisionArca(
    bool Exitoso,
    string? CAE,
    DateTime? CAEVencimiento,
    long? NumeroComprobante,
    string? ErrorCodigo,
    string? ErrorMensaje,
    List<ObservacionArca>? Observaciones = null
);

/// <summary>
/// Observación retornada por ARCA
/// </summary>
public record ObservacionArca(
    string Codigo,
    string Mensaje
);

/// <summary>
/// Datos del comprobante para emitir en ARCA
/// </summary>
public record ComprobanteParaEmitir(
    int PuntoVenta,
    int Tipo,  // ← CAMBIAR de "string TipoComprobante" a "int Tipo" (código ARCA)
    DateTime Fecha,
    int DocTipoCliente,  // ← CAMBIAR de string a int (código ARCA)
    string DocNumeroCliente,
    int Concepto, // 1=Productos, 2=Servicios, 3=Ambos    
    decimal ImporteTotal,
    decimal ImporteNeto,
    decimal ImporteIva,
    decimal ImporteExento,
    decimal ImporteNoGravado,
    string MonedaCodigo,
    decimal TipoCambio,
    List<DetalleIvaArca> DetallesIva,
    ComprobanteAsociadoArca? ComprobanteAsociado = null,
    DateTime? FechaServicioDesde = null,
    DateTime? FechaServicioHasta = null,
    DateTime? FechaVencimientoPago = null
);

/// <summary>
/// Detalle de IVA para ARCA
/// </summary>
public record DetalleIvaArca(
    int IdAlicuota, // Código ARCA: 3=0%, 4=10.5%, 5=21%, 6=27%
    decimal BaseImponible,
    decimal Importe
);

/// <summary>
/// Comprobante asociado (para NC/ND)
/// </summary>
public record ComprobanteAsociadoArca(
    int Tipo,
    int PuntoVenta,
    long Numero,
    string Cuit,
    DateTime Fecha
);

/// <summary>
/// Información de comprobante consultado en ARCA
/// </summary>
public record ComprobanteArcaInfo(
    string TipoComprobante,
    int PuntoVenta,
    long Numero,
    DateTime Fecha,
    string CAE,
    DateTime CAEVencimiento,
    decimal ImporteTotal,
    string DocTipoReceptor,
    string DocNumeroReceptor,
    string Estado
);

/// <summary>
/// Punto de venta habilitado en ARCA
/// </summary>
public record PuntoVentaArca(
    int Numero,
    string EmisionTipo,
    bool Bloqueado,
    DateTime FechaAlta,
    DateTime? FechaBaja
);
