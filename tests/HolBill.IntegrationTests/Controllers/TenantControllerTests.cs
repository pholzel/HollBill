using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using HolBill.IntegrationTests.Infrastructure;
using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HolBill.IntegrationTests.Controllers;

public class TenantControllerTests : IntegrationTestBase
{
    public TenantControllerTests(CustomWebApplicationFactory<Program> factory) : base(factory) { }

    #region DTOs

    private record TenantDto(
        Guid Id,
        string Cuit,
        string RazonSocial,
        string? NombreFantasia,
        string CondicionIva,
        string Domicilio,
        string? Localidad,
        string? Provincia,
        string? CodigoPostal,
        string? Email,
        string? Telefono,
        DateTime FechaInicioActividades,
        string? Logo,
        PlanDto Plan
    );

    private record PlanDto(
        string Codigo,
        string Nombre,
        int MaxClientes,
        int MaxProductos,
        int MaxFacturasMes,
        int MaxPuntosVenta,
        int MaxUsuarios
    );

    private record UpdateTenantRequest(
        string RazonSocial,
        string? NombreFantasia,
        string Domicilio,
        string? Localidad,
        string? Provincia,
        string? CodigoPostal,
        string? Email,
        string? Telefono,
        DateTime FechaInicioActividades
    );

    #endregion

    #region GET /v1/tenant

    [Fact]
    public async Task GetTenant_ReturnsOk_WithTenantData()
    {
        // Arrange - Tenant already seeded in factory

        // Act
        var response = await Client.GetAsync("/api/v1/tenant");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tenant = await response.Content.ReadFromJsonAsync<TenantDto>();
        tenant.Should().NotBeNull();
        tenant!.Cuit.Should().NotBeEmpty();
        tenant.RazonSocial.Should().NotBeEmpty();
        tenant.CondicionIva.Should().NotBeEmpty();
        tenant.Plan.Should().NotBeNull();
    }

    [Fact]
    public async Task GetTenant_ReturnsOk_WithPlanDetails()
    {
        // Arrange - Tenant with plan already seeded

        // Act
        var response = await Client.GetAsync("/api/v1/tenant");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tenant = await response.Content.ReadFromJsonAsync<TenantDto>();
        tenant.Should().NotBeNull();
        tenant!.Plan.Should().NotBeNull();
        tenant.Plan.Codigo.Should().NotBeEmpty();
        tenant.Plan.MaxClientes.Should().BeGreaterThan(0);
        tenant.Plan.MaxProductos.Should().BeGreaterThan(0);
        tenant.Plan.MaxFacturasMes.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetTenant_ReturnsUnauthorized_WhenNoToken()
    {
        // Arrange
        var client = Factory.CreateClient();
        // No authorization header

        // Act
        var response = await client.GetAsync("/api/v1/tenant");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion

    #region PUT /v1/tenant

    [Fact]
    public async Task UpdateTenant_ReturnsOk_WithValidData()
    {
        // Arrange
        var request = new UpdateTenantRequest(
            RazonSocial: "Nueva Razón Social",
            NombreFantasia: "Mi Empresa",
            Domicilio: "Av. Nueva 5678",
            Localidad: "Buenos Aires",
            Provincia: "Buenos Aires",
            CodigoPostal: "1234",
            Email: "nuevo@empresa.com",
            Telefono: "11-9999-8888",
            FechaInicioActividades: new DateTime(2020, 1, 1)
        );

        // Act
        var response = await Client.PutAsJsonAsync("/api/v1/tenant", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tenant = await response.Content.ReadFromJsonAsync<TenantDto>();
        tenant.Should().NotBeNull();
        tenant!.RazonSocial.Should().Be("Nueva Razón Social");
        tenant.NombreFantasia.Should().Be("Mi Empresa");
        tenant.Domicilio.Should().Be("Av. Nueva 5678");
        tenant.Email.Should().Be("nuevo@empresa.com");
    }

    [Fact]
    public async Task UpdateTenant_ReturnsBadRequest_WhenRazonSocialEmpty()
    {
        // Arrange
        var request = new UpdateTenantRequest(
            RazonSocial: "",
            NombreFantasia: null,
            Domicilio: "Av. Siempreviva 742",
            Localidad: null,
            Provincia: null,
            CodigoPostal: null,
            Email: null,
            Telefono: null,
            FechaInicioActividades: DateTime.Now
        );

        // Act
        var response = await Client.PutAsJsonAsync("/api/v1/tenant", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateTenant_ReturnsBadRequest_WhenDomicilioEmpty()
    {
        // Arrange
        var request = new UpdateTenantRequest(
            RazonSocial: "Empresa Test",
            NombreFantasia: null,
            Domicilio: "",
            Localidad: null,
            Provincia: null,
            CodigoPostal: null,
            Email: null,
            Telefono: null,
            FechaInicioActividades: DateTime.Now
        );

        // Act
        var response = await Client.PutAsJsonAsync("/api/v1/tenant", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateTenant_ReturnsBadRequest_WhenEmailInvalid()
    {
        // Arrange
        var request = new UpdateTenantRequest(
            RazonSocial: "Empresa Test",
            NombreFantasia: null,
            Domicilio: "Av. Siempreviva 742",
            Localidad: null,
            Provincia: null,
            CodigoPostal: null,
            Email: "email-invalido",
            Telefono: null,
            FechaInicioActividades: DateTime.Now
        );

        // Act
        var response = await Client.PutAsJsonAsync("/api/v1/tenant", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateTenant_DoesNotChangeCuit()
    {
        // Arrange
        var getResponse = await Client.GetAsync("/api/v1/tenant");
        var originalTenant = await getResponse.Content.ReadFromJsonAsync<TenantDto>();
        var originalCuit = originalTenant!.Cuit;

        var request = new UpdateTenantRequest(
            RazonSocial: "Razón Social Modificada",
            NombreFantasia: null,
            Domicilio: "Dirección Modificada",
            Localidad: null,
            Provincia: null,
            CodigoPostal: null,
            Email: null,
            Telefono: null,
            FechaInicioActividades: DateTime.Now
        );

        // Act
        var response = await Client.PutAsJsonAsync("/api/v1/tenant", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tenant = await response.Content.ReadFromJsonAsync<TenantDto>();
        tenant!.Cuit.Should().Be(originalCuit); // CUIT should remain unchanged
    }

    [Fact]
    public async Task UpdateTenant_DoesNotChangeCondicionIva()
    {
        // Arrange
        var getResponse = await Client.GetAsync("/api/v1/tenant");
        var originalTenant = await getResponse.Content.ReadFromJsonAsync<TenantDto>();
        var originalCondicion = originalTenant!.CondicionIva;

        var request = new UpdateTenantRequest(
            RazonSocial: "Razón Social Modificada",
            NombreFantasia: null,
            Domicilio: "Dirección Modificada",
            Localidad: null,
            Provincia: null,
            CodigoPostal: null,
            Email: null,
            Telefono: null,
            FechaInicioActividades: DateTime.Now
        );

        // Act
        var response = await Client.PutAsJsonAsync("/api/v1/tenant", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tenant = await response.Content.ReadFromJsonAsync<TenantDto>();
        tenant!.CondicionIva.Should().Be(originalCondicion); // Condicion IVA should remain unchanged
    }

    #endregion
}
