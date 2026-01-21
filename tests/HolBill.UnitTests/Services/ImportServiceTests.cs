using FluentAssertions;
using HolBill.Application.DTOs.Import;
using HolBill.Application.Interfaces;
using HolBill.Application.Services.Import;
using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using HolBill.Domain.Exceptions;
using HolBill.Domain.Repositories;
using Microsoft.AspNetCore.Http;
using Moq;
using System.Text;
using Xunit;

namespace HolBill.UnitTests.Services;

public class ImportServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IClienteRepository> _clienteRepositoryMock;
    private readonly Mock<IProductoRepository> _productoRepositoryMock;
    private readonly Mock<IMonedaRepository> _monedaRepositoryMock;
    private readonly Mock<ICurrentUserService> _currentUserServiceMock;
    private readonly Mock<ITenantService> _tenantServiceMock;
    private readonly ImportService _sut;

    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly Guid _userId = Guid.NewGuid();

    public ImportServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _clienteRepositoryMock = new Mock<IClienteRepository>();
        _productoRepositoryMock = new Mock<IProductoRepository>();
        _monedaRepositoryMock = new Mock<IMonedaRepository>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _tenantServiceMock = new Mock<ITenantService>();

        _unitOfWorkMock.Setup(u => u.Clientes).Returns(_clienteRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Productos).Returns(_productoRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Monedas).Returns(_monedaRepositoryMock.Object);

        _currentUserServiceMock.Setup(c => c.TenantId).Returns(_tenantId);
        _currentUserServiceMock.Setup(c => c.UserId).Returns(_userId);

        _sut = new ImportService(
            _unitOfWorkMock.Object,
            _currentUserServiceMock.Object,
            _tenantServiceMock.Object);
    }

    #region PreviewClientesAsync Tests

    [Fact]
    public async Task PreviewClientesAsync_ReturnsValidPreview_WhenValidCsv()
    {
        // Arrange
        var csv = "TipoDocumento,NumeroDocumento,RazonSocial,CondicionIva,Email\n" +
                  "CUIT,20123456780,Cliente Test,RI,test@test.com";
        var file = CreateMockFile(csv, "clientes.csv");

        _clienteRepositoryMock.Setup(r => r.ExisteDocumentoAsync(
            _tenantId, "CUIT", "20123456780", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _sut.PreviewClientesAsync(file);

        // Assert
        result.Should().NotBeNull();
        result.TotalRegistros.Should().Be(1);
        result.Validos.Should().Be(1);
        result.ConErrores.Should().Be(0);
        result.Preview.Should().HaveCount(1);
        result.Preview.First().Estado.Should().Be("VALIDO");
        result.ImportToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task PreviewClientesAsync_DetectsInvalidCuit()
    {
        // Arrange
        var csv = "TipoDocumento,NumeroDocumento,RazonSocial,CondicionIva\n" +
                  "CUIT,12345678901,Cliente Test,RI"; // CUIT inválido
        var file = CreateMockFile(csv, "clientes.csv");

        // Act
        var result = await _sut.PreviewClientesAsync(file);

        // Assert
        result.ConErrores.Should().Be(1);
        result.Preview.First().Estado.Should().Be("ERROR");
        result.Preview.First().Errores.Should().Contain(e => e.Contains("CUIT"));
    }

    [Fact]
    public async Task PreviewClientesAsync_DetectsDuplicateDocument()
    {
        // Arrange
        var csv = "TipoDocumento,NumeroDocumento,RazonSocial,CondicionIva\n" +
                  "CUIT,20123456780,Cliente Test,RI";
        var file = CreateMockFile(csv, "clientes.csv");

        _clienteRepositoryMock.Setup(r => r.ExisteDocumentoAsync(
            _tenantId, "CUIT", "20123456780", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _sut.PreviewClientesAsync(file);

        // Assert
        result.ConErrores.Should().Be(1);
        result.Preview.First().Estado.Should().Be("ERROR");
        result.Preview.First().Errores.Should().Contain(e => e.Contains("ya existe"));
    }

    [Fact]
    public async Task PreviewClientesAsync_DetectsInvalidCondicionIva()
    {
        // Arrange
        var csv = "TipoDocumento,NumeroDocumento,RazonSocial,CondicionIva\n" +
                  "CUIT,20123456780,Cliente Test,INVALID";
        var file = CreateMockFile(csv, "clientes.csv");

        // Act
        var result = await _sut.PreviewClientesAsync(file);

        // Assert
        result.ConErrores.Should().Be(1);
        result.Preview.First().Errores.Should().Contain(e => e.Contains("Condición IVA"));
    }

    [Fact]
    public async Task PreviewClientesAsync_ThrowsValidationException_WhenEmptyFile()
    {
        // Arrange
        var file = CreateMockFile("", "clientes.csv");

        // Act
        var act = () => _sut.PreviewClientesAsync(file);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*vacío*");
    }

    [Fact]
    public async Task PreviewClientesAsync_ThrowsValidationException_WhenInvalidFormat()
    {
        // Arrange
        var file = CreateMockFile("invalid content", "clientes.txt");

        // Act
        var act = () => _sut.PreviewClientesAsync(file);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*formato*");
    }

    #endregion

    #region ConfirmClientesImportAsync Tests

    [Fact]
    public async Task ConfirmClientesImportAsync_ImportsValidRecords()
    {
        // Arrange
        var csv = "TipoDocumento,NumeroDocumento,RazonSocial,CondicionIva\n" +
                  "CUIT,20123456780,Cliente Test,RI";
        var file = CreateMockFile(csv, "clientes.csv");

        _clienteRepositoryMock.Setup(r => r.ExisteDocumentoAsync(
            _tenantId, It.IsAny<string>(), It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var planLimit = new PlanLimit { MaxClientes = 100 };
        _tenantServiceMock.Setup(t => t.GetPlanAsync(_tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(planLimit);
        _clienteRepositoryMock.Setup(r => r.CountByTenantAsync(_tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(5);

        // Get import token first
        var preview = await _sut.PreviewClientesAsync(file);

        // Act
        var result = await _sut.ConfirmClientesImportAsync(new ConfirmImportRequest(preview.ImportToken));

        // Assert
        result.Importados.Should().Be(1);
        result.Omitidos.Should().Be(0);
        _clienteRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
    }

    [Fact]
    public async Task ConfirmClientesImportAsync_ThrowsValidationException_WhenInvalidToken()
    {
        // Arrange
        var request = new ConfirmImportRequest("invalid_token");

        // Act
        var act = () => _sut.ConfirmClientesImportAsync(request);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*token*");
    }

    [Fact]
    public async Task ConfirmClientesImportAsync_ThrowsPlanLimitException_WhenExceedsPlanLimit()
    {
        // Arrange
        var csv = "TipoDocumento,NumeroDocumento,RazonSocial,CondicionIva\n" +
                  "CUIT,20123456780,Cliente 1,RI\n" +
                  "CUIT,20234567891,Cliente 2,MO";
        var file = CreateMockFile(csv, "clientes.csv");

        _clienteRepositoryMock.Setup(r => r.ExisteDocumentoAsync(
            _tenantId, It.IsAny<string>(), It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var planLimit = new PlanLimit { MaxClientes = 30 };
        _tenantServiceMock.Setup(t => t.GetPlanAsync(_tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(planLimit);
        _clienteRepositoryMock.Setup(r => r.CountByTenantAsync(_tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(29); // Solo queda espacio para 1

        var preview = await _sut.PreviewClientesAsync(file);

        // Act
        var act = () => _sut.ConfirmClientesImportAsync(new ConfirmImportRequest(preview.ImportToken));

        // Assert
        await act.Should().ThrowAsync<PlanLimitException>();
    }

    #endregion

    #region PreviewProductosAsync Tests

    [Fact]
    public async Task PreviewProductosAsync_ReturnsValidPreview_WhenValidCsv()
    {
        // Arrange
        var csv = "Codigo,Descripcion,Tipo,PrecioUnitario,UnidadMedida,AlicuotaIva\n" +
                  "PROD-001,Producto Test,P,1000.00,UN,21";
        var file = CreateMockFile(csv, "productos.csv");

        _productoRepositoryMock.Setup(r => r.ExisteCodigoAsync(
            _tenantId, "PROD-001", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _sut.PreviewProductosAsync(file);

        // Assert
        result.Should().NotBeNull();
        result.TotalRegistros.Should().Be(1);
        result.Validos.Should().Be(1);
        result.Preview.First().Estado.Should().Be("VALIDO");
    }

    [Fact]
    public async Task PreviewProductosAsync_DetectsDuplicateCode()
    {
        // Arrange
        var csv = "Codigo,Descripcion,Tipo,PrecioUnitario,UnidadMedida,AlicuotaIva\n" +
                  "PROD-001,Producto Test,P,1000.00,UN,21";
        var file = CreateMockFile(csv, "productos.csv");

        _productoRepositoryMock.Setup(r => r.ExisteCodigoAsync(
            _tenantId, "PROD-001", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _sut.PreviewProductosAsync(file);

        // Assert
        result.ConErrores.Should().Be(1);
        result.Preview.First().Errores.Should().Contain(e => e.Contains("código"));
    }

    [Fact]
    public async Task PreviewProductosAsync_DetectsInvalidPrecio()
    {
        // Arrange
        var csv = "Codigo,Descripcion,Tipo,PrecioUnitario,UnidadMedida,AlicuotaIva\n" +
                  "PROD-001,Producto Test,P,-100.00,UN,21";
        var file = CreateMockFile(csv, "productos.csv");

        // Act
        var result = await _sut.PreviewProductosAsync(file);

        // Assert
        result.ConErrores.Should().Be(1);
        result.Preview.First().Errores.Should().Contain(e => e.Contains("precio"));
    }

    [Fact]
    public async Task PreviewProductosAsync_DetectsInvalidTipo()
    {
        // Arrange
        var csv = "Codigo,Descripcion,Tipo,PrecioUnitario,UnidadMedida,AlicuotaIva\n" +
                  "PROD-001,Producto Test,X,1000.00,UN,21";
        var file = CreateMockFile(csv, "productos.csv");

        // Act
        var result = await _sut.PreviewProductosAsync(file);

        // Assert
        result.ConErrores.Should().Be(1);
        result.Preview.First().Errores.Should().Contain(e => e.Contains("Tipo"));
    }

    #endregion

    #region ConfirmProductosImportAsync Tests

    [Fact]
    public async Task ConfirmProductosImportAsync_ImportsValidRecords()
    {
        // Arrange
        var csv = "Codigo,Descripcion,Tipo,PrecioUnitario,UnidadMedida,AlicuotaIva\n" +
                  "PROD-001,Producto Test,P,1000.00,UN,21";
        var file = CreateMockFile(csv, "productos.csv");

        _productoRepositoryMock.Setup(r => r.ExisteCodigoAsync(
            _tenantId, It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var planLimit = new PlanLimit { MaxProductos = 100 };
        _tenantServiceMock.Setup(t => t.GetPlanAsync(_tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(planLimit);
        _productoRepositoryMock.Setup(r => r.CountByTenantAsync(_tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(5);

        var moneda = new Moneda { Id = Guid.NewGuid(), Codigo = "ARS", IsDefault = true };
        _monedaRepositoryMock.Setup(r => r.GetDefaultAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(moneda);

        var preview = await _sut.PreviewProductosAsync(file);

        // Act
        var result = await _sut.ConfirmProductosImportAsync(new ConfirmImportRequest(preview.ImportToken));

        // Assert
        result.Importados.Should().Be(1);
        _productoRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Producto>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region GetPlantillaClientesAsync Tests

    [Fact]
    public async Task GetPlantillaClientesAsync_ReturnsCsvContent()
    {
        // Act
        var result = await _sut.GetPlantillaClientesAsync("csv");

        // Assert
        result.Should().NotBeNull();
        result.Content.Should().NotBeEmpty();
        result.ContentType.Should().Be("text/csv");
        result.FileName.Should().Contain("clientes");
        result.FileName.Should().EndWith(".csv");
    }

    [Fact]
    public async Task GetPlantillaClientesAsync_ReturnsExcelContent()
    {
        // Act
        var result = await _sut.GetPlantillaClientesAsync("xlsx");

        // Assert
        result.Should().NotBeNull();
        result.Content.Should().NotBeEmpty();
        result.ContentType.Should().Be("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        result.FileName.Should().EndWith(".xlsx");
    }

    #endregion

    #region GetPlantillaProductosAsync Tests

    [Fact]
    public async Task GetPlantillaProductosAsync_ReturnsCsvContent()
    {
        // Act
        var result = await _sut.GetPlantillaProductosAsync("csv");

        // Assert
        result.Should().NotBeNull();
        result.Content.Should().NotBeEmpty();
        result.ContentType.Should().Be("text/csv");
        result.FileName.Should().Contain("productos");
    }

    #endregion

    #region Helper Methods

    private IFormFile CreateMockFile(string content, string fileName)
    {
        var bytes = Encoding.UTF8.GetBytes(content);
        var stream = new MemoryStream(bytes);
        
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.OpenReadStream()).Returns(stream);
        fileMock.Setup(f => f.FileName).Returns(fileName);
        fileMock.Setup(f => f.Length).Returns(bytes.Length);
        fileMock.Setup(f => f.ContentType).Returns(GetContentType(fileName));
        
        return fileMock.Object;
    }

    private string GetContentType(string fileName)
    {
        return fileName.EndsWith(".csv") ? "text/csv" : 
               fileName.EndsWith(".xlsx") ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" :
               "application/octet-stream";
    }

    #endregion
}
