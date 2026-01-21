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
}

