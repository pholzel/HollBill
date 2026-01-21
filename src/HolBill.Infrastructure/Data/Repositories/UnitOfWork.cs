// ============================================
// ARCHIVO: src/HolBill.Infrastructure/Data/Repositories/UnitOfWork.cs
// MODIFICADO: Agregado soporte para ExecutionStrategy
// ============================================

using HolBill.Domain.Repositories;
using HolBill.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace HolBill.Infrastructure.Data.Repositories;

/// <summary>
/// Implementación del Unit of Work que coordina las operaciones de repositorios.
/// Soporta transacciones con ExecutionStrategy para reintentos.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly HolBillDbContext _context;
    private IDbContextTransaction? _transaction;

    private IClienteRepository? _clientes;
    private IProductoRepository? _productos;
    private IComprobanteRepository? _comprobantes;
    private IComprobanteDetalleRepository? _comprobanteDetalles;
    private IDescuentoCantidadRepository? _descuentosCantidad;
    private IMonedaRepository? _monedas;
    private IPlanLimitRepository? _planLimits;
    private IPuntoVentaRepository? _puntosVenta;
    private ISecuenciaComprobanteRepository? _secuenciasComprobante;
    private ITenantRepository? _tenants;
    private IUserRepository? _users;

    public UnitOfWork(HolBillDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public IClienteRepository Clientes => 
        _clientes ??= new ClienteRepository(_context);

    /// <inheritdoc />
    public IProductoRepository Productos => 
        _productos ??= new ProductoRepository(_context);

    /// <inheritdoc />
    public IComprobanteRepository Comprobantes => 
        _comprobantes ??= new ComprobanteRepository(_context);

    /// <inheritdoc />
    public IComprobanteDetalleRepository ComprobanteDetalles => 
        _comprobanteDetalles ??= new ComprobanteDetalleRepository(_context);

    /// <inheritdoc />
    public IDescuentoCantidadRepository DescuentosCantidad => 
        _descuentosCantidad ??= new DescuentoCantidadRepository(_context);

    /// <inheritdoc />
    public IMonedaRepository Monedas => 
        _monedas ??= new MonedaRepository(_context);

    /// <inheritdoc />
    public IPlanLimitRepository PlanLimits => 
        _planLimits ??= new PlanLimitRepository(_context);

    /// <inheritdoc />
    public IPuntoVentaRepository PuntosVenta => 
        _puntosVenta ??= new PuntoVentaRepository(_context);

    /// <inheritdoc />
    public ISecuenciaComprobanteRepository SecuenciasComprobante => 
        _secuenciasComprobante ??= new SecuenciaComprobanteRepository(_context);

    /// <inheritdoc />
    public ITenantRepository Tenants => 
        _tenants ??= new TenantRepository(_context);

    /// <inheritdoc />
    public IUserRepository Users => 
        _users ??= new UserRepository(_context);

    /// <inheritdoc />
    public bool HasActiveTransaction => _transaction != null;
    
    /// <inheritdoc />
    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return await _context.SaveChangesAsync(ct);
    }

    /// <inheritdoc />
    public async Task BeginTransactionAsync(CancellationToken ct = default)
    {
        // NOTA: Este método ya no debe usarse directamente cuando hay ExecutionStrategy
        // En su lugar, usar ExecuteInTransactionAsync
        _transaction = await _context.Database.BeginTransactionAsync(ct);
    }

    /// <inheritdoc />
    public async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <inheritdoc />
    public async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <summary>
    /// Ejecuta una operación dentro de una transacción usando ExecutionStrategy.
    /// Esto permite usar transacciones con la estrategia de reintentos de EF Core.
    /// </summary>
    /// <typeparam name="TResult">Tipo de resultado</typeparam>
    /// <param name="operation">Operación a ejecutar</param>
    /// <param name="ct">Token de cancelación</param>
    /// <returns>Resultado de la operación</returns>
    public async Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken ct = default)
    {
        // Obtener la estrategia de ejecución configurada
        var strategy = _context.Database.CreateExecutionStrategy();

        // Ejecutar la operación con la estrategia (permite reintentos)
        return await strategy.ExecuteAsync(async (cancellationToken) =>
        {
            // Iniciar transacción
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            
            try
            {
                // Ejecutar la operación
                var result = await operation(cancellationToken);
                
                // Guardar cambios
                await _context.SaveChangesAsync(cancellationToken);
                
                // Confirmar transacción
                await transaction.CommitAsync(cancellationToken);
                
                return result;
            }
            catch
            {
                // En caso de error, hacer rollback
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }, ct);
    }

    /// <summary>
    /// Ejecuta una operación dentro de una transacción usando ExecutionStrategy (sin resultado).
    /// </summary>
    /// <param name="operation">Operación a ejecutar</param>
    /// <param name="ct">Token de cancelación</param>
    public async Task ExecuteInTransactionAsync(
        Func<CancellationToken, Task> operation,
        CancellationToken ct = default)
    {
        await ExecuteInTransactionAsync<object?>(async (cancellationToken) =>
        {
            await operation(cancellationToken);
            return null;
        }, ct);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}
