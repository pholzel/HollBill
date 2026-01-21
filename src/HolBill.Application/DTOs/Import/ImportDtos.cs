namespace HolBill.Application.DTOs.Import;

// Request para confirmar importación
public record ConfirmImportRequest(
    string ImportToken
);

// Response genérico de preview (usado por el servicio)
public record ImportPreviewResponse<T>(
    int TotalRegistros,
    int Validos,
    int ConErrores,
    IEnumerable<T> Preview,
    string ImportToken
);

// Response de confirmación
public record ImportConfirmResponse(
    int Importados,
    int Omitidos,
    string Message
);

// Fila de cliente para importación
// public record ClienteImportRow(
//     int Fila,
//     string TipoDocumento,
//     string NumeroDocumento,
//     string RazonSocial,
//     string CondicionIva,
//     string? Email,
//     string? Telefono,
//     string? Domicilio,
//     string Estado,
//     IEnumerable<string> Errores
// );

public class ClienteImportRow
{
    public int Fila { get; set; }
    public string TipoDocumento { get; set; } = string.Empty;
    public string NumeroDocumento { get; set; } = string.Empty;
    public string RazonSocial { get; set; } = string.Empty;
    public string CondicionIva { get; set; } = string.Empty;

    public string? Email{ get; set; } = string.Empty;
    public string? Telefono{ get; set; } = string.Empty;
    public string? Domicilio{ get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;

    public List<string> Errores { get; set; } = new();
}


// Fila de producto para importación
public class ProductoImportRow
{
    public int Fila { get; set; }

    public string? Codigo { get; set; }

    public string Descripcion { get; set; } = string.Empty;

    public string Tipo { get; set; } = string.Empty;

    public decimal? PrecioUnitario { get; set; }

    public string UnidadMedida { get; set; } = string.Empty;

    public decimal? AlicuotaIva { get; set; }

    public string Estado { get; set; } = string.Empty;

    public List<string> Errores { get; set; } = new();
}

// public record ProductoImportRow(
//     int Fila,
//     string? Codigo,
//     string Descripcion,
//     string Tipo,
//     decimal? PrecioUnitario,
//     string UnidadMedida,
//     decimal? AlicuotaIva,
//     string Estado,
//     IEnumerable<string> Errores
// );

public record ImportErrorDetail(
    int Fila,
    string Campo,
    string Error
);

/// <summary>
/// Resultado de importación
/// </summary>
public record ImportResultResponse(
    int TotalProcesados,
    int Importados,
    int Omitidos,
    int ConErrores,
    IEnumerable<ImportErrorDetail> Errores,
    string Message
);