// ============================================
// ARCHIVO: src/HolBill.Infrastructure/Services/Import/FileParserService.cs
// Servicio para parseo de archivos CSV/Excel para importación
// ============================================

using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using HolBill.Application.DTOs.Import;
using HolBill.Application.Interfaces.External;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;

namespace HolBill.Infrastructure.Services.Import;

/// <summary>
/// Servicio para parseo y generación de archivos CSV/Excel para importación de clientes y productos
/// </summary>
public class FileParserService : IFileParserService
{
    private readonly ILogger<FileParserService> _logger;

    public FileParserService(ILogger<FileParserService> logger)
    {
        _logger = logger;
        
        // Configurar EPPlus para uso no comercial (requerido desde v5+)
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    #region ParseClientesAsync

    /// <summary>
    /// Parsea un archivo CSV o Excel de clientes
    /// </summary>
    public async Task<List<ClienteImportRow>> ParseClientesAsync(
        Stream fileStream, 
        string fileName, 
        CancellationToken ct = default)
    {
        _logger.LogInformation("Parseando archivo de clientes: {FileName}", fileName);

        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        return extension switch
        {
            ".csv" => await ParseClientesCsvAsync(fileStream, ct),
            ".xlsx" or ".xls" => await ParseClientesExcelAsync(fileStream, ct),
            _ => throw new ArgumentException($"Formato de archivo no soportado: {extension}. Use CSV o Excel.")
        };
    }

    private async Task<List<ClienteImportRow>> ParseClientesCsvAsync(Stream fileStream, CancellationToken ct)
    {
        var rows = new List<ClienteImportRow>();
        
        using var reader = new StreamReader(fileStream);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            Delimiter = ",",
            MissingFieldFound = null,
            HeaderValidated = null,
            TrimOptions = TrimOptions.Trim
        });

        await csv.ReadAsync();
        csv.ReadHeader();

        var fila = 1; // Línea 1 es el header

        while (await csv.ReadAsync())
        {
            fila++;
            
            try
            {
                var row = new ClienteImportRow
                {
                    Fila = fila,
                    TipoDocumento = csv.GetField<string>("TipoDocumento")?.Trim() ?? string.Empty,
                    NumeroDocumento = csv.GetField<string>("NumeroDocumento")?.Trim() ?? string.Empty,
                    RazonSocial = csv.GetField<string>("RazonSocial")?.Trim() ?? string.Empty,
                    CondicionIva = csv.GetField<string>("CondicionIva")?.Trim() ?? string.Empty,
                    Email = csv.GetField<string>("Email")?.Trim(),
                    Telefono = csv.GetField<string>("Telefono")?.Trim(),
                    Domicilio = csv.GetField<string>("Domicilio")?.Trim()
                };

                rows.Add(row);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error parseando línea {Fila} del CSV de clientes", fila);
                
                rows.Add(new ClienteImportRow
                {
                    Fila = fila,
                    Estado = "ERROR",
                    Errores = new List<string> { $"Error parseando línea: {ex.Message}" }
                });
            }
        }

        _logger.LogInformation("CSV de clientes parseado: {Total} filas", rows.Count);
        return rows;
    }

    private async Task<List<ClienteImportRow>> ParseClientesExcelAsync(Stream fileStream, CancellationToken ct)
    {
        var rows = new List<ClienteImportRow>();

        using var package = new ExcelPackage(fileStream);
        var worksheet = package.Workbook.Worksheets[0]; // Primera hoja

        if (worksheet == null)
        {
            throw new InvalidOperationException("El archivo Excel no contiene hojas de trabajo");
        }

        var rowCount = worksheet.Dimension?.Rows ?? 0;
        
        if (rowCount < 2)
        {
            throw new InvalidOperationException("El archivo Excel debe contener al menos una fila de datos además del encabezado");
        }

        // Leer desde fila 2 (fila 1 es el header)
        for (int fila = 2; fila <= rowCount; fila++)
        {
            try
            {
                var row = new ClienteImportRow
                {
                    Fila = fila,
                    TipoDocumento = worksheet.Cells[fila, 1].Text.Trim(),
                    NumeroDocumento = worksheet.Cells[fila, 2].Text.Trim(),
                    RazonSocial = worksheet.Cells[fila, 3].Text.Trim(),
                    CondicionIva = worksheet.Cells[fila, 4].Text.Trim(),
                    Email = worksheet.Cells[fila, 5].Text.Trim(),
                    Telefono = worksheet.Cells[fila, 6].Text.Trim(),
                    Domicilio = worksheet.Cells[fila, 7].Text.Trim()
                };

                // Solo agregar si tiene al menos documento
                if (!string.IsNullOrWhiteSpace(row.NumeroDocumento))
                {
                    rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error parseando fila {Fila} del Excel de clientes", fila);
                
                rows.Add(new ClienteImportRow
                {
                    Fila = fila,
                    Estado = "ERROR",
                    Errores = new List<string> { $"Error parseando fila: {ex.Message}" }
                });
            }
        }

        _logger.LogInformation("Excel de clientes parseado: {Total} filas", rows.Count);
        return await Task.FromResult(rows);
    }

    #endregion

    #region ParseProductosAsync

    /// <summary>
    /// Parsea un archivo CSV o Excel de productos
    /// </summary>
    public async Task<List<ProductoImportRow>> ParseProductosAsync(
        Stream fileStream, 
        string fileName, 
        CancellationToken ct = default)
    {
        _logger.LogInformation("Parseando archivo de productos: {FileName}", fileName);

        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        return extension switch
        {
            ".csv" => await ParseProductosCsvAsync(fileStream, ct),
            ".xlsx" or ".xls" => await ParseProductosExcelAsync(fileStream, ct),
            _ => throw new ArgumentException($"Formato de archivo no soportado: {extension}. Use CSV o Excel.")
        };
    }

    private async Task<List<ProductoImportRow>> ParseProductosCsvAsync(Stream fileStream, CancellationToken ct)
    {
        var rows = new List<ProductoImportRow>();
        
        using var reader = new StreamReader(fileStream);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            Delimiter = ",",
            MissingFieldFound = null,
            HeaderValidated = null,
            TrimOptions = TrimOptions.Trim
        });

        await csv.ReadAsync();
        csv.ReadHeader();

        var fila = 1; // Línea 1 es el header

        while (await csv.ReadAsync())
        {
            fila++;
            
            try
            {
                var row = new ProductoImportRow
                {
                    Fila = fila,
                    Codigo = csv.GetField<string>("Codigo")?.Trim(),
                    Descripcion = csv.GetField<string>("Descripcion")?.Trim() ?? string.Empty,
                    Tipo = csv.GetField<string>("Tipo")?.Trim() ?? string.Empty,
                    PrecioUnitario = ParseNullableDecimal(csv.GetField<string>("PrecioUnitario")),
                    UnidadMedida = csv.GetField<string>("UnidadMedida")?.Trim() ?? string.Empty,
                    AlicuotaIva = ParseNullableDecimal(csv.GetField<string>("AlicuotaIva"))
                };

                rows.Add(row);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error parseando línea {Fila} del CSV de productos", fila);
                
                rows.Add(new ProductoImportRow
                {
                    Fila = fila,
                    Estado = "ERROR",
                    Errores = new List<string> { $"Error parseando línea: {ex.Message}" }
                });
            }
        }

        _logger.LogInformation("CSV de productos parseado: {Total} filas", rows.Count);
        return rows;
    }

    private async Task<List<ProductoImportRow>> ParseProductosExcelAsync(Stream fileStream, CancellationToken ct)
    {
        var rows = new List<ProductoImportRow>();

        using var package = new ExcelPackage(fileStream);
        var worksheet = package.Workbook.Worksheets[0]; // Primera hoja

        if (worksheet == null)
        {
            throw new InvalidOperationException("El archivo Excel no contiene hojas de trabajo");
        }

        var rowCount = worksheet.Dimension?.Rows ?? 0;
        
        if (rowCount < 2)
        {
            throw new InvalidOperationException("El archivo Excel debe contener al menos una fila de datos además del encabezado");
        }

        // Leer desde fila 2 (fila 1 es el header)
        for (int fila = 2; fila <= rowCount; fila++)
        {
            try
            {
                var row = new ProductoImportRow
                {
                    Fila = fila,
                    Codigo = worksheet.Cells[fila, 1].Text.Trim(),
                    Descripcion = worksheet.Cells[fila, 2].Text.Trim(),
                    Tipo = worksheet.Cells[fila, 3].Text.Trim(),
                    PrecioUnitario = ParseNullableDecimal(worksheet.Cells[fila, 4].Text),
                    UnidadMedida = worksheet.Cells[fila, 5].Text.Trim(),
                    AlicuotaIva = ParseNullableDecimal(worksheet.Cells[fila, 6].Text)
                };

                // Solo agregar si tiene al menos descripción
                if (!string.IsNullOrWhiteSpace(row.Descripcion))
                {
                    rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error parseando fila {Fila} del Excel de productos", fila);
                
                rows.Add(new ProductoImportRow
                {
                    Fila = fila,
                    Estado = "ERROR",
                    Errores = new List<string> { $"Error parseando fila: {ex.Message}" }
                });
            }
        }

        _logger.LogInformation("Excel de productos parseado: {Total} filas", rows.Count);
        return await Task.FromResult(rows);
    }

    #endregion

    #region GeneratePlantillaClientesAsync

    /// <summary>
    /// Genera una plantilla vacía para importación de clientes
    /// </summary>
    public async Task<byte[]> GeneratePlantillaClientesAsync(
        string formato, 
        CancellationToken ct = default)
    {
        _logger.LogInformation("Generando plantilla de clientes en formato: {Formato}", formato);

        return formato.ToLowerInvariant() switch
        {
            "csv" => await GeneratePlantillaClientesCsvAsync(ct),
            "xlsx" or "excel" => await GeneratePlantillaClientesExcelAsync(ct),
            _ => throw new ArgumentException($"Formato no soportado: {formato}. Use 'csv' o 'xlsx'.")
        };
    }

    private async Task<byte[]> GeneratePlantillaClientesCsvAsync(CancellationToken ct)
    {
        using var memoryStream = new MemoryStream();
        using var writer = new StreamWriter(memoryStream);
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        // Escribir header
        csv.WriteField("TipoDocumento");
        csv.WriteField("NumeroDocumento");
        csv.WriteField("RazonSocial");
        csv.WriteField("CondicionIva");
        csv.WriteField("Email");
        csv.WriteField("Telefono");
        csv.WriteField("Domicilio");
        await csv.NextRecordAsync();

        // Escribir fila de ejemplo
        csv.WriteField("CUIT");
        csv.WriteField("30123456789");
        csv.WriteField("Empresa Ejemplo SRL");
        csv.WriteField("Responsable Inscripto");
        csv.WriteField("ejemplo@empresa.com");
        csv.WriteField("+5491112345678");
        csv.WriteField("Av. Corrientes 1234, CABA");
        await csv.NextRecordAsync();

        await writer.FlushAsync();
        return memoryStream.ToArray();
    }

    private async Task<byte[]> GeneratePlantillaClientesExcelAsync(CancellationToken ct)
    {
        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("Clientes");

        // Headers
        worksheet.Cells[1, 1].Value = "TipoDocumento";
        worksheet.Cells[1, 2].Value = "NumeroDocumento";
        worksheet.Cells[1, 3].Value = "RazonSocial";
        worksheet.Cells[1, 4].Value = "CondicionIva";
        worksheet.Cells[1, 5].Value = "Email";
        worksheet.Cells[1, 6].Value = "Telefono";
        worksheet.Cells[1, 7].Value = "Domicilio";

        // Formatear headers
        using (var range = worksheet.Cells[1, 1, 1, 7])
        {
            range.Style.Font.Bold = true;
            range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
        }

        // Fila de ejemplo
        worksheet.Cells[2, 1].Value = "CUIT";
        worksheet.Cells[2, 2].Value = "30123456789";
        worksheet.Cells[2, 3].Value = "Empresa Ejemplo SRL";
        worksheet.Cells[2, 4].Value = "Responsable Inscripto";
        worksheet.Cells[2, 5].Value = "ejemplo@empresa.com";
        worksheet.Cells[2, 6].Value = "+5491112345678";
        worksheet.Cells[2, 7].Value = "Av. Corrientes 1234, CABA";

        // Ajustar ancho de columnas
        worksheet.Cells.AutoFitColumns();

        return await Task.FromResult(package.GetAsByteArray());
    }

    #endregion

    #region GeneratePlantillaProductosAsync

    /// <summary>
    /// Genera una plantilla vacía para importación de productos
    /// </summary>
    public async Task<byte[]> GeneratePlantillaProductosAsync(
        string formato, 
        CancellationToken ct = default)
    {
        _logger.LogInformation("Generando plantilla de productos en formato: {Formato}", formato);

        return formato.ToLowerInvariant() switch
        {
            "csv" => await GeneratePlantillaProductosCsvAsync(ct),
            "xlsx" or "excel" => await GeneratePlantillaProductosExcelAsync(ct),
            _ => throw new ArgumentException($"Formato no soportado: {formato}. Use 'csv' o 'xlsx'.")
        };
    }

    private async Task<byte[]> GeneratePlantillaProductosCsvAsync(CancellationToken ct)
    {
        using var memoryStream = new MemoryStream();
        using var writer = new StreamWriter(memoryStream);
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        // Escribir header
        csv.WriteField("Codigo");
        csv.WriteField("Descripcion");
        csv.WriteField("Tipo");
        csv.WriteField("PrecioUnitario");
        csv.WriteField("UnidadMedida");
        csv.WriteField("AlicuotaIva");
        await csv.NextRecordAsync();

        // Escribir fila de ejemplo
        csv.WriteField("PROD001");
        csv.WriteField("Producto de Ejemplo");
        csv.WriteField("Producto");
        csv.WriteField("1500.00");
        csv.WriteField("Unidad");
        csv.WriteField("21");
        await csv.NextRecordAsync();

        await writer.FlushAsync();
        return memoryStream.ToArray();
    }

    private async Task<byte[]> GeneratePlantillaProductosExcelAsync(CancellationToken ct)
    {
        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("Productos");

        // Headers
        worksheet.Cells[1, 1].Value = "Codigo";
        worksheet.Cells[1, 2].Value = "Descripcion";
        worksheet.Cells[1, 3].Value = "Tipo";
        worksheet.Cells[1, 4].Value = "PrecioUnitario";
        worksheet.Cells[1, 5].Value = "UnidadMedida";
        worksheet.Cells[1, 6].Value = "AlicuotaIva";

        // Formatear headers
        using (var range = worksheet.Cells[1, 1, 1, 6])
        {
            range.Style.Font.Bold = true;
            range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
        }

        // Fila de ejemplo
        worksheet.Cells[2, 1].Value = "PROD001";
        worksheet.Cells[2, 2].Value = "Producto de Ejemplo";
        worksheet.Cells[2, 3].Value = "Producto";
        worksheet.Cells[2, 4].Value = 1500.00m;
        worksheet.Cells[2, 5].Value = "Unidad";
        worksheet.Cells[2, 6].Value = 21m;

        // Ajustar ancho de columnas
        worksheet.Cells.AutoFitColumns();

        return await Task.FromResult(package.GetAsByteArray());
    }

    #endregion

    #region Helpers

    private static decimal? ParseNullableDecimal(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
            return result;

        return null;
    }

    #endregion
}
