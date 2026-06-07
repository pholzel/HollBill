using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using HolBill.Infrastructure.Data.Context;
using HolBill.Application.Interfaces;
using HolBill.Domain.Enums;

namespace HolBill.IntegrationTests.Infrastructure;

public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram>
    where TProgram : class
{
    private readonly string _databaseName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            // Remover el DbContext existente
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<HolBillDbContext>));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Remover la implementación existente de HolBillDbContext
            services.RemoveAll<HolBillDbContext>();

            // Agregar DbContext con InMemory database
            services.AddDbContext<HolBillDbContext>((container, options) =>
            {
                var currentUserService = container.GetService<ICurrentUserService>();
                options.UseInMemoryDatabase(_databaseName)
                    .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning));
            });

            // Deshabilitar autorización en tests - permite todos los requests
            services.AddSingleton<IAuthorizationHandler, AllowAnonymousHandler>();

            // Reemplazar ICurrentUserService con una versión de test
            services.RemoveAll<ICurrentUserService>();
            services.AddScoped<ICurrentUserService, TestCurrentUserService>();

            // Asegurar que la base de datos se cree
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var scopedServices = scope.ServiceProvider;
            var db = scopedServices.GetRequiredService<HolBillDbContext>();
            db.Database.EnsureCreated();

            // Seed data inicial
            SeedTestData(db);
        });

        builder.UseEnvironment("Testing");
    }

    private static void SeedTestData(HolBillDbContext context)
    {
        // Verificar si ya existen datos de test
        if (context.PlanLimits.Any(p => p.Id == TestConstants.PlanGratuitoId))
            return; // Ya se hizo seed

        // Instanciar PasswordHasher para hashear el password de test
        var passwordHasher = new HolBill.Infrastructure.Identity.PasswordHasher();

        // Plan gratuito
        var planGratuito = new HolBill.Domain.Entities.PlanLimit
        {
            Id = TestConstants.PlanGratuitoId,
            Nombre = "Gratuito",
            Codigo = "FREE",
            MaxClientes = 30,
            MaxProductos = 50,
            MaxFacturasMes = 30,
            MaxPuntosVenta = 1,
            MaxUsuarios = 1,
            PermiteDescuentos = false,
            PermiteRemitos = true,
            PermiteImportacion = true,
            Precio = 0,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var planProfesional = new HolBill.Domain.Entities.PlanLimit
        {
            Id = TestConstants.PlanProfesionalId,
            Nombre = "Profesional",
            Codigo = "PRO",
            MaxClientes = 500,
            MaxProductos = 1000,
            MaxFacturasMes = 500,
            MaxPuntosVenta = 5,
            MaxUsuarios = 5,
            PermiteDescuentos = true,
            PermiteRemitos = true,
            PermiteImportacion = true,
            Precio = 4999,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.PlanLimits.AddRange(planGratuito, planProfesional);

        // Moneda ARS
        var monedaArs = new HolBill.Domain.Entities.Moneda
        {
            Id = TestConstants.MonedaArsId,
            Codigo = "ARS",
            Nombre = "Peso Argentino",
            Simbolo = "$",
            DecimalesStr = 2,
            IsDefault = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Monedas.Add(monedaArs);

        // Tenant de test
        var tenant = new HolBill.Domain.Entities.Tenant
        {
            Id = TestConstants.TenantId,
            PlanId = planGratuito.Id,
            Cuit = "20123456789",
            RazonSocial = "Test Company SRL",
            CondicionIva = CondicionIva.RI,
            Domicilio = "Av. Test 123",
            Email = "test@example.com",
            FechaInicioActividades = new DateOnly(2020, 1, 1),
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };

        context.Tenants.Add(tenant);

        // Usuario de test con password "Test123!"
        var user = new HolBill.Domain.Entities.User
        {
            Id = TestConstants.UserId,
            TenantId = tenant.Id,
            Email = "test@example.com",
            PasswordHash = passwordHasher.Hash("Test123!"), // Hash del password "Test123!"
            Nombre = "Usuario Test",
            Rol = RolUsuario.OWNER,
            EmailVerificado = true,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);

        // Punto de venta
        var puntoVenta = new HolBill.Domain.Entities.PuntoVenta
        {
            Id = TestConstants.PuntoVentaId,
            TenantId = tenant.Id,
            Numero = 1,
            Nombre = "Punto de Venta Principal",
            IsDefault = true,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = user.Id
        };

        context.PuntosVenta.Add(puntoVenta);

        // Producto de prueba
        var producto = new HolBill.Domain.Entities.Producto
        {
            Id = TestConstants.ProductoId,
            TenantId = tenant.Id,
            Codigo = "PROD-001",
            Descripcion = "Producto de Prueba",
            Tipo = HolBill.Domain.Enums.TipoProducto.P,
            PrecioUnitario = 100.00m,
            MonedaId = monedaArs.Id,
            UnidadMedida = HolBill.Domain.Enums.UnidadMedida.UN,
            AlicuotaIva = 21.00m,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = user.Id
        };

        context.Productos.Add(producto);

        // Cliente de prueba
        var cliente = new HolBill.Domain.Entities.Cliente
        {
            Id = TestConstants.ClienteId,
            TenantId = tenant.Id,
            TipoDocumento = HolBill.Domain.Enums.TipoDocumento.CUIT,
            NumeroDocumento = "20123456780",
            RazonSocial = "Cliente de Prueba SA",
            CondicionIva = CondicionIva.RI,
            Domicilio = "Av. Prueba 123",
            Email = "cliente@test.com",
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = user.Id
        };

        context.Clientes.Add(cliente);

        context.SaveChanges();
    }
}

public class TestCurrentUserService : ICurrentUserService
{
    public Guid UserId => TestConstants.UserId;
    public Guid TenantId => TestConstants.TenantId;
    public string Email => "test@test.com";
    public string Rol => "OWNER";
    public bool IsAuthenticated => true;
}

public static class TestConstants
{
    public static readonly Guid TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid UserId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid PlanGratuitoId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid PlanProfesionalId = Guid.Parse("44444444-4444-4444-4444-444444444444");
    public static readonly Guid MonedaArsId = Guid.Parse("55555555-5555-5555-5555-555555555555");
    public static readonly Guid PuntoVentaId = Guid.Parse("66666666-6666-6666-6666-666666666666");
    public static readonly Guid ProductoId = Guid.Parse("77777777-7777-7777-7777-777777777777");
    public static readonly Guid ClienteId = Guid.Parse("88888888-8888-8888-8888-888888888888");
}

/// <summary>
/// Handler de autorización que permite todos los requests en tests
/// </summary>
public class AllowAnonymousHandler : IAuthorizationHandler
{
    public Task HandleAsync(AuthorizationHandlerContext context)
    {
        foreach (var requirement in context.PendingRequirements.ToList())
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
