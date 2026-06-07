using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using HolBill.IntegrationTests.Infrastructure;
using HolBill.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HolBill.IntegrationTests.Controllers;

public class PuntoVentaControllerTests : IntegrationTestBase
{
    public PuntoVentaControllerTests(CustomWebApplicationFactory<Program> factory) : base(factory) { }

    #region DTOs

    private record PuntoVentaDto(
        Guid Id,
        int Numero,
        string? Nombre,
        string? Domicilio,
        bool IsDefault,
        bool IsActive
    );

    private record CreatePuntoVentaRequest(
        int Numero,
        string? Nombre,
        string? Domicilio,
        bool IsDefault
    );

    private record UpdatePuntoVentaRequest(
        string? Nombre,
        string? Domicilio,
        bool IsDefault
    );

    private record PaginatedResponse<T>(
        IEnumerable<T> Data,
        PaginationInfo Pagination
    );

    private record PaginationInfo(
        int Page,
        int PageSize,
        int TotalPages,
        int TotalCount
    );

    #endregion

    #region Helpers

    private async Task<PuntoVenta> SeedPuntoVenta(int numero, string? nombre = null, bool isDefault = false)
    {
        await using var context = GetDbContext();
        var tenant = await context.Tenants.FirstAsync();
        
        var puntoVenta = new PuntoVenta
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            Numero = numero,
            Nombre = nombre ?? $"Punto de Venta {numero}",
            Domicilio = "Av. Test 123",
            IsDefault = isDefault,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        
        context.PuntosVenta.Add(puntoVenta);
        await context.SaveChangesAsync();
        return puntoVenta;
    }

    #endregion

    #region GET /v1/puntos-venta

    [Fact]
    public async Task GetPuntosVenta_ReturnsOk_WithDefaultPuntoVenta()
    {
        // Arrange - Default punto de venta seeded in factory

        // Act
        var response = await Client.GetAsync("/api/v1/puntos-venta");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<PuntoVentaDto>>();
        result.Should().NotBeNull();
        result!.Data.Should().NotBeEmpty();
        result.Data.Should().Contain(pv => pv.IsDefault);
    }

    [Fact]
    public async Task GetPuntosVenta_ReturnsOk_WithMultiplePuntosVenta()
    {
        // Arrange
        await SeedPuntoVenta(2, "Sucursal Norte");
        await SeedPuntoVenta(3, "Sucursal Sur");

        // Act
        var response = await Client.GetAsync("/api/v1/puntos-venta");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<PuntoVentaDto>>();
        result.Should().NotBeNull();
        result!.Data.Count().Should().BeGreaterOrEqualTo(3); // Default + 2 seeded
    }

    [Fact]
    public async Task GetPuntosVenta_ReturnsOk_FilteredByIsActive()
    {
        // Arrange
        var puntoVenta = await SeedPuntoVenta(5, "Inactivo");
        await using var context = GetDbContext();
        var pv = await context.PuntosVenta.FindAsync(puntoVenta.Id);
        pv!.IsActive = false;
        await context.SaveChangesAsync();

        // Act
        var response = await Client.GetAsync("/api/v1/puntos-venta?isActive=true");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<PuntoVentaDto>>();
        result.Should().NotBeNull();
        result!.Data.Should().NotContain(pv => pv.Numero == 5);
    }

    #endregion

    #region GET /v1/puntos-venta/{id}

    [Fact]
    public async Task GetPuntoVenta_ReturnsOk_WhenExists()
    {
        // Arrange
        var puntoVenta = await SeedPuntoVenta(10, "Test PV");

        // Act
        var response = await Client.GetAsync($"/api/v1/puntos-venta/{puntoVenta.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PuntoVentaDto>();
        result.Should().NotBeNull();
        result!.Numero.Should().Be(10);
        result.Nombre.Should().Be("Test PV");
    }

    [Fact]
    public async Task GetPuntoVenta_ReturnsNotFound_WhenDoesNotExist()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/v1/puntos-venta/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region POST /v1/puntos-venta

    [Fact]
    public async Task CreatePuntoVenta_ReturnsCreated_WithValidData()
    {
        // Arrange
        var request = new CreatePuntoVentaRequest(
            Numero: 99,
            Nombre: "Nueva Sucursal",
            Domicilio: "Calle Nueva 456",
            IsDefault: false
        );

        // Act
        var response = await Client.PostAsJsonAsync("/api/v1/puntos-venta", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<PuntoVentaDto>();
        result.Should().NotBeNull();
        result!.Numero.Should().Be(99);
        result.Nombre.Should().Be("Nueva Sucursal");
    }

    [Fact]
    public async Task CreatePuntoVenta_ReturnsBadRequest_WhenNumeroZero()
    {
        // Arrange
        var request = new CreatePuntoVentaRequest(
            Numero: 0,
            Nombre: "Test",
            Domicilio: null,
            IsDefault: false
        );

        // Act
        var response = await Client.PostAsJsonAsync("/api/v1/puntos-venta", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreatePuntoVenta_ReturnsBadRequest_WhenNumeroNegative()
    {
        // Arrange
        var request = new CreatePuntoVentaRequest(
            Numero: -1,
            Nombre: "Test",
            Domicilio: null,
            IsDefault: false
        );

        // Act
        var response = await Client.PostAsJsonAsync("/api/v1/puntos-venta", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreatePuntoVenta_ReturnsConflict_WhenNumeroDuplicate()
    {
        // Arrange
        await SeedPuntoVenta(50, "Existente");
        
        var request = new CreatePuntoVentaRequest(
            Numero: 50, // Duplicate
            Nombre: "Nuevo con número duplicado",
            Domicilio: null,
            IsDefault: false
        );

        // Act
        var response = await Client.PostAsJsonAsync("/api/v1/puntos-venta", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CreatePuntoVenta_SetsAsDefault_WhenIsDefaultTrue()
    {
        // Arrange
        var request = new CreatePuntoVentaRequest(
            Numero: 88,
            Nombre: "Nuevo Default",
            Domicilio: null,
            IsDefault: true
        );

        // Act
        var response = await Client.PostAsJsonAsync("/api/v1/puntos-venta", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<PuntoVentaDto>();
        result!.IsDefault.Should().BeTrue();
    }

    #endregion

    #region PUT /v1/puntos-venta/{id}

    [Fact]
    public async Task UpdatePuntoVenta_ReturnsOk_WithValidData()
    {
        // Arrange
        var puntoVenta = await SeedPuntoVenta(20, "Original");
        var request = new UpdatePuntoVentaRequest(
            Nombre: "Modificado",
            Domicilio: "Nueva Dirección",
            IsDefault: false
        );

        // Act
        var response = await Client.PutAsJsonAsync($"/api/v1/puntos-venta/{puntoVenta.Id}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PuntoVentaDto>();
        result.Should().NotBeNull();
        result!.Nombre.Should().Be("Modificado");
        result.Domicilio.Should().Be("Nueva Dirección");
    }

    [Fact]
    public async Task UpdatePuntoVenta_ReturnsNotFound_WhenDoesNotExist()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var request = new UpdatePuntoVentaRequest(
            Nombre: "Test",
            Domicilio: null,
            IsDefault: false
        );

        // Act
        var response = await Client.PutAsJsonAsync($"/api/v1/puntos-venta/{nonExistentId}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdatePuntoVenta_DoesNotChangeNumero()
    {
        // Arrange
        var puntoVenta = await SeedPuntoVenta(25, "Original");
        var request = new UpdatePuntoVentaRequest(
            Nombre: "Modificado",
            Domicilio: null,
            IsDefault: false
        );

        // Act
        var response = await Client.PutAsJsonAsync($"/api/v1/puntos-venta/{puntoVenta.Id}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PuntoVentaDto>();
        result!.Numero.Should().Be(25); // Numero should remain unchanged
    }

    #endregion

    #region PATCH /v1/puntos-venta/{id}/toggle-active

    [Fact]
    public async Task ToggleActive_ReturnsOk_WhenExists()
    {
        // Arrange
        var puntoVenta = await SeedPuntoVenta(30, "Para Toggle");
        // Initially active

        // Act
        var response = await Client.PatchAsync($"/api/v1/puntos-venta/{puntoVenta.Id}/toggle-active", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PuntoVentaDto>();
        result!.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task ToggleActive_ReturnsNotFound_WhenDoesNotExist()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.PatchAsync($"/api/v1/puntos-venta/{nonExistentId}/toggle-active", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region DELETE /v1/puntos-venta/{id}

    [Fact]
    public async Task DeletePuntoVenta_ReturnsNoContent_WhenNoComprobantes()
    {
        // Arrange
        var puntoVenta = await SeedPuntoVenta(40, "Para Eliminar");

        // Act
        var response = await Client.DeleteAsync($"/api/v1/puntos-venta/{puntoVenta.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task DeletePuntoVenta_ReturnsNotFound_WhenDoesNotExist()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/v1/puntos-venta/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion
}
