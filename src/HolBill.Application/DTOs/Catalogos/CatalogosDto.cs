using HolBill.Application.DTOs.Comprobantes;
using HolBill.Application.DTOs.Configuracion;

namespace HolBill.Application.DTOs.Catalogos;

/// <summary>
/// Item genérico de catálogo
/// </summary>
public record CatalogoItemDto
{
    public string Codigo { get; init; } = string.Empty;
    public string Descripcion { get; init; } = string.Empty;
}

/// <summary>
/// Moneda del sistema
/// </summary>
public record MonedaCatalogoDto
{
    public Guid Id { get; init; }
    public string Codigo { get; init; } = string.Empty;
    public string Nombre { get; init; } = string.Empty;
    public string Simbolo { get; init; } = string.Empty;
    public bool IsDefault { get; init; }
}

/// <summary>
/// Condición IVA
/// </summary>
public record CondicionIvaCatalogoDto
{
    public string Codigo { get; init; } = string.Empty;
    public string Descripcion { get; init; } = string.Empty;
}

/// <summary>
/// Tipo de documento
/// </summary>
public record TipoDocumentoCatalogoDto
{
    public string Codigo { get; init; } = string.Empty;
    public string Descripcion { get; init; } = string.Empty;
    public int Longitud { get; init; }
}

/// <summary>
/// Unidad de medida
/// </summary>
public record UnidadMedidaCatalogoDto
{
    public string Codigo { get; init; } = string.Empty;
    public string Descripcion { get; init; } = string.Empty;
}

/// <summary>
/// Alícuota de IVA
/// </summary>
public record AlicuotaIvaCatalogoDto
{
    public decimal Valor { get; init; }
    public string Descripcion { get; init; } = string.Empty;
}

/// <summary>
/// Tipo de comprobante
/// </summary>
public record TipoComprobanteCatalogoDto
{
    public string Codigo { get; init; } = string.Empty;
    public string Descripcion { get; init; } = string.Empty;
    public bool RequiereArca { get; init; }
}

/// <summary>
/// Provider estático de catálogos
/// </summary>
public static class CatalogosProvider
{
    public static IEnumerable<CondicionIvaCatalogoDto> GetCondicionesIva() => new[]
    {
        new CondicionIvaCatalogoDto { Codigo = "RI", Descripcion = "Responsable Inscripto" },
        new CondicionIvaCatalogoDto { Codigo = "MO", Descripcion = "Monotributista" },
        new CondicionIvaCatalogoDto { Codigo = "CF", Descripcion = "Consumidor Final" },
        new CondicionIvaCatalogoDto { Codigo = "EX", Descripcion = "Exento" },
        new CondicionIvaCatalogoDto { Codigo = "NR", Descripcion = "No Responsable" }
    };

    public static IEnumerable<TipoDocumentoCatalogoDto> GetTiposDocumento() => new[]
    {
        new TipoDocumentoCatalogoDto { Codigo = "CUIT", Descripcion = "CUIT", Longitud = 11 },
        new TipoDocumentoCatalogoDto { Codigo = "CUIL", Descripcion = "CUIL", Longitud = 11 },
        new TipoDocumentoCatalogoDto { Codigo = "DNI", Descripcion = "DNI", Longitud = 8 }
    };

    public static IEnumerable<UnidadMedidaCatalogoDto> GetUnidadesMedida() => new[]
    {
        new UnidadMedidaCatalogoDto { Codigo = "UN", Descripcion = "Unidad" },
        new UnidadMedidaCatalogoDto { Codigo = "HS", Descripcion = "Hora" },
        new UnidadMedidaCatalogoDto { Codigo = "MES", Descripcion = "Mes" },
        new UnidadMedidaCatalogoDto { Codigo = "KG", Descripcion = "Kilogramo" },
        new UnidadMedidaCatalogoDto { Codigo = "LT", Descripcion = "Litro" },
        new UnidadMedidaCatalogoDto { Codigo = "MT", Descripcion = "Metro" },
        new UnidadMedidaCatalogoDto { Codigo = "M2", Descripcion = "Metro cuadrado" },
        new UnidadMedidaCatalogoDto { Codigo = "SRV", Descripcion = "Servicio" }
    };

    public static IEnumerable<AlicuotaIvaCatalogoDto> GetAlicuotasIva() => new[]
    {
        new AlicuotaIvaCatalogoDto { Valor = 21m, Descripcion = "21%" },
        new AlicuotaIvaCatalogoDto { Valor = 10.5m, Descripcion = "10.5%" },
        new AlicuotaIvaCatalogoDto { Valor = 27m, Descripcion = "27%" },
        new AlicuotaIvaCatalogoDto { Valor = 0m, Descripcion = "0% - Exento" }
    };

    public static IEnumerable<TipoComprobanteCatalogoDto> GetTiposComprobante() => new[]
    {
        new TipoComprobanteCatalogoDto { Codigo = "FA", Descripcion = "Factura A", RequiereArca = true },
        new TipoComprobanteCatalogoDto { Codigo = "FB", Descripcion = "Factura B", RequiereArca = true },
        new TipoComprobanteCatalogoDto { Codigo = "FC", Descripcion = "Factura C", RequiereArca = true },
        new TipoComprobanteCatalogoDto { Codigo = "NCA", Descripcion = "Nota de Crédito A", RequiereArca = true },
        new TipoComprobanteCatalogoDto { Codigo = "NCB", Descripcion = "Nota de Crédito B", RequiereArca = true },
        new TipoComprobanteCatalogoDto { Codigo = "NCC", Descripcion = "Nota de Crédito C", RequiereArca = true },
        new TipoComprobanteCatalogoDto { Codigo = "NDA", Descripcion = "Nota de Débito A", RequiereArca = true },
        new TipoComprobanteCatalogoDto { Codigo = "NDB", Descripcion = "Nota de Débito B", RequiereArca = true },
        new TipoComprobanteCatalogoDto { Codigo = "NDC", Descripcion = "Nota de Débito C", RequiereArca = true },
        new TipoComprobanteCatalogoDto { Codigo = "RX", Descripcion = "Remito X", RequiereArca = false }
    };
}

/// <summary>
/// Estado de comprobante
/// </summary>
public record EstadoComprobanteCatalogoDto(
    string Codigo,
    string Descripcion
);

/// <summary>
/// Rol de usuario
/// </summary>
public record RolUsuarioCatalogoDto(
    string Codigo,
    string Descripcion
);

// Alias con nombres simplificados para Controllers

public record TipoDocumentoDto(
    string Codigo,
    string Descripcion,
    int Longitud
);

public record AlicuotaIvaDto(
    int CodigoArca,
    decimal Valor,
    string Descripcion
);

public record TipoComprobanteDto(
    string Codigo,
    int CodigoArca,
    string Descripcion,
    bool RequiereArca
);

public record AllCatalogosDto(
    IEnumerable<MonedaDto> Monedas,
    IEnumerable<TipoDocumentoDto> TiposDocumento,
    IEnumerable<AlicuotaIvaDto> AlicuotasIva,
    IEnumerable<TipoComprobanteDto> TiposComprobante,
    IEnumerable<CondicionIvaCatalogoDto> CondicionesIva,
    IEnumerable<UnidadMedidaCatalogoDto> UnidadesMedida
);