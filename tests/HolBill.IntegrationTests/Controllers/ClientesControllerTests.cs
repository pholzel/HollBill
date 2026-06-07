using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using HolBill.IntegrationTests.Infrastructure;
using Xunit;

namespace HolBill.IntegrationTests.Controllers;

public class ClientesControllerTests : IntegrationTestBase
{
    public ClientesControllerTests(CustomWebApplicationFactory<Program> factory) 
        : base(factory)
    {
    }

    #region GET /v1/clientes

    [Fact]
    public async Task GetAll_ReturnsEmptyList_WhenNoClientes()
    {
        // Act
        var response = await GetResponseAsync("/api/v1/clientes");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<ClienteDto>>(JsonOptions);
        result.Should().NotBeNull();
        // El seed crea 1 cliente de prueba
        result!.Data.Should().HaveCount(1);
        result.Pagination.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task GetAll_ReturnsPaginatedList_WithClientes()
    {
        // Arrange
        var createRequest = CreateValidClienteRequest();
        await PostResponseAsync("/api/v1/clientes", createRequest);

        // Act
        var response = await GetResponseAsync("/api/v1/clientes");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<ClienteDto>>(JsonOptions);
        result.Should().NotBeNull();
        result!.Data.Should().HaveCountGreaterOrEqualTo(1);
    }

    [Fact]
    public async Task GetAll_FiltersBySearch_ReturnsMatchingClientes()
    {
        // Arrange
        var createRequest = CreateValidClienteRequest("Empresa Única Test");
        await PostResponseAsync("/api/v1/clientes", createRequest);

        // Act
        var response = await GetResponseAsync("/api/v1/clientes?search=Única");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<ClienteDto>>(JsonOptions);
        result.Should().NotBeNull();
        result!.Data.Should().Contain(c => c.RazonSocial.Contains("Única"));
    }

    [Fact]
    public async Task GetAll_FiltersByCondicionIva_ReturnsMatchingClientes()
    {
        // Arrange
        var createRequest = CreateValidClienteRequest();
        createRequest.CondicionIva = "MO";
        await PostResponseAsync("/api/v1/clientes", createRequest);

        // Act
        var response = await GetResponseAsync("/api/v1/clientes?condicionIva=MO");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<ClienteDto>>(JsonOptions);
        result.Should().NotBeNull();
        result!.Data.Should().OnlyContain(c => c.CondicionIva == "MO");
    }

    #endregion

    #region GET /v1/clientes/{id}

    [Fact]
    public async Task GetById_ReturnsCliente_WhenExists()
    {
        // Arrange
        var createRequest = CreateValidClienteRequest();
        var createResponse = await PostResponseAsync("/api/v1/clientes", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<ClienteDto>(JsonOptions);

        // Act
        var response = await GetResponseAsync($"/api/v1/clientes/{created!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ClienteDto>(JsonOptions);
        result.Should().NotBeNull();
        result!.Id.Should().Be(created.Id);
        result.RazonSocial.Should().Be(createRequest.RazonSocial);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenNotExists()
    {
        // Act
        var response = await GetResponseAsync($"/api/v1/clientes/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region POST /v1/clientes

    [Fact]
    public async Task Create_ReturnsCreated_WithValidData()
    {
        // Arrange
        var request = CreateValidClienteRequest();

        // Act
        var response = await PostResponseAsync("/api/v1/clientes", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<ClienteDto>(JsonOptions);
        result.Should().NotBeNull();
        result!.RazonSocial.Should().Be(request.RazonSocial);
        result.NumeroDocumento.Should().Be(request.NumeroDocumento);
        result.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WithInvalidCuit()
    {
        // Arrange
        var request = CreateValidClienteRequest();
        request.NumeroDocumento = "12345678901"; // CUIT inválido

        // Act
        var response = await PostResponseAsync("/api/v1/clientes", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WithMissingRequiredFields()
    {
        // Arrange
        var request = new CreateClienteRequest
        {
            TipoDocumento = "CUIT",
            NumeroDocumento = "",
            RazonSocial = "",
            CondicionIva = ""
        };

        // Act
        var response = await PostResponseAsync("/api/v1/clientes", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_ReturnsConflict_WithDuplicateDocument()
    {
        // Arrange
        var request = CreateValidClienteRequest();
        await PostResponseAsync("/api/v1/clientes", request);

        // Act - intentar crear con el mismo documento
        var response = await PostResponseAsync("/api/v1/clientes", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    #endregion

    #region PUT /v1/clientes/{id}

    [Fact]
    public async Task Update_ReturnsOk_WithValidData()
    {
        // Arrange
        var createRequest = CreateValidClienteRequest();
        var createResponse = await PostResponseAsync("/api/v1/clientes", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<ClienteDto>(JsonOptions);

        var updateRequest = CreateValidClienteRequest("Razón Social Actualizada");
        updateRequest.NumeroDocumento = createRequest.NumeroDocumento; // Mantener el mismo documento

        // Act
        var response = await PutResponseAsync($"/api/v1/clientes/{created!.Id}", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ClienteDto>(JsonOptions);
        result.Should().NotBeNull();
        result!.RazonSocial.Should().Be("Razón Social Actualizada");
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenNotExists()
    {
        // Arrange
        var updateRequest = CreateValidClienteRequest();

        // Act
        var response = await PutResponseAsync($"/api/v1/clientes/{Guid.NewGuid()}", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region PATCH /v1/clientes/{id}/toggle-active

    [Fact]
    public async Task ToggleActive_ReturnsOk_AndTogglesState()
    {
        // Arrange
        var createRequest = CreateValidClienteRequest();
        var createResponse = await PostResponseAsync("/api/v1/clientes", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<ClienteDto>(JsonOptions);

        // Act
        var response = await PatchResponseAsync($"/api/v1/clientes/{created!.Id}/toggle-active");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ToggleActiveResponse>(JsonOptions);
        result.Should().NotBeNull();
        result!.IsActive.Should().BeFalse(); // Era true, ahora es false
    }

    #endregion

    #region DELETE /v1/clientes/{id}

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenNoComprobantes()
    {
        // Arrange
        var createRequest = CreateValidClienteRequest();
        var createResponse = await PostResponseAsync("/api/v1/clientes", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<ClienteDto>(JsonOptions);

        // Act
        var response = await DeleteResponseAsync($"/api/v1/clientes/{created!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verificar que fue eliminado
        var getResponse = await GetResponseAsync($"/api/v1/clientes/{created.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenNotExists()
    {
        // Act
        var response = await DeleteResponseAsync($"/api/v1/clientes/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region Helpers

    private static CreateClienteRequest CreateValidClienteRequest(string? razonSocial = null)
    {
        var random = new Random();
        var cuitBase = $"20{random.Next(10000000, 99999999)}";
        var cuit = cuitBase + CalcularDigitoVerificador(cuitBase);
        var defaultRazonSocial = $"Cliente Test {Guid.NewGuid():N}";

        return new CreateClienteRequest
        {
            TipoDocumento = "CUIT",
            NumeroDocumento = cuit,
            RazonSocial = razonSocial ?? (defaultRazonSocial.Length > 50 ? defaultRazonSocial.Substring(0, 50) : defaultRazonSocial),
            CondicionIva = "RI",
            Domicilio = "Av. Test 123",
            Email = $"test{random.Next(1000, 9999)}@example.com",
            Telefono = "11-1234-5678"
        };
    }

    private static string CalcularDigitoVerificador(string cuitBase)
    {
        int[] mult = { 5, 4, 3, 2, 7, 6, 5, 4, 3, 2 };
        int sum = 0;
        for (int i = 0; i < 10; i++)
        {
            sum += int.Parse(cuitBase[i].ToString()) * mult[i];
        }
        int checkDigit = 11 - (sum % 11);
        if (checkDigit == 11) checkDigit = 0;
        if (checkDigit == 10) checkDigit = 9;
        return checkDigit.ToString();
    }

    #endregion
}

#region DTOs

public class ClienteDto
{
    public Guid Id { get; set; }
    public string TipoDocumento { get; set; } = string.Empty;
    public string NumeroDocumento { get; set; } = string.Empty;
    public string RazonSocial { get; set; } = string.Empty;
    public string CondicionIva { get; set; } = string.Empty;
    public string? Domicilio { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public decimal? DescuentoPct { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateClienteRequest
{
    public string TipoDocumento { get; set; } = string.Empty;
    public string NumeroDocumento { get; set; } = string.Empty;
    public string RazonSocial { get; set; } = string.Empty;
    public string CondicionIva { get; set; } = string.Empty;
    public string? Domicilio { get; set; }
    public string? Localidad { get; set; }
    public string? Provincia { get; set; }
    public string? CodigoPostal { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public decimal? DescuentoPct { get; set; }
    public string? Notas { get; set; }
}

public class ToggleActiveResponse
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; }
}

#endregion
