using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using HolBill.IntegrationTests.Infrastructure;
using Xunit;

namespace HolBill.IntegrationTests.Controllers;

public class ProductosControllerTests : IntegrationTestBase
{
    public ProductosControllerTests(CustomWebApplicationFactory<Program> factory) 
        : base(factory)
    {
    }

    #region GET /v1/productos

    [Fact]
    public async Task GetAll_ReturnsEmptyList_WhenNoProductos()
    {
        // Act
        var response = await GetResponseAsync("/api/v1/productos");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<ProductoDto>>(JsonOptions);
        result.Should().NotBeNull();
        // El seed crea 1 producto de prueba
        result!.Data.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetAll_ReturnsPaginatedList_WithProductos()
    {
        // Arrange
        var createRequest = CreateValidProductoRequest();
        await PostResponseAsync("/api/v1/productos", createRequest);

        // Act
        var response = await GetResponseAsync("/api/v1/productos");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<ProductoDto>>(JsonOptions);
        result.Should().NotBeNull();
        result!.Data.Should().HaveCountGreaterOrEqualTo(1);
    }

    [Fact]
    public async Task GetAll_FiltersBySearch_ReturnsMatchingProductos()
    {
        // Arrange
        var createRequest = CreateValidProductoRequest();
        createRequest.Descripcion = "Servicio Exclusivo de Consultoría";
        await PostResponseAsync("/api/v1/productos", createRequest);

        // Act
        var response = await GetResponseAsync("/api/v1/productos?search=Exclusivo");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<ProductoDto>>(JsonOptions);
        result.Should().NotBeNull();
        result!.Data.Should().Contain(p => p.Descripcion.Contains("Exclusivo"));
    }

    [Fact]
    public async Task GetAll_FiltersByTipo_ReturnsOnlyServices()
    {
        // Arrange
        var createRequest = CreateValidProductoRequest();
        createRequest.Tipo = "S";
        await PostResponseAsync("/api/v1/productos", createRequest);

        // Act
        var response = await GetResponseAsync("/api/v1/productos?tipo=S");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PaginatedResponse<ProductoDto>>(JsonOptions);
        result.Should().NotBeNull();
        result!.Data.Should().OnlyContain(p => p.Tipo == "S");
    }

    #endregion

    #region GET /v1/productos/{id}

    [Fact]
    public async Task GetById_ReturnsProducto_WhenExists()
    {
        // Arrange
        var createRequest = CreateValidProductoRequest();
        var createResponse = await PostResponseAsync("/api/v1/productos", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<ProductoDto>(JsonOptions);

        // Act
        var response = await GetResponseAsync($"/api/v1/productos/{created!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ProductoDto>(JsonOptions);
        result.Should().NotBeNull();
        result!.Id.Should().Be(created.Id);
        result.Descripcion.Should().Be(createRequest.Descripcion);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenNotExists()
    {
        // Act
        var response = await GetResponseAsync($"/api/v1/productos/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region POST /v1/productos

    [Fact]
    public async Task Create_ReturnsCreated_WithValidData()
    {
        // Arrange
        var request = CreateValidProductoRequest();

        // Act
        var response = await PostResponseAsync("/api/v1/productos", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<ProductoDto>(JsonOptions);
        result.Should().NotBeNull();
        result!.Descripcion.Should().Be(request.Descripcion);
        result.PrecioUnitario.Should().Be(request.PrecioUnitario);
        result.AlicuotaIva.Should().Be(request.AlicuotaIva);
    }

    [Fact]
    public async Task Create_ReturnsCreated_WithOptionalCodigo()
    {
        // Arrange
        var request = CreateValidProductoRequest();
        request.Codigo = $"PROD-{Guid.NewGuid():N}".Substring(0, 20); // Código único

        // Act
        var response = await PostResponseAsync("/api/v1/productos", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<ProductoDto>(JsonOptions);
        result!.Codigo.Should().Be(request.Codigo);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WithMissingDescription()
    {
        // Arrange
        var request = CreateValidProductoRequest();
        request.Descripcion = "";

        // Act
        var response = await PostResponseAsync("/api/v1/productos", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WithInvalidTipo()
    {
        // Arrange
        var request = CreateValidProductoRequest();
        request.Tipo = "X"; // Inválido - debe ser P o S

        // Act
        var response = await PostResponseAsync("/api/v1/productos", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WithNegativePrecio()
    {
        // Arrange
        var request = CreateValidProductoRequest();
        request.PrecioUnitario = -100;

        // Act
        var response = await PostResponseAsync("/api/v1/productos", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WithInvalidAlicuotaIva()
    {
        // Arrange
        var request = CreateValidProductoRequest();
        request.AlicuotaIva = 15; // Inválido - debe ser 21, 10.5, 27 o 0

        // Act
        var response = await PostResponseAsync("/api/v1/productos", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_ReturnsConflict_WithDuplicateCodigo()
    {
        // Arrange
        var request = CreateValidProductoRequest();
        request.Codigo = "UNIQUE-CODE";
        await PostResponseAsync("/api/v1/productos", request);

        // Crear otro con el mismo código
        var request2 = CreateValidProductoRequest();
        request2.Codigo = "UNIQUE-CODE";

        // Act
        var response = await PostResponseAsync("/api/v1/productos", request2);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    #endregion

    #region PUT /v1/productos/{id}

    [Fact]
    public async Task Update_ReturnsOk_WithValidData()
    {
        // Arrange
        var createRequest = CreateValidProductoRequest();
        var createResponse = await PostResponseAsync("/api/v1/productos", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<ProductoDto>(JsonOptions);

        var updateRequest = CreateValidProductoRequest();
        updateRequest.Descripcion = "Descripción Actualizada";
        updateRequest.PrecioUnitario = 99999;

        // Act
        var response = await PutResponseAsync($"/api/v1/productos/{created!.Id}", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ProductoDto>(JsonOptions);
        result!.Descripcion.Should().Be("Descripción Actualizada");
        result.PrecioUnitario.Should().Be(99999);
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenNotExists()
    {
        // Arrange
        var updateRequest = CreateValidProductoRequest();

        // Act
        var response = await PutResponseAsync($"/api/v1/productos/{Guid.NewGuid()}", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region PATCH /v1/productos/{id}/toggle-active

    [Fact]
    public async Task ToggleActive_ReturnsOk_AndTogglesState()
    {
        // Arrange
        var createRequest = CreateValidProductoRequest();
        var createResponse = await PostResponseAsync("/api/v1/productos", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<ProductoDto>(JsonOptions);

        // Act
        var response = await PatchResponseAsync($"/api/v1/productos/{created!.Id}/toggle-active");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ToggleActiveResponse>(JsonOptions);
        result.Should().NotBeNull();
        result!.IsActive.Should().BeFalse();
    }

    #endregion

    #region DELETE /v1/productos/{id}

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenNoComprobantes()
    {
        // Arrange
        var createRequest = CreateValidProductoRequest();
        var createResponse = await PostResponseAsync("/api/v1/productos", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<ProductoDto>(JsonOptions);

        // Act
        var response = await DeleteResponseAsync($"/api/v1/productos/{created!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verificar que fue eliminado
        var getResponse = await GetResponseAsync($"/api/v1/productos/{created.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region Descuentos por Cantidad

    [Fact]
    public async Task GetDescuentos_ReturnsEmptyList_WhenNoDescuentos()
    {
        // Arrange
        var createRequest = CreateValidProductoRequest();
        var createResponse = await PostResponseAsync("/api/v1/productos", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<ProductoDto>(JsonOptions);

        // Act
        var response = await GetResponseAsync($"/api/v1/productos/{created!.Id}/descuentos");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<DescuentosResponse>(JsonOptions);
        result!.Data.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateDescuento_ReturnsCreated_WithValidData()
    {
        // Arrange
        var createRequest = CreateValidProductoRequest();
        var createResponse = await PostResponseAsync("/api/v1/productos", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<ProductoDto>(JsonOptions);

        var descuentoRequest = new CreateDescuentoRequest
        {
            CantidadMinima = 10,
            DescuentoPct = 5
        };

        // Act
        var response = await PostResponseAsync($"/api/v1/productos/{created!.Id}/descuentos", descuentoRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<DescuentoDto>(JsonOptions);
        result!.CantidadMinima.Should().Be(10);
        result.DescuentoPct.Should().Be(5);
    }

    [Fact]
    public async Task CreateDescuento_ReturnsBadRequest_WithZeroCantidad()
    {
        // Arrange
        var createRequest = CreateValidProductoRequest();
        var createResponse = await PostResponseAsync("/api/v1/productos", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<ProductoDto>(JsonOptions);

        var descuentoRequest = new CreateDescuentoRequest
        {
            CantidadMinima = 0,
            DescuentoPct = 5
        };

        // Act
        var response = await PostResponseAsync($"/api/v1/productos/{created!.Id}/descuentos", descuentoRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteDescuento_ReturnsNoContent()
    {
        // Arrange
        var createRequest = CreateValidProductoRequest();
        var createResponse = await PostResponseAsync("/api/v1/productos", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<ProductoDto>(JsonOptions);

        var descuentoRequest = new CreateDescuentoRequest
        {
            CantidadMinima = 10,
            DescuentoPct = 5
        };
        var descuentoResponse = await PostResponseAsync($"/api/v1/productos/{created!.Id}/descuentos", descuentoRequest);
        var descuento = await descuentoResponse.Content.ReadFromJsonAsync<DescuentoDto>(JsonOptions);

        // Act
        var response = await DeleteResponseAsync($"/api/v1/productos/{created.Id}/descuentos/{descuento!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    #endregion

    #region Helpers

    private static CreateProductoRequest CreateValidProductoRequest()
    {
        var desc = $"Producto Test {Guid.NewGuid():N}";
        return new CreateProductoRequest
        {
            Descripcion = desc.Length > 50 ? desc.Substring(0, 50) : desc,
            Tipo = "P",
            PrecioUnitario = 1000,
            MonedaId = TestConstants.MonedaArsId,
            UnidadMedida = "UN",
            AlicuotaIva = 21
        };
    }

    #endregion
}

#region DTOs

public class ProductoDto
{
    public Guid Id { get; set; }
    public string? Codigo { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }
    public string MonedaCodigo { get; set; } = string.Empty;
    public string UnidadMedida { get; set; } = string.Empty;
    public decimal AlicuotaIva { get; set; }
    public decimal? DescuentoPct { get; set; }
    public bool IsActive { get; set; }
}

public class CreateProductoRequest
{
    public string? Codigo { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }
    public Guid? MonedaId { get; set; }
    public string UnidadMedida { get; set; } = string.Empty;
    public decimal AlicuotaIva { get; set; }
    public decimal? DescuentoPct { get; set; }
}

public class DescuentosResponse
{
    public List<DescuentoDto> Data { get; set; } = new();
}

public class DescuentoDto
{
    public Guid Id { get; set; }
    public decimal CantidadMinima { get; set; }
    public decimal DescuentoPct { get; set; }
}

public class CreateDescuentoRequest
{
    public decimal CantidadMinima { get; set; }
    public decimal DescuentoPct { get; set; }
}

#endregion
