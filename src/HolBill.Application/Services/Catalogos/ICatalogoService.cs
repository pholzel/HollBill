using HolBill.Application.DTOs.Catalogos;

using HolBill.Application.Services.Catalogos;
namespace HolBill.Application.Services.Catalogos;

/// <summary>
/// Servicio para obtener catálogos y datos de referencia del sistema
/// </summary>
public interface ICatalogoService
{
    /// <summary>
    /// Obtiene las monedas disponibles
    /// </summary>
    Task<IEnumerable<MonedaCatalogoDto>> GetMonedasAsync(CancellationToken ct = default);

    /// <summary>
    /// Obtiene las condiciones de IVA
    /// </summary>
    Task<IEnumerable<CondicionIvaCatalogoDto>> GetCondicionesIvaAsync(CancellationToken ct = default);

    /// <summary>
    /// Obtiene los tipos de documento
    /// </summary>
    Task<IEnumerable<TipoDocumentoCatalogoDto>> GetTiposDocumentoAsync(CancellationToken ct = default);

    /// <summary>
    /// Obtiene las unidades de medida
    /// </summary>
    Task<IEnumerable<UnidadMedidaCatalogoDto>> GetUnidadesMedidaAsync(CancellationToken ct = default);

    /// <summary>
    /// Obtiene las alícuotas de IVA
    /// </summary>
    Task<IEnumerable<AlicuotaIvaCatalogoDto>> GetAlicuotasIvaAsync(CancellationToken ct = default);

    /// <summary>
    /// Obtiene los tipos de comprobante
    /// </summary>
    Task<IEnumerable<TipoComprobanteCatalogoDto>> GetTiposComprobanteAsync(CancellationToken ct = default);

    /// <summary>
    /// Obtiene los estados de comprobante
    /// </summary>
    Task<IEnumerable<EstadoComprobanteCatalogoDto>> GetEstadosComprobanteAsync(CancellationToken ct = default);

    /// <summary>
    /// Obtiene los roles de usuario
    /// </summary>
    Task<IEnumerable<RolUsuarioCatalogoDto>> GetRolesUsuarioAsync(CancellationToken ct = default);
}
