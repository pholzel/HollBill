namespace HolBill.Infrastructure.Configuration;

/// <summary>
/// Configuración para el servicio de almacenamiento de archivos.
/// </summary>
public class StorageSettings
{
    /// <summary>
    /// Ruta base para almacenamiento.
    /// </summary>
    public string BasePath { get; set; } = "./storage";

    /// <summary>
    /// Ruta para almacenar certificados ARCA.
    /// </summary>
    public string CertificatesPath { get; set; } = "./storage/certificates";

    /// <summary>
    /// Ruta para almacenar PDFs generados.
    /// </summary>
    public string PdfsPath { get; set; } = "./storage/pdfs";

    /// <summary>
    /// Ruta para almacenar archivos de importación temporales.
    /// </summary>
    public string ImportsPath { get; set; } = "./storage/imports";

    /// <summary>
    /// Ruta para almacenar logos de tenants.
    /// </summary>
    public string LogosPath { get; set; } = "./storage/logos";

    /// <summary>
    /// Tamaño máximo de archivo permitido en MB.
    /// </summary>
    public int MaxFileSizeMb { get; set; } = 10;

    /// <summary>
    /// Obtiene el tamaño máximo en bytes.
    /// </summary>
    public long MaxFileSizeBytes => MaxFileSizeMb * 1024 * 1024;
}
