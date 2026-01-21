using HolBill.Application.DTOs.Import;

namespace HolBill.Application.Interfaces.External;

/// <summary>
/// Servicio para parseo de archivos CSV/Excel para importación.
/// </summary>
public interface IFileParserService
{
    Task<List<ClienteImportRow>> ParseClientesAsync(Stream fileStream, string fileName, CancellationToken ct = default);
    Task<List<ProductoImportRow>> ParseProductosAsync(Stream fileStream, string fileName, CancellationToken ct = default);
    Task<byte[]> GeneratePlantillaClientesAsync(string formato, CancellationToken ct = default);
    Task<byte[]> GeneratePlantillaProductosAsync(string formato, CancellationToken ct = default);
}