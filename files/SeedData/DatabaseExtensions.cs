// ============================================
// ARCHIVO: src/HolBill.Api/Extensions/DatabaseExtensions.cs
// CREAR NUEVO
// ============================================

using HolBill.Infrastructure.Data.Context;
using HolBill.Infrastructure.Data.Seed;
using Microsoft.EntityFrameworkCore;

namespace HolBill.Api.Extensions;

/// <summary>
/// Extensiones para configuración de base de datos.
/// </summary>
public static class DatabaseExtensions
{
    /// <summary>
    /// Ejecuta las migraciones pendientes y el seed de datos.
    /// </summary>
    public static async Task<IApplicationBuilder> MigrateDatabaseAsync(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<HolBillDbContext>>();

        try
        {
            logger.LogInformation("Aplicando migraciones pendientes...");

            var context = services.GetRequiredService<HolBillDbContext>();
            
            // Aplicar migraciones pendientes
            var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
            {
                logger.LogInformation("Encontradas {Count} migraciones pendientes", pendingMigrations.Count());
                await context.Database.MigrateAsync();
                logger.LogInformation("✓ Migraciones aplicadas exitosamente");
            }
            else
            {
                logger.LogInformation("No hay migraciones pendientes");
            }

            // Ejecutar seed de datos
            logger.LogInformation("Ejecutando seed de datos...");
            var seeder = new DataSeeder(context, services.GetRequiredService<ILogger<DataSeeder>>());
            await seeder.SeedAsync();
            logger.LogInformation("✓ Base de datos lista");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al migrar o poblar la base de datos");
            throw;
        }

        return app;
    }

    /// <summary>
    /// Solo ejecuta el seed de datos sin migrar.
    /// </summary>
    public static async Task<IApplicationBuilder> SeedDatabaseAsync(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<HolBillDbContext>>();

        try
        {
            logger.LogInformation("Ejecutando seed de datos...");
            
            var context = services.GetRequiredService<HolBillDbContext>();
            var seeder = new DataSeeder(context, services.GetRequiredService<ILogger<DataSeeder>>());
            
            await seeder.SeedAsync();
            
            logger.LogInformation("✓ Seed de datos completado");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al ejecutar seed de datos");
            throw;
        }

        return app;
    }
}
