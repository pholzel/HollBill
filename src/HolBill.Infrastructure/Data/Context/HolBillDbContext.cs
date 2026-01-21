using HolBill.Application.Interfaces;
using HolBill.Domain.Entities;
using HolBill.Domain.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HolBill.Infrastructure.Data.Context;

/// <summary>
/// DbContext principal de HolBill con soporte multi-tenant.
/// </summary>
public class HolBillDbContext : DbContext
{
    private readonly ICurrentUserService? _currentUserService;
    private readonly ILogger<HolBillDbContext>? _logger;

    public HolBillDbContext(DbContextOptions<HolBillDbContext> options)
        : base(options)
    {
    }

    public HolBillDbContext(
        DbContextOptions<HolBillDbContext> options,
        ICurrentUserService currentUserService,
        ILogger<HolBillDbContext>? logger = null)
        : base(options)
    {
        _currentUserService = currentUserService;
        _logger = logger;
    }

    // DbSets
    public DbSet<PlanLimit> PlanLimits => Set<PlanLimit>();
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Moneda> Monedas => Set<Moneda>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<DescuentoCantidad> DescuentosCantidad => Set<DescuentoCantidad>();
    public DbSet<PuntoVenta> PuntosVenta => Set<PuntoVenta>();
    public DbSet<SecuenciaComprobante> SecuenciasComprobante => Set<SecuenciaComprobante>();
    public DbSet<Comprobante> Comprobantes => Set<Comprobante>();
    public DbSet<ComprobanteDetalle> ComprobanteDetalles => Set<ComprobanteDetalle>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        // HABILITAR LOGGING DETALLADO (solo en Development)
        #if DEBUG
        optionsBuilder
            .EnableSensitiveDataLogging()  // Muestra valores de parámetros
            .EnableDetailedErrors()        // Errores detallados
            .LogTo(
                message => _logger?.LogInformation(message),
                new[] { DbLoggerCategory.Database.Command.Name },
                LogLevel.Information
            );
        #endif
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplicar todas las configuraciones del assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HolBillDbContext).Assembly);

        // Configuración global de strings (por si no están en Configuration)
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                // Si es string y no tiene MaxLength configurado, establecer un default
                if (property.ClrType == typeof(string) && property.GetMaxLength() == null)
                {
                    property.SetMaxLength(500); // Default conservador
                }
            }
        }

        // Aplicar filtros globales multi-tenant
        ApplyGlobalFilters(modelBuilder);
    }

    /// <summary>
    /// Aplica filtros globales para multi-tenancy y soft delete.
    /// </summary>
    private void ApplyGlobalFilters(ModelBuilder modelBuilder)
    {
        // Filtro para Cliente
        modelBuilder.Entity<Cliente>().HasQueryFilter(e => 
            !e.IsDeleted && 
            (_currentUserService == null || e.TenantId == _currentUserService.TenantId));

        // Filtro para Producto
        modelBuilder.Entity<Producto>().HasQueryFilter(e => 
            !e.IsDeleted && 
            (_currentUserService == null || e.TenantId == _currentUserService.TenantId));

        // Filtro para PuntoVenta
        modelBuilder.Entity<PuntoVenta>().HasQueryFilter(e => 
            !e.IsDeleted && 
            (_currentUserService == null || e.TenantId == _currentUserService.TenantId));

        // Filtro para Comprobante (sin soft delete, solo tenant)
        modelBuilder.Entity<Comprobante>().HasQueryFilter(e => 
            _currentUserService == null || e.TenantId == _currentUserService.TenantId);

        // Filtro para User
        modelBuilder.Entity<User>().HasQueryFilter(e => 
            !e.IsDeleted && 
            (_currentUserService == null || e.TenantId == _currentUserService.TenantId));

        // Filtro para Tenant (sin filtro de tenant, solo soft delete)
        modelBuilder.Entity<Tenant>().HasQueryFilter(e => !e.IsDeleted);

        // PlanLimit y Moneda no tienen filtro de tenant (son globales)
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        UpdateAuditFields();
        return base.SaveChanges();
    }

    /// <summary>
    /// Actualiza automáticamente los campos de auditoría.
    /// </summary>
    private void UpdateAuditFields()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            // Actualizar BaseEntity
            if (entry.Entity is BaseEntity baseEntity)
            {
                if (entry.State == EntityState.Added)
                {
                    baseEntity.CreatedAt = DateTime.UtcNow;
                }
                else
                {
                    baseEntity.UpdatedAt = DateTime.UtcNow;
                }
            }

            // Actualizar IAuditableEntity
            if (entry.Entity is IAuditableEntity auditableEntity && _currentUserService?.IsAuthenticated == true)
            {
                if (entry.State == EntityState.Added)
                {
                    auditableEntity.CreatedBy = _currentUserService.UserId;
                }
                else
                {
                    auditableEntity.UpdatedBy = _currentUserService.UserId;
                }
            }

            // Asignar TenantId automáticamente en entidades nuevas
            if (entry.State == EntityState.Added && 
                entry.Entity is ITenantEntity tenantEntity && 
                tenantEntity.TenantId == Guid.Empty &&
                _currentUserService?.IsAuthenticated == true)
            {
                tenantEntity.TenantId = _currentUserService.TenantId;
            }
        }
    }
}
