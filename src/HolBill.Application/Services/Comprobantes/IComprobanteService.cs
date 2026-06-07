using HolBill.Application.DTOs.Common;
using HolBill.Application.DTOs.Comprobantes;

using HolBill.Application.Services.Comprobantes;
namespace HolBill.Application.Services.Comprobantes;

public interface IComprobanteService
{
    Task<PaginatedResponse<ComprobanteListDto>> GetAllAsync(ComprobanteFilterRequest request, CancellationToken ct = default);
    Task<ComprobanteDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ComprobanteEmitidoResponse> EmitirAsync(EmitirComprobanteRequest request, CancellationToken ct = default);
    Task<byte[]> GetPdfAsync(Guid id, CancellationToken ct = default);
    Task<EnviarEmailResponse> EnviarEmailAsync(Guid id, EnviarEmailRequest? request = null, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Reintenta la emisión de un comprobante en estado ERROR
    /// </summary>
    Task<ComprobanteEmitidoResponse> ReintentarEmisionAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Archiva un comprobante en estado ERROR (lo oculta de la lista principal)
    /// </summary>
    Task ArchivarErrorAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Desarchiva un comprobante en estado ERROR
    /// </summary>
    Task DesarchivarErrorAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Obtiene la situación fiscal de un comprobante (NC/ND aplicadas)
    /// </summary>
    Task<SituacionFiscalDto?> GetSituacionFiscalAsync(Guid comprobanteId, CancellationToken ct = default);

    // ============================================
    // Métodos para Remitos
    // ============================================

    /// <summary>
    /// Obtiene los remitos pendientes de facturar para un cliente
    /// </summary>
    Task<IEnumerable<RemitoPendienteDto>> GetRemitosPendientesAsync(Guid clienteId, CancellationToken ct = default);

    /// <summary>
    /// Genera una factura a partir de los remitos seleccionados
    /// </summary>
    Task<ComprobanteEmitidoResponse> FacturarRemitosAsync(FacturarRemitosRequest request, CancellationToken ct = default);
}

