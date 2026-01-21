using HolBill.Application.DTOs.Common;
using HolBill.Application.DTOs.Productos;

using HolBill.Application.Services.Productos;
namespace HolBill.Application.Services.Productos;

public interface IProductoService
{
    Task<PaginatedResponse<ProductoListDto>> GetAllAsync(ProductoFilterRequest request, CancellationToken ct = default);
    Task<ProductoDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ProductoDto> CreateAsync(CreateProductoRequest request, CancellationToken ct = default);
    Task<ProductoDto> UpdateAsync(Guid id, UpdateProductoRequest request, CancellationToken ct = default);
    Task<ToggleActiveResponse> ToggleActiveAsync(Guid id, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<ProductoListDto>> SearchAsync(string term, CancellationToken ct = default);

    // Descuentos por cantidad
    Task<IEnumerable<DescuentoCantidadDto>> GetDescuentosAsync(Guid productoId, CancellationToken ct = default);
    Task<DescuentoCantidadDto> CreateDescuentoAsync(Guid productoId, CreateDescuentoCantidadRequest request, CancellationToken ct = default);
    Task DeleteDescuentoAsync(Guid productoId, Guid descuentoId, CancellationToken ct = default);
}
