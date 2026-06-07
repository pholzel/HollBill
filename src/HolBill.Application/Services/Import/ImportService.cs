using HolBill.Application.DTOs.Import;
using HolBill.Application.Interfaces;
using HolBill.Application.Interfaces.External;
using HolBill.Application.Services.Configuracion;
using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using HolBill.Domain.Exceptions;
using HolBill.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace HolBill.Application.Services.Import;

/// <summary>
/// Servicio para importación de datos desde archivos CSV/Excel.
/// </summary>
public class ImportService : IImportService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly ITenantService _tenantService;
    private readonly IFileParserService _fileParser;
    private readonly ILogger<ImportService> _logger;

    // Cache temporal para importaciones en preview
    private static readonly Dictionary<string, ImportPreviewData> _previewCache = new();

    public ImportService(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        ITenantService tenantService,
        IFileParserService fileParser,
        ILogger<ImportService> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _tenantService = tenantService;
        _fileParser = fileParser;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<ImportPreviewResponse<ClienteImportRow>> PreviewClientesAsync(
        Stream fileStream,
        string fileName,
        CancellationToken ct = default)
    {
        // Verificar si el plan permite importación
        if (!await _tenantService.PermiteImportacionAsync(_currentUser.TenantId, ct))
        {
            throw new PlanLimitException("El plan actual no permite importación de datos");
        }

        var rows = await _fileParser.ParseClientesAsync(fileStream, fileName, ct);
        var validatedRows = await ValidateClienteRowsAsync(rows, ct);

        var importToken = Guid.NewGuid().ToString();
        _previewCache[importToken] = new ImportPreviewData
        {
            TenantId = _currentUser.TenantId,
            Type = "clientes",
            Rows = validatedRows.Cast<object>().ToList(),
            CreatedAt = DateTime.UtcNow
        };

        // Limpiar cache antiguo (más de 1 hora)
        CleanOldCache();

        return new ImportPreviewResponse<ClienteImportRow>
        (
            validatedRows.Count,
            validatedRows.Count(r => r.Estado == "VALIDO"),
            validatedRows.Count(r => r.Estado == "ERROR"),
            validatedRows.Take(50).ToList(), // Máximo 50 en preview
            importToken
        );
    }

    /// <inheritdoc />
    public async Task<ImportConfirmResponse> ConfirmClientesAsync(
        ConfirmImportRequest request,
        CancellationToken ct = default)
    {
        if (!_previewCache.TryGetValue(request.ImportToken, out var previewData))
        {
            throw new ValidationException("INVALID_TOKEN", "Token de importación inválido o expirado");
        }

        if (previewData.TenantId != _currentUser.TenantId || previewData.Type != "clientes")
        {
            throw new ValidationException("INVALID_TOKEN", "Token de importación inválido");
        }

        var rows = previewData.Rows.Cast<ClienteImportRow>().ToList();
        var validRows = rows.Where(r => r.Estado == "VALIDO").ToList();

        // Verificar límite del plan
        var currentCount = await _unitOfWork.Clientes.CountByTenantAsync(_currentUser.TenantId, ct);
        var limits = await _tenantService.GetLimitesAsync(_currentUser.TenantId, ct);

        if (currentCount + validRows.Count > limits.ClientesMax)
        {
            var disponibles = limits.ClientesMax - currentCount;
            throw new PlanLimitException($"Solo puede importar {disponibles} clientes más según su plan");
        }

        var importados = 0;
        var omitidos = rows.Count - validRows.Count;

        await _unitOfWork.BeginTransactionAsync(ct);

        try
        {
            foreach (var row in validRows)
            {
                // Validar enums
                TipoDocumento tipoDocumento;
                try
                {
                    tipoDocumento = row.TipoDocumento!.FromDescription<TipoDocumento>();
                }
                catch (ArgumentException ex)
                {
                    throw new ValidationException("TIPO_DOCUMENTO_INVALIDO", $"Error en fila {row.NumeroDocumento}: {ex.Message}");
                }

                CondicionIva condicionIva;
                try
                {
                    condicionIva = Enum.Parse<CondicionIva>(row.CondicionIva!);
                }
                catch (ArgumentException ex)
                {
                    throw new ValidationException("CONDICION_IVA_INVALIDA", $"Error en fila {row.NumeroDocumento}: {ex.Message}");
                }

                // Verificar duplicado nuevamente
                if (await _unitOfWork.Clientes.ExisteDocumentoAsync(
                    _currentUser.TenantId, tipoDocumento, row.NumeroDocumento!, null, ct))
                {
                    omitidos++;
                    continue;
                }

                var cliente = new Cliente
                {
                    Id = Guid.NewGuid(),
                    TenantId = _currentUser.TenantId,
                    TipoDocumento = tipoDocumento,
                    NumeroDocumento = row.NumeroDocumento!,
                    RazonSocial = row.RazonSocial!,
                    CondicionIva = condicionIva,
                    Email = row.Email,
                    Telefono = row.Telefono,
                    Domicilio = row.Domicilio,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = _currentUser.UserId
                };

                await _unitOfWork.Clientes.AddAsync(cliente, ct);
                importados++;
            }

            await _unitOfWork.SaveChangesAsync(ct);
            await _unitOfWork.CommitTransactionAsync(ct);

            _logger.LogInformation("Importación de clientes completada: {Importados} importados, {Omitidos} omitidos",
                importados, omitidos);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(ct);
            throw;
        }
        finally
        {
            _previewCache.Remove(request.ImportToken);
        }

        return new ImportConfirmResponse
        (
            importados,
            omitidos,
            $"Se importaron {importados} clientes correctamente"
        );
    }

    /// <inheritdoc />
    public async Task<ImportPreviewResponse<ProductoImportRow>> PreviewProductosAsync(
        Stream fileStream,
        string fileName,
        CancellationToken ct = default)
    {
        // Verificar si el plan permite importación
        if (!await _tenantService.PermiteImportacionAsync(_currentUser.TenantId, ct))
        {
            throw new PlanLimitException("El plan actual no permite importación de datos");
        }

        var rows = await _fileParser.ParseProductosAsync(fileStream, fileName, ct);
        var validatedRows = await ValidateProductoRowsAsync(rows, ct);

        var importToken = Guid.NewGuid().ToString();
        _previewCache[importToken] = new ImportPreviewData
        {
            TenantId = _currentUser.TenantId,
            Type = "productos",
            Rows = validatedRows.Cast<object>().ToList(),
            CreatedAt = DateTime.UtcNow
        };

        CleanOldCache();

        return new ImportPreviewResponse<ProductoImportRow>
        (
            validatedRows.Count,
            validatedRows.Count(r => r.Estado == "VALIDO"),
            validatedRows.Count(r => r.Estado == "ERROR"),
            validatedRows.Take(50).ToList(),
            importToken
        );
    }

    /// <inheritdoc />
    public async Task<ImportConfirmResponse> ConfirmProductosAsync(
    ConfirmImportRequest request,
    CancellationToken ct = default)
    {
        if (!_previewCache.TryGetValue(request.ImportToken, out var previewData))    
        {
            throw new ValidationException("INVALID_TOKEN", "Token de importación inválido o expirado");
        }

        if (previewData.TenantId != _currentUser.TenantId || previewData.Type != "productos")
        {
            throw new ValidationException("INVALID_TOKEN", "Token de importación inválido");
        }

        var rows = previewData.Rows.Cast<ProductoImportRow>().ToList();
        var validRows = rows.Where(r => r.Estado == "VALIDO").ToList();

        // Verificar límite del plan
        var currentCount = await _unitOfWork.Productos.CountByTenantAsync(_currentUser.TenantId, ct);
        var limits = await _tenantService.GetLimitesAsync(_currentUser.TenantId, ct);

        if (currentCount + validRows.Count > limits.ProductosMax)
        {
            var disponibles = limits.ProductosMax - currentCount;
            throw new PlanLimitException($"Solo puede importar {disponibles} productos más según su plan");
        }

        // Obtener moneda por defecto
        var monedaDefault = await _unitOfWork.Monedas.GetDefaultAsync(ct);
        if (monedaDefault == null)
        {
            throw new ValidationException("NO_DEFAULT_CURRENCY", "No hay moneda por defecto configurada");
        }

        var importados = 0;
        var omitidos = rows.Count - validRows.Count;

        await _unitOfWork.BeginTransactionAsync(ct);

        try
        {
            foreach (var row in validRows)
            {
                // Verificar código duplicado si tiene código
                if (!string.IsNullOrEmpty(row.Codigo))
                {
                    if (await _unitOfWork.Productos.ExisteCodigoAsync(
                        _currentUser.TenantId, row.Codigo, null, ct))
                    {
                        omitidos++;
                        continue;
                    }
                }

                // Validar enums
                TipoProducto tipo;
                try
                {
                    tipo = row.Tipo!.FromDescription<TipoProducto>();
                }
                catch (ArgumentException ex)
                {
                    throw new ValidationException("TIPO_INVALIDO", $"Error en fila {row.Codigo}: {ex.Message}");
                }

                UnidadMedida unidadMedida;
                try
                {
                    unidadMedida = row.UnidadMedida!.FromDescription<UnidadMedida>();
                }
                catch (ArgumentException ex)
                {
                    throw new ValidationException("UNIDAD_MEDIDA_INVALIDA", $"Error en fila {row.Codigo}: {ex.Message}");
                }

                var producto = new Producto
                {
                    Id = Guid.NewGuid(),
                    TenantId = _currentUser.TenantId,
                    Codigo = row.Codigo,
                    Descripcion = row.Descripcion!,
                    Tipo = tipo,
                    PrecioUnitario = row.PrecioUnitario!.Value,
                    MonedaId = monedaDefault.Id,
                    UnidadMedida = unidadMedida,
                    AlicuotaIva = row.AlicuotaIva!.Value,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = _currentUser.UserId
                };

                await _unitOfWork.Productos.AddAsync(producto, ct);
                importados++;
            }

            await _unitOfWork.SaveChangesAsync(ct);
            await _unitOfWork.CommitTransactionAsync(ct);

            _logger.LogInformation("Importación de productos completada: {Importados} importados, {Omitidos} omitidos",
                importados, omitidos);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(ct);
            throw;
        }
        finally
        {
            _previewCache.Remove(request.ImportToken);
        }

        return new ImportConfirmResponse
        (
            importados,
            omitidos,
            $"Se importaron {importados} productos correctamente"
        );
    }

    /// <inheritdoc />
    public Task<byte[]> GetPlantillaClientesAsync(string formato, CancellationToken ct = default)
    {
        return _fileParser.GeneratePlantillaClientesAsync(formato, ct);
    }

    /// <inheritdoc />
    public Task<byte[]> GetPlantillaProductosAsync(string formato, CancellationToken ct = default)
    {
        return _fileParser.GeneratePlantillaProductosAsync(formato, ct);
    }

    private async Task<List<ClienteImportRow>> ValidateClienteRowsAsync(
        List<ClienteImportRow> rows,
        CancellationToken ct)
    {
        for (int i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            row.Fila = i + 1;
            row.Errores = new List<string>();

            // Validar campos requeridos
            if (string.IsNullOrWhiteSpace(row.TipoDocumento))
            {
                row.Errores.Add("Tipo de documento es requerido");
            }
            else if (!new[] { "CUIT", "CUIL", "DNI" }.Contains(row.TipoDocumento.ToUpper()))
            {
                row.Errores.Add("Tipo de documento inválido (CUIT, CUIL o DNI)");
            }
            else
            {
                row.TipoDocumento = row.TipoDocumento.ToUpper();
            }

            if (string.IsNullOrWhiteSpace(row.NumeroDocumento))
            {
                row.Errores.Add("Número de documento es requerido");
            }
            else
            {
                row.NumeroDocumento = row.NumeroDocumento.Replace("-", "").Replace(".", "").Trim();

                if (row.TipoDocumento == "CUIT" || row.TipoDocumento == "CUIL")
                {
                    if (!ValidarCuit(row.NumeroDocumento))
                    {
                        row.Errores.Add("CUIT/CUIL inválido: dígito verificador incorrecto");
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(row.RazonSocial))
            {
                row.Errores.Add("Razón social es requerida");
            }

            if (string.IsNullOrWhiteSpace(row.CondicionIva))
            {
                row.Errores.Add("Condición IVA es requerida");
            }
            else if (!Enum.TryParse<CondicionIva>(row.CondicionIva.ToUpper(), out _))
            {
                row.Errores.Add("Condición IVA inválida (RI, MO, CF, EX, NR)");
            }
            else
            {
                row.CondicionIva = row.CondicionIva.ToUpper();
            }

            // Verificar duplicado en el sistema
            if (row.Errores.Count == 0 && !string.IsNullOrEmpty(row.TipoDocumento) && !string.IsNullOrEmpty(row.NumeroDocumento))
            {
                if (await _unitOfWork.Clientes.ExisteDocumentoAsync(
                    _currentUser.TenantId, row.TipoDocumento.FromDescription<TipoDocumento>(), row.NumeroDocumento, null, ct))
                {
                    row.Errores.Add("Ya existe un cliente con este documento");
                }
            }

            row.Estado = row.Errores.Count == 0 ? "VALIDO" : "ERROR";
        }

        return rows;
    }

    private async Task<List<ProductoImportRow>> ValidateProductoRowsAsync(
        List<ProductoImportRow> rows,
        CancellationToken ct)
    {
        var validUnidades = new[] { "UN", "HS", "MES", "KG", "LT", "MT", "M2", "SRV" };
        var validAlicuotas = new[] { 0m, 2.5m, 5m, 10.5m, 21m, 27m };

        for (int i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            row.Fila = i + 1;
            row.Errores = new List<string>();

            if (string.IsNullOrWhiteSpace(row.Descripcion))
            {
                row.Errores.Add("Descripción es requerida");
            }

            if (string.IsNullOrWhiteSpace(row.Tipo))
            {
                row.Errores.Add("Tipo es requerido (P o S)");
            }
            else if (!new[] { "P", "S" }.Contains(row.Tipo.ToUpper()))
            {
                row.Errores.Add("Tipo inválido (P=Producto, S=Servicio)");
            }
            else
            {
                row.Tipo = row.Tipo.ToUpper();
            }

            if (!row.PrecioUnitario.HasValue || row.PrecioUnitario <= 0)
            {
                row.Errores.Add("Precio unitario es requerido y debe ser mayor a 0");
            }

            if (string.IsNullOrWhiteSpace(row.UnidadMedida))
            {
                row.Errores.Add("Unidad de medida es requerida");
            }
            else if (!validUnidades.Contains(row.UnidadMedida.ToUpper()))
            {
                row.Errores.Add($"Unidad de medida inválida ({string.Join(", ", validUnidades)})");
            }
            else
            {
                row.UnidadMedida = row.UnidadMedida.ToUpper();
            }

            if (!row.AlicuotaIva.HasValue)
            {
                row.Errores.Add("Alícuota IVA es requerida");
            }
            else if (!validAlicuotas.Contains(row.AlicuotaIva.Value))
            {
                row.Errores.Add($"Alícuota IVA inválida ({string.Join(", ", validAlicuotas)})");
            }

            // Verificar código duplicado si tiene código
            if (row.Errores.Count == 0 && !string.IsNullOrEmpty(row.Codigo))
            {
                if (await _unitOfWork.Productos.ExisteCodigoAsync(
                    _currentUser.TenantId, row.Codigo, null, ct))
                {
                    row.Errores.Add("Ya existe un producto con este código");
                }
            }

            row.Estado = row.Errores.Count == 0 ? "VALIDO" : "ERROR";
        }

        return rows;
    }

    private static bool ValidarCuit(string cuit)
    {
        if (cuit.Length != 11 || !cuit.All(char.IsDigit))
            return false;

        int[] mult = { 5, 4, 3, 2, 7, 6, 5, 4, 3, 2 };
        int sum = 0;

        for (int i = 0; i < 10; i++)
        {
            sum += int.Parse(cuit[i].ToString()) * mult[i];
        }

        int checkDigit = 11 - (sum % 11);
        if (checkDigit == 11) checkDigit = 0;
        if (checkDigit == 10) return false;

        return checkDigit == int.Parse(cuit[10].ToString());
    }

    private static void CleanOldCache()
    {
        var oneHourAgo = DateTime.UtcNow.AddHours(-1);
        var expiredKeys = _previewCache
            .Where(kvp => kvp.Value.CreatedAt < oneHourAgo)
            .Select(kvp => kvp.Key)
            .ToList();

        foreach (var key in expiredKeys)
        {
            _previewCache.Remove(key);
        }
    }

    private class ImportPreviewData
    {
        public Guid TenantId { get; set; }
        public string Type { get; set; } = "";
        public List<object> Rows { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }
}
