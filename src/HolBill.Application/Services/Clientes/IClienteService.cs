using HolBill.Application.DTOs.Clientes;
using HolBill.Application.DTOs.Common;

using HolBill.Application.Services.Clientes;
namespace HolBill.Application.Services.Clientes;

public interface IClienteService
{
    Task<PaginatedResponse<ClienteListDto>> GetAllAsync(ClienteFilterRequest request, CancellationToken ct = default);
    Task<ClienteDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ClienteDto> CreateAsync(CreateClienteRequest request, CancellationToken ct = default);
    Task<ClienteDto> UpdateAsync(Guid id, UpdateClienteRequest request, CancellationToken ct = default);
    Task<ToggleActiveResponse> ToggleActiveAsync(Guid id, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<ClienteListDto>> SearchAsync(string term, CancellationToken ct = default);
}

