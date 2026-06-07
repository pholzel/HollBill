using System.Net;
using FluentAssertions;
using HolBill.IntegrationTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using HolBill.Infrastructure.Data.Context;
using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using Xunit;

namespace HolBill.IntegrationTests.Controllers;

public class ReportesControllerTests : IntegrationTestBase
{
    public ReportesControllerTests(CustomWebApplicationFactory<Program> factory) 
        : base(factory) { }

    #region GET /reportes/dashboard

    [Fact]
    public async Task GetDashboard_ReturnsOk_WithEmptyData()
    {
        // Act
        var response = await GetAsync<DashboardDto>("/api/v1/reportes/dashboard");

        // Assert
        response.Should().NotBeNull();
        response!.MesActual.Should().NotBeNull();
        response.PendientesEnvio.Should().Be(0);
        response.UltimasFacturas.Should().BeEmpty();
        response.LimitesPlan.Should().NotBeNull();
    }

    [Fact]
    public async Task GetDashboard_ReturnsCorrectData_WhenComprobantesExist()
    {
        // Arrange
        await SeedComprobante("FC", 1, EstadoComprobante.EMITIDA, 10000);
        await SeedComprobante("FC", 2, EstadoComprobante.EMITIDA, 15000);
        await SeedComprobante("FC", 3, EstadoComprobante.ENVIADA, 20000);

        // Act
        var response = await GetAsync<DashboardDto>("/api/v1/reportes/dashboard");

        // Assert
        response.Should().NotBeNull();
        response!.MesActual.CantidadFacturas.Should().Be(3);
        response.MesActual.TotalFacturado.Should().Be(45000);
        response.PendientesEnvio.Should().Be(2); // 2 EMITIDA
        response.UltimasFacturas.Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public async Task GetDashboard_ReturnsLimitesPlan()
    {
        // Arrange
        await SeedClientes(5);
        await SeedProductos(3);

        // Act
        var response = await GetAsync<DashboardDto>("/api/v1/reportes/dashboard");

        // Assert
        response.Should().NotBeNull();
        response!.LimitesPlan.Should().NotBeNull();
        response.LimitesPlan.ClientesUsados.Should().Be(5);
        response.LimitesPlan.ProductosUsados.Should().Be(3);
        response.LimitesPlan.ClientesMax.Should().BeGreaterThan(0);
        response.LimitesPlan.ProductosMax.Should().BeGreaterThan(0);
    }

    #endregion

    #region GET /reportes/facturacion-mensual

    [Fact]
    public async Task GetFacturacionMensual_ReturnsOk_ForCurrentYear()
    {
        // Act
        var response = await GetAsync<FacturacionMensualDto>("/api/v1/reportes/facturacion-mensual");

        // Assert
        response.Should().NotBeNull();
        response!.Anio.Should().Be(DateTime.Today.Year);
        response.Meses.Should().HaveCount(12);
        response.TotalAnual.Should().NotBeNull();
    }

    [Fact]
    public async Task GetFacturacionMensual_ReturnsOk_ForSpecificYear()
    {
        // Arrange
        var year = DateTime.Today.Year - 1;

        // Act
        var response = await GetAsync<FacturacionMensualDto>($"/api/v1/reportes/facturacion-mensual?anio={year}");

        // Assert
        response.Should().NotBeNull();
        response!.Anio.Should().Be(year);
        response.Meses.Should().HaveCount(12);
    }

    [Fact]
    public async Task GetFacturacionMensual_ReturnsCorrectTotals_WhenComprobantesExist()
    {
        // Arrange
        await SeedComprobante("FC", 1, EstadoComprobante.EMITIDA, 10000, DateTime.Today);
        await SeedComprobante("FC", 2, EstadoComprobante.EMITIDA, 20000, DateTime.Today);

        // Act
        var response = await GetAsync<FacturacionMensualDto>("/api/v1/reportes/facturacion-mensual");

        // Assert
        response.Should().NotBeNull();
        var currentMonth = response!.Meses.FirstOrDefault(m => m.Mes == DateTime.Today.Month);

        currentMonth.Should().NotBeNull();
        currentMonth!.CantidadFacturas.Should().Be(2);
        currentMonth.TotalFacturado.Should().Be(30000);
        response.TotalAnual.TotalFacturado.Should().Be(30000);
    }

    #endregion

    #region Helpers

    private async Task SeedComprobante(string tipo, long numero, EstadoComprobante estado, decimal total, DateTime? fecha = null)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HolBillDbContext>();

        var comprobante = new Comprobante
        {
            Id = Guid.NewGuid(),
            TenantId = TestConstants.TenantId,
            PuntoVentaId = TestConstants.PuntoVentaId,
            TipoComprobante = Enum.Parse<TipoComprobante>(tipo),
            NumeroComprobante = numero,
            Fecha = fecha ?? DateTime.Today,
            ClienteTipoDoc = TipoDocumento.DNI,
            ClienteNumeroDoc = "12345678",
            ClienteRazonSocial = "Cliente Test",
            ClienteCondicionIva = CondicionIva.CF,
            MonedaId = TestConstants.MonedaArsId,
            TipoCambio = 1,
            Subtotal = total,
            TotalIva = 0,
            Total = total,
            CAE = "12345678901234",
            CAEVencimiento = DateOnly.FromDateTime(DateTime.Today.AddDays(10)),
            Estado = estado,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = TestConstants.UserId
        };

        context.Comprobantes.Add(comprobante);
        await context.SaveChangesAsync();
    }

    private async Task SeedClientes(int count)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HolBillDbContext>();

        for (int i = 0; i < count; i++)
        {
            var cliente = new Cliente
            {
                Id = Guid.NewGuid(),
                TenantId = TestConstants.TenantId,
                TipoDocumento = TipoDocumento.DNI,
                NumeroDocumento = (10000000 + i).ToString(),
                RazonSocial = $"Cliente {i}",
                CondicionIva = CondicionIva.CF,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = TestConstants.UserId
            };
            context.Clientes.Add(cliente);
        }

        await context.SaveChangesAsync();
    }

    private async Task SeedProductos(int count)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HolBillDbContext>();

        for (int i = 0; i < count; i++)
        {
            var producto = new Producto
            {
                Id = Guid.NewGuid(),
                TenantId = TestConstants.TenantId,
                Descripcion = $"Producto {i}",
                Tipo = TipoProducto.P,
                PrecioUnitario = 1000 + i * 100,
                MonedaId = TestConstants.MonedaArsId,
                UnidadMedida = UnidadMedida.UN,
                AlicuotaIva = 21,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = TestConstants.UserId
            };
            context.Productos.Add(producto);
        }

        await context.SaveChangesAsync();
    }

    #endregion

    #region DTOs

    private record DashboardDto(
        MesActualDto MesActual,
        int PendientesEnvio,
        List<FacturaResumenDto> UltimasFacturas,
        LimitesPlanDto LimitesPlan
    );

    private record MesActualDto(
        string Mes,
        int CantidadFacturas,
        decimal TotalFacturado
    );

    private record FacturaResumenDto(
        Guid Id,
        DateTime Fecha,
        string ClienteRazonSocial,
        decimal Total,
        string Estado
    );

    private record LimitesPlanDto(
        int ClientesUsados,
        int ClientesMax,
        int ProductosUsados,
        int ProductosMax,
        int FacturasUsadas,
        int FacturasMax
    );

    private record FacturacionMensualDto(
        int Anio,
        List<MesDetalleDto> Meses,
        TotalAnualDto TotalAnual
    );

    private record MesDetalleDto(
        int Mes,
        string NombreMes,
        int CantidadFacturas,
        decimal TotalFacturado
    );

    private record TotalAnualDto(
        int CantidadFacturas,
        decimal TotalFacturado
    );

    #endregion
}
