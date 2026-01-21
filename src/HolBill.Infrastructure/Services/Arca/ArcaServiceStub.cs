using HolBill.Application.Interfaces.External;

namespace HolBill.Infrastructure.Services.Arca;

public sealed class ArcaServiceStub : IArcaService
{
    public Task<ResultadoEmisionArca> EmitirComprobanteAsync(
        Guid tenantId,
        ComprobanteParaEmitir comprobante,
        CancellationToken ct = default)
    {
        throw new NotImplementedException(
            "ARCA no implementado. EmitirComprobanteAsync");
    }

    public Task<long> ObtenerUltimoNumeroAsync(
        Guid tenantId,
        int puntoVenta,
        string tipoComprobante,
        CancellationToken ct = default)
    {
        throw new NotImplementedException(
            "ARCA no implementado. ObtenerUltimoNumeroAsync");
    }

    public Task<ComprobanteArcaInfo?> ConsultarComprobanteAsync(
        Guid tenantId,
        int puntoVenta,
        string tipoComprobante,
        long numero,
        CancellationToken ct = default)
    {
        throw new NotImplementedException(
            "ARCA no implementado. ConsultarComprobanteAsync");
    }

    public Task<bool> VerificarEstadoServicioAsync(
        CancellationToken ct = default)
    {
        return Task.FromResult(false);
    }

    public Task<List<PuntoVentaArca>> ObtenerPuntosVentaAsync(
        Guid tenantId,
        CancellationToken ct = default)
    {
        throw new NotImplementedException(
            "ARCA no implementado. ObtenerPuntosVentaAsync");
    }
}
