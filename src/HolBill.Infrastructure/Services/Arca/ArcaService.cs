using HolBill.Application.Interfaces.External;
using Microsoft.Extensions.Logging;

namespace HolBill.Infrastructure.Services.Arca;

/// <summary>
/// Fachada sobre IArcaFacturacionService que adapta IArcaService (usado por ComprobanteService).
/// </summary>
public class ArcaService : IArcaService
{
    private readonly IArcaFacturacionService _facturacion;
    private readonly ILogger<ArcaService> _logger;

    public ArcaService(IArcaFacturacionService facturacion, ILogger<ArcaService> logger)
    {
        _facturacion = facturacion;
        _logger = logger;
    }

    public async Task<ResultadoEmisionArca> EmitirComprobanteAsync(
        Guid tenantId,
        ComprobanteParaEmitir comprobante,
        CancellationToken ct = default)
    {
        var r = await _facturacion.EmitirComprobanteAsync(tenantId, comprobante, ct);
        return new ResultadoEmisionArca(
            Exitoso: r.Exitoso,
            CAE: r.CAE,
            CAEVencimiento: r.CAEVencimiento,
            NumeroComprobante: r.NumeroComprobante,
            ErrorCodigo: r.ErrorCodigo,
            ErrorMensaje: r.ErrorMensaje,
            Observaciones: null
        );
    }

    public Task<long> ObtenerUltimoNumeroAsync(
        Guid tenantId,
        int puntoVenta,
        int tipoComprobante,
        CancellationToken ct = default)
        => _facturacion.ObtenerUltimoNumeroAsync(tenantId, puntoVenta, tipoComprobante, ct);

    public async Task<ComprobanteArcaInfo?> ConsultarComprobanteAsync(
        Guid tenantId,
        int puntoVenta,
        string tipoComprobante,
        long numero,
        CancellationToken ct = default)
    {
        if (!int.TryParse(tipoComprobante, out var tipoInt)) return null;

        var r = await _facturacion.ConsultarComprobanteAsync(tenantId, puntoVenta, tipoInt, numero, ct);
        if (r == null) return null;

        return new ComprobanteArcaInfo(
            TipoComprobante: r.TipoComprobante.ToString(),
            PuntoVenta: r.PuntoVenta,
            Numero: r.Numero,
            Fecha: r.Fecha,
            CAE: r.CAE,
            CAEVencimiento: r.CAEVencimiento,
            ImporteTotal: r.Total,
            DocTipoReceptor: "",
            DocNumeroReceptor: "",
            Estado: "A"
        );
    }

    public Task<bool> VerificarEstadoServicioAsync(CancellationToken ct = default)
        => _facturacion.VerificarEstadoServicioAsync(ct);

    public Task<List<PuntoVentaArca>> ObtenerPuntosVentaAsync(
        Guid tenantId,
        CancellationToken ct = default)
    {
        _logger.LogWarning("ObtenerPuntosVentaAsync: no implementado en WSFEv1");
        return Task.FromResult(new List<PuntoVentaArca>());
    }
}
