using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using FluentAssertions;
using HolBill.IntegrationTests.Infrastructure;
using Xunit;

namespace HolBill.IntegrationTests.Controllers;

public class ImportControllerTests : IntegrationTestBase
{
    public ImportControllerTests(CustomWebApplicationFactory<Program> factory) : base(factory) { }

    #region DTOs

    private record ImportPreviewResponse(
        int TotalRegistros,
        int Validos,
        int ConErrores,
        IEnumerable<ImportPreviewItem> Preview,
        string ImportToken
    );

    private record ImportPreviewItem(
        int Fila,
        string Estado,
        IEnumerable<string> Errores
    );

    private record ImportConfirmRequest(string ImportToken);

    private record ImportConfirmResponse(
        int Importados,
        int Omitidos,
        string Message
    );

    #endregion

    #region Helpers

    private MultipartFormDataContent CreateCsvContent(string csvContent, string fileName)
    {
        var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(Encoding.UTF8.GetBytes(csvContent));
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("text/csv");
        content.Add(fileContent, "file", fileName);
        return content;
    }

    private string GenerateValidCuit()
    {
        var random = new Random();
        var prefix = random.Next(20, 28).ToString("D2");
        var middle = random.Next(10000000, 99999999).ToString();
        var partial = prefix + middle;
        
        int[] mult = { 5, 4, 3, 2, 7, 6, 5, 4, 3, 2 };
        int sum = 0;
        for (int i = 0; i < 10; i++)
            sum += int.Parse(partial[i].ToString()) * mult[i];
        
        int checkDigit = 11 - (sum % 11);
        if (checkDigit == 11) checkDigit = 0;
        if (checkDigit == 10) 
            return GenerateValidCuit(); // Retry if invalid
        
        return partial + checkDigit;
    }

    #endregion

    #region POST /v1/import/clientes/preview

    [Fact]
    public async Task PreviewClientes_ReturnsOk_WithValidCsv()
    {
        // Arrange
        var cuit = GenerateValidCuit();
        var csvContent = $"TipoDocumento,NumeroDocumento,RazonSocial,CondicionIva,Email,Telefono,Domicilio\nCUIT,{cuit},Cliente Test,CF,test@email.com,1234567890,Calle 123";
        var content = CreateCsvContent(csvContent, "clientes.csv");

        // Act
        var response = await Client.PostAsync("/api/v1/import/clientes/preview", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ImportPreviewResponse>();
        result.Should().NotBeNull();
        result!.TotalRegistros.Should().Be(1);
        result.Validos.Should().Be(1);
        result.ConErrores.Should().Be(0);
        result.ImportToken.Should().NotBeEmpty();
    }

    [Fact]
    public async Task PreviewClientes_ReturnsOk_WithMultipleRows()
    {
        // Arrange
        var cuit1 = GenerateValidCuit();
        var cuit2 = GenerateValidCuit();
        var csvContent = $"TipoDocumento,NumeroDocumento,RazonSocial,CondicionIva,Email,Telefono,Domicilio\nCUIT,{cuit1},Cliente 1,CF,test1@email.com,,\nCUIT,{cuit2},Cliente 2,RI,test2@email.com,,";
        var content = CreateCsvContent(csvContent, "clientes.csv");

        // Act
        var response = await Client.PostAsync("/api/v1/import/clientes/preview", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ImportPreviewResponse>();
        result.Should().NotBeNull();
        result!.TotalRegistros.Should().Be(2);
    }

    [Fact]
    public async Task PreviewClientes_ReturnsOk_WithValidationErrors()
    {
        // Arrange - Invalid CUIT
        var csvContent = "TipoDocumento,NumeroDocumento,RazonSocial,CondicionIva,Email,Telefono,Domicilio\nCUIT,12345678901,Cliente Test,CF,test@email.com,,";
        var content = CreateCsvContent(csvContent, "clientes.csv");

        // Act
        var response = await Client.PostAsync("/api/v1/import/clientes/preview", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ImportPreviewResponse>();
        result.Should().NotBeNull();
        result!.ConErrores.Should().Be(1);
    }

    [Fact]
    public async Task PreviewClientes_ReturnsBadRequest_WhenNoFile()
    {
        // Arrange
        var content = new MultipartFormDataContent();

        // Act
        var response = await Client.PostAsync("/api/v1/import/clientes/preview", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PreviewClientes_ReturnsBadRequest_WhenEmptyCsv()
    {
        // Arrange
        var csvContent = "";
        var content = CreateCsvContent(csvContent, "clientes.csv");

        // Act
        var response = await Client.PostAsync("/api/v1/import/clientes/preview", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion

    #region POST /v1/import/clientes/confirm

    [Fact]
    public async Task ConfirmClientes_ReturnsOk_WithValidToken()
    {
        // Arrange - First do preview
        var cuit = GenerateValidCuit();
        var csvContent = $"TipoDocumento,NumeroDocumento,RazonSocial,CondicionIva,Email,Telefono,Domicilio\nCUIT,{cuit},Cliente Import,CF,import@email.com,,";
        var previewContent = CreateCsvContent(csvContent, "clientes.csv");
        var previewResponse = await Client.PostAsync("/api/v1/import/clientes/preview", previewContent);
        var previewResult = await previewResponse.Content.ReadFromJsonAsync<ImportPreviewResponse>();

        var confirmRequest = new ImportConfirmRequest(previewResult!.ImportToken);

        // Act
        var response = await Client.PostAsJsonAsync("/api/v1/import/clientes/confirm", confirmRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ImportConfirmResponse>();
        result.Should().NotBeNull();
        result!.Importados.Should().Be(1);
    }

    [Fact]
    public async Task ConfirmClientes_ReturnsBadRequest_WithInvalidToken()
    {
        // Arrange
        var confirmRequest = new ImportConfirmRequest("invalid-token");

        // Act
        var response = await Client.PostAsJsonAsync("/api/v1/import/clientes/confirm", confirmRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion

    #region POST /v1/import/productos/preview

    [Fact]
    public async Task PreviewProductos_ReturnsOk_WithValidCsv()
    {
        // Arrange
        var csvContent = "Codigo,Descripcion,Tipo,PrecioUnitario,UnidadMedida,AlicuotaIva\nPROD-001,Producto Test,P,1000.00,UN,21";
        var content = CreateCsvContent(csvContent, "productos.csv");

        // Act
        var response = await Client.PostAsync("/api/v1/import/productos/preview", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ImportPreviewResponse>();
        result.Should().NotBeNull();
        result!.TotalRegistros.Should().Be(1);
        result.Validos.Should().Be(1);
    }

    [Fact]
    public async Task PreviewProductos_ReturnsOk_WithServices()
    {
        // Arrange
        var csvContent = "Codigo,Descripcion,Tipo,PrecioUnitario,UnidadMedida,AlicuotaIva\nSRV-001,Servicio Test,S,5000.00,HS,21";
        var content = CreateCsvContent(csvContent, "productos.csv");

        // Act
        var response = await Client.PostAsync("/api/v1/import/productos/preview", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ImportPreviewResponse>();
        result.Should().NotBeNull();
        result!.Validos.Should().Be(1);
    }

    [Fact]
    public async Task PreviewProductos_ReturnsOk_WithValidationErrors()
    {
        // Arrange - Invalid precio (negative)
        var csvContent = "Codigo,Descripcion,Tipo,PrecioUnitario,UnidadMedida,AlicuotaIva\nPROD-001,Producto Test,P,-100,UN,21";
        var content = CreateCsvContent(csvContent, "productos.csv");

        // Act
        var response = await Client.PostAsync("/api/v1/import/productos/preview", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ImportPreviewResponse>();
        result.Should().NotBeNull();
        result!.ConErrores.Should().Be(1);
    }

    #endregion

    #region POST /v1/import/productos/confirm

    [Fact]
    public async Task ConfirmProductos_ReturnsOk_WithValidToken()
    {
        // Arrange - First do preview
        var csvContent = "Codigo,Descripcion,Tipo,PrecioUnitario,UnidadMedida,AlicuotaIva\nPROD-IMP-001,Producto Importado,P,2500.00,UN,21";
        var previewContent = CreateCsvContent(csvContent, "productos.csv");
        var previewResponse = await Client.PostAsync("/api/v1/import/productos/preview", previewContent);
        var previewResult = await previewResponse.Content.ReadFromJsonAsync<ImportPreviewResponse>();

        var confirmRequest = new ImportConfirmRequest(previewResult!.ImportToken);

        // Act
        var response = await Client.PostAsJsonAsync("/api/v1/import/productos/confirm", confirmRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ImportConfirmResponse>();
        result.Should().NotBeNull();
        result!.Importados.Should().Be(1);
    }

    #endregion

    #region GET /v1/import/plantillas/clientes

    [Fact]
    public async Task GetPlantillaClientes_ReturnsOk_Csv()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/import/plantillas/clientes?formato=csv");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("text/csv");
    }

    [Fact]
    public async Task GetPlantillaClientes_ReturnsOk_DefaultFormat()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/import/plantillas/clientes");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    #endregion

    #region GET /v1/import/plantillas/productos

    [Fact]
    public async Task GetPlantillaProductos_ReturnsOk_Csv()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/import/plantillas/productos?formato=csv");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("text/csv");
    }

    [Fact]
    public async Task GetPlantillaProductos_ReturnsOk_DefaultFormat()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/import/plantillas/productos");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    #endregion
}
