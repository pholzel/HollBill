// ============================================
// ARCHIVO: HolBill.Infrastructure/Persistence/ApplicationDbContext.cs
// DbContext actualizado con logging y configuraciones
// ============================================

using HolBill.Domain.Entities;
using HolBill.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HolBill.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    private readonly ILogger<ApplicationDbContext>? _logger;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ILogger<ApplicationDbContext>? logger = null) 
        : base(options)
    {
        _logger = logger;
    }

    public DbSet<Tenant> Tenants { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Cliente> Clientes { get; set; } = null!;
    // ... otros DbSets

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
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // O aplicar configuraciones específicas:
        // modelBuilder.ApplyConfiguration(new ClienteConfiguration());
        // modelBuilder.ApplyConfiguration(new TenantConfiguration());
        // modelBuilder.ApplyConfiguration(new UserConfiguration());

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
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // Aquí puedes agregar auditoría antes de guardar
            UpdateAuditFields();

            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            // LOGGING DETALLADO DEL ERROR
            _logger?.LogError(ex, "Error al guardar cambios en la base de datos");

            // Capturar información detallada
            if (ex.InnerException != null)
            {
                _logger?.LogError(ex.InnerException, "Inner exception: {Message}", ex.InnerException.Message);
            }

            // Información de las entidades que fallaron
            if (ex.Entries != null && ex.Entries.Any())
            {
                foreach (var entry in ex.Entries)
                {
                    _logger?.LogError(
                        "Entidad que falló: {EntityType}, Estado: {State}, Valores: {Values}",
                        entry.Entity.GetType().Name,
                        entry.State,
                        string.Join(", ", entry.CurrentValues.Properties
                            .Select(p => $"{p.Name}={entry.CurrentValues[p]} (MaxLength: {p.GetMaxLength()})")));
                }
            }

            throw;
        }
    }

    private void UpdateAuditFields()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            if (entry.Entity is BaseEntity entity)
            {
                if (entry.State == EntityState.Added)
                {
                    entity.CreatedAt = DateTime.UtcNow;
                    // entity.CreatedBy = _currentUserService.UserId;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entity.UpdatedAt = DateTime.UtcNow;
                    // entity.UpdatedBy = _currentUserService.UserId;
                }
            }
        }
    }
}
