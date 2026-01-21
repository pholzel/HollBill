// ============================================
// ARCHIVO: src/HolBill.Domain/Repositories/IUnitOfWork.cs
// MODIFICADO: Agregados métodos ExecuteInTransactionAsync
// ============================================

namespace HolBill.Domain.Repositories;

/// <summary>
/// Unidad de trabajo que agrupa todos los repositorios y maneja transacciones.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    // Repositorios
    IPlanLimitRepository PlanLimits { get; }
    ITenantRepository Tenants { get; }
    IUserRepository Users { get; }
    IMonedaRepository Monedas { get; }
    IClienteRepository Clientes { get; }
    IProductoRepository Productos { get; }
    IPuntoVentaRepository PuntosVenta { get; }
    ISecuenciaComprobanteRepository SecuenciasComprobante { get; }
    IComprobanteRepository Comprobantes { get; }
    IComprobanteDetalleRepository ComprobanteDetalles { get; }
    IDescuentoCantidadRepository DescuentosCantidad { get; }

    /// <summary>
    /// Guarda todos los cambios pendientes en la base de datos
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken ct = default);

    /// <summary>
    /// Inicia una transacción de base de datos
    /// NOTA: Cuando se usa ExecutionStrategy (reintentos), preferir ExecuteInTransactionAsync
    /// </summary>
    Task BeginTransactionAsync(CancellationToken ct = default);

    /// <summary>
    /// Confirma la transacción actual
    /// </summary>
    Task CommitTransactionAsync(CancellationToken ct = default);

    /// <summary>
    /// Revierte la transacción actual
    /// </summary>
    Task RollbackTransactionAsync(CancellationToken ct = default);

    /// <summary>
    /// Indica si hay una transacción activa
    /// </summary>
    bool HasActiveTransaction { get; }

    /// <summary>
    /// Ejecuta una operación dentro de una transacción usando ExecutionStrategy.
    /// Compatible con la estrategia de reintentos de EF Core.
    /// </summary>
    /// <typeparam name="TResult">Tipo de resultado</typeparam>
    /// <param name="operation">Operación a ejecutar dentro de la transacción</param>
    /// <param name="ct">Token de cancelación</param>
    /// <returns>Resultado de la operación</returns>
    Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken ct = default);

    /// <summary>
    /// Ejecuta una operación dentro de una transacción usando ExecutionStrategy (sin resultado).
    /// Compatible con la estrategia de reintentos de EF Core.
    /// </summary>
    /// <param name="operation">Operación a ejecutar dentro de la transacción</param>
    /// <param name="ct">Token de cancelación</param>
    Task ExecuteInTransactionAsync(
        Func<CancellationToken, Task> operation,
        CancellationToken ct = default);
}
