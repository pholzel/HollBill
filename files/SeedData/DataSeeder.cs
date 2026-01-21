// ============================================
// ARCHIVO: src/HolBill.Infrastructure/Data/Seed/DataSeeder.cs
// CREAR NUEVO
// ============================================

using HolBill.Domain.Entities;
using HolBill.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HolBill.Infrastructure.Data.Seed;

/// <summary>
/// Clase para poblar datos iniciales en la base de datos.
/// </summary>
public class DataSeeder
{
    private readonly HolBillDbContext _context;
    private readonly ILogger<DataSeeder> _logger;

    public DataSeeder(HolBillDbContext context, ILogger<DataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Ejecuta el seed de todos los datos iniciales.
    /// </summary>
    public async Task SeedAsync()
    {
        try
        {
            _logger.LogInformation("Iniciando seed de datos...");

            await SeedMonedasAsync();
            await SeedPlanLimitsAsync();

            _logger.LogInformation("Seed de datos completado exitosamente");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error durante el seed de datos");
            throw;
        }
    }

    /// <summary>
    /// Poblar tabla de Monedas.
    /// </summary>
    private async Task SeedMonedasAsync()
    {
        if (await _context.Monedas.AnyAsync())
        {
            _logger.LogInformation("Las monedas ya están cargadas, saltando seed...");
            return;
        }

        _logger.LogInformation("Poblando tabla Monedas...");

        var monedas = new[]
        {
            new Moneda
            {
                Id = Guid.NewGuid(),
                Codigo = "ARS",
                Nombre = "Peso Argentino",
                Simbolo = "$",
                CodigoArca = "PES",
                DecimalesStr = 2,
                IsDefault = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Moneda
            {
                Id = Guid.NewGuid(),
                Codigo = "USD",
                Nombre = "Dólar Estadounidense",
                Simbolo = "US$",
                CodigoArca = "DOL",
                DecimalesStr = 2,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Moneda
            {
                Id = Guid.NewGuid(),
                Codigo = "EUR",
                Nombre = "Euro",
                Simbolo = "€",
                CodigoArca = "060", // Código AFIP para Euro
                DecimalesStr = 2,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Moneda
            {
                Id = Guid.NewGuid(),
                Codigo = "BRL",
                Nombre = "Real Brasileño",
                Simbolo = "R$",
                CodigoArca = "012", // Código AFIP para Real
                DecimalesStr = 2,
                IsDefault = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        await _context.Monedas.AddRangeAsync(monedas);
        await _context.SaveChangesAsync();

        _logger.LogInformation("✓ {Count} monedas insertadas", monedas.Length);
    }

    /// <summary>
    /// Poblar tabla de PlanLimits.
    /// </summary>
    private async Task SeedPlanLimitsAsync()
    {
        if (await _context.PlanLimits.AnyAsync())
        {
            _logger.LogInformation("Los planes ya están cargados, saltando seed...");
            return;
        }

        _logger.LogInformation("Poblando tabla PlanLimits...");

        var planes = new[]
        {
            // Plan Gratuito
            new PlanLimit
            {
                Id = Guid.NewGuid(),
                Nombre = "Gratuito",
                Codigo = "FREE",
                MaxClientes = 50,
                MaxProductos = 100,
                MaxFacturasMes = 20,
                MaxPuntosVenta = 1,
                MaxUsuarios = 1,
                PermiteDescuentos = false,
                PermiteRemitos = true,
                PermiteImportacion = false,
                Precio = 0,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            // Plan Profesional
            new PlanLimit
            {
                Id = Guid.NewGuid(),
                Nombre = "Profesional",
                Codigo = "PRO",
                MaxClientes = 500,
                MaxProductos = 1000,
                MaxFacturasMes = 500,
                MaxPuntosVenta = 5,
                MaxUsuarios = 3,
                PermiteDescuentos = true,
                PermiteRemitos = true,
                PermiteImportacion = true,
                Precio = 15000, // ARS
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            // Plan Enterprise
            new PlanLimit
            {
                Id = Guid.NewGuid(),
                Nombre = "Enterprise",
                Codigo = "ENTERPRISE",
                MaxClientes = 999999,
                MaxProductos = 999999,
                MaxFacturasMes = 999999,
                MaxPuntosVenta = 50,
                MaxUsuarios = 20,
                PermiteDescuentos = true,
                PermiteRemitos = true,
                PermiteImportacion = true,
                Precio = 50000, // ARS
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        await _context.PlanLimits.AddRangeAsync(planes);
        await _context.SaveChangesAsync();

        _logger.LogInformation("✓ {Count} planes insertados", planes.Length);
    }
}
