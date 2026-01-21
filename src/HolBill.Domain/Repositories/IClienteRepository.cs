using HolBill.Domain.Entities;
using HolBill.Domain.Enums;

namespace HolBill.Domain.Repositories;

/// <summary>
/// Repositorio específico para Clientes.
/// </summary>
public interface IClienteRepository : IRepository<Cliente>
{
    /// <summary>
    /// Obtiene un cliente por tipo y número de documento
    /// </summary>
    Task<Cliente?> GetByDocumentoAsync(
        Guid tenantId, 
        TipoDocumento tipoDoc, 
        string numDoc, 
        CancellationToken ct = default);

    /// <summary>
    /// Verifica si existe un cliente con el documento especificado
    /// </summary>
    Task<bool> ExisteDocumentoAsync(
        Guid tenantId, 
        TipoDocumento tipoDoc, 
        string numDoc, 
        Guid? excludeId = null, 
        CancellationToken ct = default);

    /// <summary>
    /// Cuenta los clientes de un tenant (excluyendo eliminados)
    /// </summary>
    Task<int> CountByTenantAsync(Guid tenantId, CancellationToken ct = default);

    /// <summary>
    /// Busca clientes por término de búsqueda y filtros
    /// </summary>
    Task<IEnumerable<Cliente>> SearchAsync(
        Guid tenantId, 
        string? search, 
        CondicionIva? condicion, 
        bool? isActive, 
        CancellationToken ct = default);

    /// <summary>
    /// Obtiene clientes activos para selector (búsqueda rápida)
    /// </summary>
    Task<IEnumerable<Cliente>> GetActivosParaSelectorAsync(
        Guid tenantId, 
        string? search, 
        int limit = 10, 
        CancellationToken ct = default);

    /// <summary>
    /// Verifica si el cliente tiene comprobantes asociados
    /// </summary>
    Task<bool> TieneComprobantesAsync(Guid clienteId, CancellationToken ct = default);
}
