using HolBill.Application.DTOs.Catalogos;
using HolBill.Domain.Enums;
using HolBill.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace HolBill.Application.Services.Catalogos;

/// <summary>
/// Servicio para obtener catálogos y datos de referencia del sistema.
/// </summary>
public class CatalogoService : ICatalogoService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CatalogoService> _logger;

    public CatalogoService(
        IUnitOfWork unitOfWork,
        ILogger<CatalogoService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<MonedaCatalogoDto>> GetMonedasAsync(CancellationToken ct = default)
    {
        var monedas = await _unitOfWork.Monedas.GetActivasAsync(ct);
        return monedas.Select(m => new MonedaCatalogoDto
        {
            Id = m.Id,
            Codigo = m.Codigo,
            Nombre = m.Nombre,
            Simbolo = m.Simbolo,
            IsDefault = m.IsDefault
        });
    }

    /// <inheritdoc />
    public Task<IEnumerable<CondicionIvaCatalogoDto>> GetCondicionesIvaAsync(CancellationToken ct = default)
    {
        return Task.FromResult(CatalogosProvider.GetCondicionesIva());
    }

    /// <inheritdoc />
    public Task<IEnumerable<TipoDocumentoCatalogoDto>> GetTiposDocumentoAsync(CancellationToken ct = default)
    {
        return Task.FromResult(CatalogosProvider.GetTiposDocumento());
    }

    /// <inheritdoc />
    public Task<IEnumerable<UnidadMedidaCatalogoDto>> GetUnidadesMedidaAsync(CancellationToken ct = default)
    {
        return Task.FromResult(CatalogosProvider.GetUnidadesMedida());
    }

    /// <inheritdoc />
    public Task<IEnumerable<AlicuotaIvaCatalogoDto>> GetAlicuotasIvaAsync(CancellationToken ct = default)
    {
        return Task.FromResult(CatalogosProvider.GetAlicuotasIva());
    }

    /// <inheritdoc />
    public Task<IEnumerable<TipoComprobanteCatalogoDto>> GetTiposComprobanteAsync(CancellationToken ct = default)
    {
        return Task.FromResult(CatalogosProvider.GetTiposComprobante());
    }

    /// <inheritdoc />
    public Task<IEnumerable<EstadoComprobanteCatalogoDto>> GetEstadosComprobanteAsync(CancellationToken ct = default)
    {
        var estados = new List<EstadoComprobanteCatalogoDto>
        {
            new(EstadoComprobante.BORRADOR.ToString(), "Borrador"),
            new(EstadoComprobante.ERROR.ToString(), "Error"),
            new(EstadoComprobante.EMITIDA.ToString(), "Emitida"),
            new(EstadoComprobante.ENVIADA.ToString(), "Enviada")
        };
        return Task.FromResult<IEnumerable<EstadoComprobanteCatalogoDto>>(estados);
    }

    /// <inheritdoc />
    public Task<IEnumerable<RolUsuarioCatalogoDto>> GetRolesUsuarioAsync(CancellationToken ct = default)
    {
        var roles = new List<RolUsuarioCatalogoDto>
        {
            new(RolUsuario.OWNER.ToString(), "Dueño de cuenta"),
            new(RolUsuario.ADMIN.ToString(), "Administrador"),
            new(RolUsuario.USER.ToString(), "Usuario"),
            new(RolUsuario.READONLY.ToString(), "Solo lectura")
        };
        return Task.FromResult<IEnumerable<RolUsuarioCatalogoDto>>(roles);
    }
}
