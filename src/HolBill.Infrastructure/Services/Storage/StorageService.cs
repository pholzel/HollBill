using System.Security.Cryptography;
using System.Text;
using HolBill.Application.Interfaces.External;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace HolBill.Infrastructure.Services.Storage;

/// <summary>
/// Servicio de almacenamiento de archivos en sistema de archivos local
/// En producción se podría reemplazar por Azure Blob Storage, S3, etc.
/// </summary>
public class StorageService : IStorageService
{
    private readonly ILogger<StorageService> _logger;
    private readonly string _basePath;
    private readonly string _baseUrl;
    private readonly string _encryptionKey;

    public StorageService(
        ILogger<StorageService> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _basePath = configuration["Storage:BasePath"] ?? Path.Combine(Directory.GetCurrentDirectory(), "storage");
        _baseUrl = configuration["Storage:BaseUrl"] ?? "/storage";
        _encryptionKey = configuration["Storage:EncryptionKey"] ?? "HolBill-Default-Key-Change-In-Production!";
        
        // Asegurar que existan los directorios base
        EnsureDirectoryExists(_basePath);
        EnsureDirectoryExists(Path.Combine(_basePath, "logos"));
        EnsureDirectoryExists(Path.Combine(_basePath, "certificados"));
        EnsureDirectoryExists(Path.Combine(_basePath, "comprobantes"));
    }

    /// <summary>
    /// Guarda un archivo y retorna la URL
    /// </summary>
    public async Task<string> GuardarArchivoAsync(
        string carpeta, 
        string nombreArchivo, 
        byte[] contenido, 
        string contentType, 
        CancellationToken ct = default)
    {
        try
        {
            var carpetaPath = Path.Combine(_basePath, carpeta);
            EnsureDirectoryExists(carpetaPath);

            // Generar nombre único para evitar colisiones
            var extension = Path.GetExtension(nombreArchivo);
            var nombreUnico = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(carpetaPath, nombreUnico);

            await File.WriteAllBytesAsync(filePath, contenido, ct);

            var url = $"{_baseUrl}/{carpeta}/{nombreUnico}";
            
            _logger.LogDebug("Archivo guardado: {FilePath} -> {Url}", filePath, url);

            return url;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error guardando archivo {Nombre} en {Carpeta}", nombreArchivo, carpeta);
            throw;
        }
    }

    /// <summary>
    /// Obtiene un archivo por su URL
    /// </summary>
    public async Task<byte[]?> ObtenerArchivoAsync(string url, CancellationToken ct = default)
    {
        try
        {
            var relativePath = url.StartsWith(_baseUrl) 
                ? url[_baseUrl.Length..].TrimStart('/')
                : url.TrimStart('/');
            
            var filePath = Path.Combine(_basePath, relativePath);

            if (!File.Exists(filePath))
            {
                _logger.LogWarning("Archivo no encontrado: {FilePath}", filePath);
                return null;
            }

            return await File.ReadAllBytesAsync(filePath, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error obteniendo archivo {Url}", url);
            throw;
        }
    }

    /// <summary>
    /// Elimina un archivo
    /// </summary>
    public Task<bool> EliminarArchivoAsync(string url, CancellationToken ct = default)
    {
        try
        {
            var relativePath = url.StartsWith(_baseUrl)
                ? url[_baseUrl.Length..].TrimStart('/')
                : url.TrimStart('/');
            
            var filePath = Path.Combine(_basePath, relativePath);

            if (!File.Exists(filePath))
            {
                _logger.LogWarning("Archivo a eliminar no encontrado: {FilePath}", filePath);
                return Task.FromResult(false);
            }

            File.Delete(filePath);
            _logger.LogDebug("Archivo eliminado: {FilePath}", filePath);
            
            return Task.FromResult(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error eliminando archivo {Url}", url);
            throw;
        }
    }

    /// <summary>
    /// Guarda el logo de un tenant
    /// </summary>
    public async Task<string> GuardarLogoAsync(
        Guid tenantId, 
        byte[] contenido, 
        string extension, 
        CancellationToken ct = default)
    {
        var nombreArchivo = $"logo_{tenantId:N}{extension}";
        return await GuardarArchivoAsync("logos", nombreArchivo, contenido, GetContentType(extension), ct);
    }

    /// <summary>
    /// Guarda el certificado de un tenant (cifrado)
    /// </summary>
    public async Task<string> GuardarCertificadoAsync(
        Guid tenantId, 
        byte[] contenido, 
        CancellationToken ct = default)
    {
        try
        {
            // Cifrar el certificado antes de guardarlo
            var contenidoCifrado = Encrypt(contenido, tenantId.ToString());

            var carpetaPath = Path.Combine(_basePath, "certificados");
            EnsureDirectoryExists(carpetaPath);

            var nombreArchivo = $"cert_{tenantId:N}.enc";
            var filePath = Path.Combine(carpetaPath, nombreArchivo);

            await File.WriteAllBytesAsync(filePath, contenidoCifrado, ct);

            _logger.LogInformation("Certificado guardado para tenant {TenantId}", tenantId);

            return $"{_baseUrl}/certificados/{nombreArchivo}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error guardando certificado para tenant {TenantId}", tenantId);
            throw;
        }
    }

    /// <summary>
    /// Obtiene el certificado de un tenant (descifrado)
    /// </summary>
    public async Task<byte[]?> ObtenerCertificadoAsync(Guid tenantId, CancellationToken ct = default)
    {
        try
        {
            var nombreArchivo = $"cert_{tenantId:N}.enc";
            var filePath = Path.Combine(_basePath, "certificados", nombreArchivo);

            if (!File.Exists(filePath))
            {
                _logger.LogWarning("Certificado no encontrado para tenant {TenantId}", tenantId);
                return null;
            }

            var contenidoCifrado = await File.ReadAllBytesAsync(filePath, ct);
            return Decrypt(contenidoCifrado, tenantId.ToString());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error obteniendo certificado para tenant {TenantId}", tenantId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<CertificadoTenant?> ObtenerCertificadoConPasswordAsync(
        Guid tenantId, 
        CancellationToken ct = default)
    {
        try
        {
            var certificado = await ObtenerCertificadoAsync(tenantId, ct);
            if (certificado == null)
            {
                return null;
            }

            // El password del certificado se almacena cifrado en un archivo separado
            var passwordPath = Path.Combine(_basePath, "certificados", $"pwd_{tenantId:N}.enc");
            string? password = null;
            
            if (File.Exists(passwordPath))
            {
                var passwordCifrado = await File.ReadAllBytesAsync(passwordPath, ct);
                var passwordBytes = Decrypt(passwordCifrado, tenantId.ToString());
                password = System.Text.Encoding.UTF8.GetString(passwordBytes);
            }

            return new CertificadoTenant(certificado, password ?? string.Empty);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error obteniendo certificado con password para tenant {TenantId}", tenantId);
            throw;
        }
    }

    /// <summary>
    /// Guarda el password del certificado de un tenant (cifrado)
    /// </summary>
    public async Task GuardarPasswordCertificadoAsync(
        Guid tenantId, 
        string password, 
        CancellationToken ct = default)
    {
        try
        {
            var passwordBytes = System.Text.Encoding.UTF8.GetBytes(password);
            var passwordCifrado = Encrypt(passwordBytes, tenantId.ToString());

            var carpetaPath = Path.Combine(_basePath, "certificados");
            EnsureDirectoryExists(carpetaPath);

            var passwordPath = Path.Combine(carpetaPath, $"pwd_{tenantId:N}.enc");
            await File.WriteAllBytesAsync(passwordPath, passwordCifrado, ct);

            _logger.LogInformation("Password de certificado guardado para tenant {TenantId}", tenantId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error guardando password de certificado para tenant {TenantId}", tenantId);
            throw;
        }
    }


    #region Helpers

    private static void EnsureDirectoryExists(string path)
    {
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }
    }

    private static string GetContentType(string extension)
    {
        return extension.ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".pdf" => "application/pdf",
            ".pfx" => "application/x-pkcs12",
            _ => "application/octet-stream"
        };
    }

    /// <summary>
    /// Cifra datos usando AES-256-CBC
    /// </summary>
    private byte[] Encrypt(byte[] data, string salt)
    {
        using var aes = Aes.Create();
        aes.KeySize = 256;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        // Derivar clave del master key + salt (tenantId)
        using var kdf = new Rfc2898DeriveBytes(
            password: _encryptionKey,
            salt: Encoding.UTF8.GetBytes(salt),
            iterations: 100000,
            hashAlgorithm: HashAlgorithmName.SHA256);

        aes.Key = kdf.GetBytes(32); // 256 bits
        aes.GenerateIV();

        using var encryptor = aes.CreateEncryptor();
        var encrypted = encryptor.TransformFinalBlock(data, 0, data.Length);

        // Prepend IV to encrypted data
        var result = new byte[aes.IV.Length + encrypted.Length];
        Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
        Buffer.BlockCopy(encrypted, 0, result, aes.IV.Length, encrypted.Length);

        return result;
    }

    /// <summary>
    /// Descifra datos usando AES-256-CBC
    /// </summary>
    private byte[] Decrypt(byte[] encryptedData, string salt)
    {
        using var aes = Aes.Create();
        aes.KeySize = 256;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        // Derivar clave del master key + salt (tenantId)
        using var kdf = new Rfc2898DeriveBytes(
            password: _encryptionKey,
            salt: Encoding.UTF8.GetBytes(salt),
            iterations: 100000,
            hashAlgorithm: HashAlgorithmName.SHA256);

        aes.Key = kdf.GetBytes(32); // 256 bits

        // Extract IV from the beginning of encrypted data
        var iv = new byte[16];
        Buffer.BlockCopy(encryptedData, 0, iv, 0, 16);
        aes.IV = iv;

        var cipherText = new byte[encryptedData.Length - 16];
        Buffer.BlockCopy(encryptedData, 16, cipherText, 0, cipherText.Length);

        using var decryptor = aes.CreateDecryptor();
        return decryptor.TransformFinalBlock(cipherText, 0, cipherText.Length);
    }

    #endregion
}
