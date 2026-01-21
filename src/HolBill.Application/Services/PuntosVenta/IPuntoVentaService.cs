using HolBill.Application.DTOs.Configuracion;

namespace HolBill.Application.Services.PuntosVenta;

public interface IPuntoVentaService
{
    Task<IEnumerable<PuntoVentaDto>> GetAllAsync(CancellationToken ct = default);
    Task<PuntoVentaDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<PuntoVentaDto> CreateAsync(CreatePuntoVentaRequest request, CancellationToken ct = default);
    Task<PuntoVentaDto> UpdateAsync(Guid id, UpdatePuntoVentaRequest request, CancellationToken ct = default);
    Task<PuntoVentaToggleResponse> ToggleActiveAsync(Guid id, CancellationToken ct = default);
    Task<PuntoVentaDto> SetDefaultAsync(Guid id, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
