// ============================================
// ARCHIVO: src/HolBill.Infrastructure/Services/Arca/ArcaService.cs
// Servicio principal de integración con ARCA (Wrapper)
// ============================================

using HolBill.Application.Interfaces.External;
using Microsoft.Extensions.Logging;

namespace HolBill.Infrastructure.Services.Arca;

/// <summary>
/// Servicio principal para integración con ARCA.
/// Actúa como facade sobre ArcaAuthService y ArcaFacturacionService.
/// </summary>
public class ArcaService : IArcaService
{
    private readonly IArcaFacturacionService _facturacion;
    private readonly ILogger<ArcaService> _logger;

    public ArcaService(
        IArcaFacturacionService facturacion,
        ILogger<ArcaService> logger)
    {
        _facturacion = facturacion;
        _logger = logger;
    }

    /// <summary>
    /// Emite un comprobante electrónico y obtiene el CAE
    /// </summary>
    public async Task<ResultadoEmisionArca> EmitirComprobanteAsync(
        Guid tenantId,
        ComprobanteParaEmitir comprobante,
        CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation(
                "Emitiendo comprobante ARCA - Tenant: {TenantId}, Tipo: {Tipo}, PV: {PuntoVenta}",
                tenantId, comprobante.Tipo, comprobante.PuntoVenta);

            var resultado = await _facturacion.EmitirComprobanteAsync(tenantId, comprobante, ct);

            // Mapear ResultadoEmision a ResultadoEmisionArca
            return new ResultadoEmisionArca(
                Exitoso: resultado.Exitoso,
                CAE: resultado.CAE,
                CAEVencimiento: resultado.CAEVencimiento,
                NumeroComprobante: resultado.NumeroComprobante,
                ErrorCodigo: resultado.ErrorCodigo,
                ErrorMensaje: resultado.ErrorMensaje,
                Observaciones: null // TODO: Mapear observaciones cuando estén implementadas en ArcaFacturacionService
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error emitiendo comprobante ARCA para tenant {TenantId}", tenantId);
            
            return new ResultadoEmisionArca(
                Exitoso: false,
                CAE: null,
                CAEVencimiento: null,
                NumeroComprobante: null,
                ErrorCodigo: "ARCA_ERROR",
                ErrorMensaje: ex.Message,
                Observaciones: null
            );
        }
    }

    /// <summary>
    /// Obtiene el último número de comprobante autorizado para un punto de venta y tipo
    /// </summary>
    public async Task<long> ObtenerUltimoNumeroAsync(
        Guid tenantId,
        int puntoVenta,
        string tipoComprobante,
        CancellationToken ct = default)
    {
        try
        {
            // Convertir string a int (código ARCA)
            if (!int.TryParse(tipoComprobante, out var tipoComprobanteInt))
            {
                throw new ArgumentException(
                    $"El tipo de comprobante '{tipoComprobante}' no es un código ARCA válido. " +
                    "Debe ser un número entero (ej: 1=Factura A, 6=Factura B, 11=Factura C).");
            }

            _logger.LogDebug(
                "Obteniendo último número - Tenant: {TenantId}, PV: {PuntoVenta}, Tipo: {Tipo}",
                tenantId, puntoVenta, tipoComprobanteInt);

            return await _facturacion.ObtenerUltimoNumeroAsync(
                tenantId, 
                puntoVenta, 
                tipoComprobanteInt, 
                ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, 
                "Error obteniendo último número - Tenant: {TenantId}, PV: {PuntoVenta}, Tipo: {Tipo}",
                tenantId, puntoVenta, tipoComprobante);
            throw;
        }
    }

    /// <summary>
    /// Consulta un comprobante emitido en ARCA
    /// </summary>
    public async Task<ComprobanteArcaInfo?> ConsultarComprobanteAsync(
        Guid tenantId,
        int puntoVenta,
        string tipoComprobante,
        long numero,
        CancellationToken ct = default)
    {
        try
        {
            // Convertir string a int (código ARCA)
            if (!int.TryParse(tipoComprobante, out var tipoComprobanteInt))
            {
                throw new ArgumentException(
                    $"El tipo de comprobante '{tipoComprobante}' no es un código ARCA válido.");
            }

            _logger.LogDebug(
                "Consultando comprobante - Tenant: {TenantId}, PV: {PuntoVenta}, Tipo: {Tipo}, Nro: {Numero}",
                tenantId, puntoVenta, tipoComprobanteInt, numero);

            var comprobante = await _facturacion.ConsultarComprobanteAsync(
                tenantId, 
                puntoVenta, 
                tipoComprobanteInt, 
                numero, 
                ct);

            if (comprobante == null)
            {
                return null;
            }

            // Mapear ComprobanteArca a ComprobanteArcaInfo
            return new ComprobanteArcaInfo(
                TipoComprobante: comprobante.TipoComprobante.ToString(),
                PuntoVenta: comprobante.PuntoVenta,
                Numero: comprobante.Numero,
                Fecha: comprobante.Fecha,
                CAE: comprobante.CAE,
                CAEVencimiento: comprobante.CAEVencimiento,
                ImporteTotal: comprobante.Total,
                DocTipoReceptor: "CUIT", // TODO: Obtener del comprobante cuando esté disponible
                DocNumeroReceptor: "", // TODO: Obtener del comprobante cuando esté disponible
                Estado: "AUTORIZADO" // TODO: Obtener estado real del comprobante
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, 
                "Error consultando comprobante - Tenant: {TenantId}, PV: {PuntoVenta}, Tipo: {Tipo}, Nro: {Numero}",
                tenantId, puntoVenta, tipoComprobante, numero);
            throw;
        }
    }

    /// <summary>
    /// Verifica el estado del servicio de ARCA
    /// </summary>
    public async Task<bool> VerificarEstadoServicioAsync(CancellationToken ct = default)
    {
        try
        {
            _logger.LogDebug("Verificando estado del servicio ARCA");
            
            var resultado = await _facturacion.VerificarEstadoServicioAsync(ct);
            
            _logger.LogInformation("Estado del servicio ARCA: {Estado}", resultado ? "ACTIVO" : "INACTIVO");
            
            return resultado;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verificando estado del servicio ARCA");
            return false;
        }
    }

    /// <summary>
    /// Obtiene los puntos de venta habilitados para el contribuyente
    /// </summary>
    public Task<List<PuntoVentaArca>> ObtenerPuntosVentaAsync(
        Guid tenantId,
        CancellationToken ct = default)
    {
        // TODO: Implementar cuando ARCA agregue el método FEParamPtosVenta o similar
        // Por ahora, lanzamos NotImplementedException
        _logger.LogWarning(
            "ObtenerPuntosVentaAsync no está implementado. " +
            "Se requiere implementar la consulta al web service de ARCA para obtener puntos de venta.");
        
        throw new NotImplementedException(
            "La consulta de puntos de venta desde ARCA aún no está implementada. " +
            "Los puntos de venta deben configurarse manualmente en la base de datos.");
    }
}
