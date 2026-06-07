using HolBill.Domain.Entities;
using HolBill.Domain.Enums;

namespace HolBill.UnitTests.Helpers;

public static class TestDataHelper
{
    public static readonly Guid TestTenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid TestUserId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid TestPlanId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public static PlanLimit CreateFreePlan()
    {
        return new PlanLimit
        {
            Id = TestPlanId,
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
    }

    public static PlanLimit CreateProPlan()
    {
        return new PlanLimit
        {
            Id = Guid.NewGuid(),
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
    }

    public static Tenant CreateTestTenant(PlanLimit? plan = null)
    {
        var tenant = new Tenant
        {
            Id = TestTenantId,
            PlanId = plan?.Id ?? TestPlanId,
            Plan = plan ?? CreateFreePlan(),
            Cuit = "20123456789",
            RazonSocial = "Test Tenant SRL",
            CondicionIva = CondicionIva.RI,
            Domicilio = "Av. Test 123",
            Localidad = "CABA",
            Provincia = "Buenos Aires",
            CodigoPostal = "1000",
            Email = "test@tenant.com",
            FechaInicioActividades = new DateOnly(2020, 1, 1),
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };

        return tenant;
    }

    public static User CreateTestUser(Tenant? tenant = null)
    {
        return new User
        {
            Id = TestUserId,
            TenantId = tenant?.Id ?? TestTenantId,
            Tenant = tenant ?? CreateTestTenant(),
            Email = "usuario@test.com",
            PasswordHash = "hashedpassword",
            Nombre = "Usuario Test",
            Rol = RolUsuario.OWNER,
            EmailVerificado = true,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static Cliente CreateTestCliente(Guid? tenantId = null)
    {
        return new Cliente
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId ?? TestTenantId,
            TipoDocumento = TipoDocumento.CUIT,
            NumeroDocumento = "30987654321",
            RazonSocial = "Cliente Test SA",
            CondicionIva = CondicionIva.RI,
            Domicilio = "Calle Cliente 456",
            Localidad = "CABA",
            Provincia = "Buenos Aires",
            CodigoPostal = "1001",
            Email = "cliente@test.com",
            Telefono = "11-1234-5678",
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static Producto CreateTestProducto(Guid? tenantId = null, Guid? monedaId = null)
    {
        return new Producto
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId ?? TestTenantId,
            Codigo = "PROD-001",
            Descripcion = "Producto de prueba",
            Tipo = TipoProducto.P,
            PrecioUnitario = 1000.00m,
            MonedaId = monedaId ?? Guid.NewGuid(),
            UnidadMedida = UnidadMedida.UN,
            AlicuotaIva = 21.00m,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static Moneda CreateMonedaARS()
    {
        return new Moneda
        {
            Id = Guid.NewGuid(),
            Codigo = "ARS",
            Nombre = "Peso Argentino",
            Simbolo = "$",
            DecimalesStr = 2,
            IsDefault = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static PuntoVenta CreateTestPuntoVenta(Guid? tenantId = null)
    {
        return new PuntoVenta
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId ?? TestTenantId,
            Numero = 1,
            Nombre = "Casa Central",
            Domicilio = "Av. Principal 100",
            IsDefault = true,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static List<Cliente> CreateClientesList(int count, Guid? tenantId = null)
    {
        var clientes = new List<Cliente>();
        for (int i = 0; i < count; i++)
        {
            var cliente = CreateTestCliente(tenantId);
            cliente.NumeroDocumento = $"3012345678{i:D1}";
            cliente.RazonSocial = $"Cliente {i + 1} SA";
            clientes.Add(cliente);
        }
        return clientes;
    }

    public static List<Producto> CreateProductosList(int count, Guid? tenantId = null)
    {
        var productos = new List<Producto>();
        for (int i = 0; i < count; i++)
        {
            var producto = CreateTestProducto(tenantId);
            producto.Codigo = $"PROD-{i + 1:D3}";
            producto.Descripcion = $"Producto {i + 1}";
            productos.Add(producto);
        }
        return productos;
    }

    public static PlanLimit CreatePlanLimit(
        int? maxPuntosVenta = null,
        int? maxClientes = null,
        int? maxProductos = null,
        int? maxFacturasMes = null,
        int? maxUsuarios = null,
        bool? permiteDescuentos = null)
    {
        return new PlanLimit
        {
            Id = Guid.NewGuid(),
            Nombre = "Plan Personalizado",
            Codigo = "CUSTOM",
            MaxClientes = maxClientes ?? 100,
            MaxProductos = maxProductos ?? 200,
            MaxFacturasMes = maxFacturasMes ?? 100,
            MaxPuntosVenta = maxPuntosVenta ?? 3,
            MaxUsuarios = maxUsuarios ?? 3,
            PermiteDescuentos = permiteDescuentos ?? true,
            PermiteRemitos = true,
            PermiteImportacion = true,
            Precio = 0,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }
}
