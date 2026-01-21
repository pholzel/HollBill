using HolBill.Application.DTOs.Import;

using HolBill.Application.Services.Import;
namespace HolBill.Application.Services.Import;

public interface IImportService
{
    Task<ImportPreviewResponse<ClienteImportRow>> PreviewClientesAsync(Stream fileStream, string fileName, CancellationToken ct = default);
    Task<ImportConfirmResponse> ConfirmClientesAsync(ConfirmImportRequest request, CancellationToken ct = default);
    Task<ImportPreviewResponse<ProductoImportRow>> PreviewProductosAsync(Stream fileStream, string fileName, CancellationToken ct = default);
    Task<ImportConfirmResponse> ConfirmProductosAsync(ConfirmImportRequest request, CancellationToken ct = default);
    Task<byte[]> GetPlantillaClientesAsync(string formato, CancellationToken ct = default);
    Task<byte[]> GetPlantillaProductosAsync(string formato, CancellationToken ct = default);
}
