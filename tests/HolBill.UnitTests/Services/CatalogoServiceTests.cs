using FluentAssertions;
using HolBill.Application.Services.Catalogos;
using HolBill.Domain.Entities;
using HolBill.Domain.Repositories;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HolBill.UnitTests.Services;

public class CatalogoServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMonedaRepository> _monedaRepositoryMock;
    private readonly Mock<ILogger<CatalogoService>> _loggerMock;
    private readonly CatalogoService _sut;

    public CatalogoServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _monedaRepositoryMock = new Mock<IMonedaRepository>();
        _loggerMock = new Mock<ILogger<CatalogoService>>();

        _unitOfWorkMock.Setup(u => u.Monedas).Returns(_monedaRepositoryMock.Object);

        _sut = new CatalogoService(_unitOfWorkMock.Object, _loggerMock.Object);
    }

    #region GetMonedasAsync Tests

    [Fact]
    public async Task GetMonedasAsync_ReturnsAllActiveMonedas()
    {
        // Arrange
        var monedas = new List<Moneda>
        {
            CreateMoneda("ARS", "Peso Argentino", "$", true),
            CreateMoneda("USD", "Dólar Estadounidense", "US$", false),
            CreateMoneda("EUR", "Euro", "€", false)
        };

        _monedaRepositoryMock.Setup(r => r.GetActivasAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(monedas);

        // Act
        var result = await _sut.GetMonedasAsync();

        // Assert
        result.Should().HaveCount(3);
        result.Should().Contain(m => m.Codigo == "ARS" && m.IsDefault);
        result.Should().Contain(m => m.Codigo == "USD" && !m.IsDefault);
    }

    [Fact]
    public async Task GetMonedasAsync_ReturnsEmptyList_WhenNoMonedas()
    {
        // Arrange
        _monedaRepositoryMock.Setup(r => r.GetActivasAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Moneda>());

        // Act
        var result = await _sut.GetMonedasAsync();

        // Assert
        result.Should().BeEmpty();
    }

    #endregion

    #region GetCondicionesIvaAsync Tests

    [Fact]
    public async Task GetCondicionesIvaAsync_ReturnsAllCondiciones()
    {
        // Act
        var result = await _sut.GetCondicionesIvaAsync();

        // Assert
        result.Should().NotBeEmpty();
        result.Should().Contain(c => c.Codigo == "RI" && c.Descripcion == "Responsable Inscripto");
        result.Should().Contain(c => c.Codigo == "MO" && c.Descripcion == "Monotributista");
        result.Should().Contain(c => c.Codigo == "CF" && c.Descripcion == "Consumidor Final");
        result.Should().Contain(c => c.Codigo == "EX" && c.Descripcion == "Exento");
        result.Should().Contain(c => c.Codigo == "NR" && c.Descripcion == "No Responsable");
    }

    [Fact]
    public async Task GetCondicionesIvaAsync_Returns5Condiciones()
    {
        // Act
        var result = await _sut.GetCondicionesIvaAsync();

        // Assert
        result.Should().HaveCount(5);
    }

    #endregion

    #region GetTiposDocumentoAsync Tests

    [Fact]
    public async Task GetTiposDocumentoAsync_ReturnsAllTipos()
    {
        // Act
        var result = await _sut.GetTiposDocumentoAsync();

        // Assert
        result.Should().NotBeEmpty();
        result.Should().Contain(t => t.Codigo == "CUIT" && t.Longitud == 11);
        result.Should().Contain(t => t.Codigo == "CUIL" && t.Longitud == 11);
        result.Should().Contain(t => t.Codigo == "DNI" && t.Longitud == 8);
    }

    [Fact]
    public async Task GetTiposDocumentoAsync_Returns3Tipos()
    {
        // Act
        var result = await _sut.GetTiposDocumentoAsync();

        // Assert
        result.Should().HaveCount(3);
    }

    #endregion

    #region GetUnidadesMedidaAsync Tests

    [Fact]
    public async Task GetUnidadesMedidaAsync_ReturnsAllUnidades()
    {
        // Act
        var result = await _sut.GetUnidadesMedidaAsync();

        // Assert
        result.Should().NotBeEmpty();
        result.Should().Contain(u => u.Codigo == "UN" && u.Descripcion == "Unidad");
        result.Should().Contain(u => u.Codigo == "HS" && u.Descripcion == "Hora");
        result.Should().Contain(u => u.Codigo == "MES" && u.Descripcion == "Mes");
        result.Should().Contain(u => u.Codigo == "KG" && u.Descripcion == "Kilogramo");
        result.Should().Contain(u => u.Codigo == "SRV" && u.Descripcion == "Servicio");
    }

    [Fact]
    public async Task GetUnidadesMedidaAsync_Returns8Unidades()
    {
        // Act
        var result = await _sut.GetUnidadesMedidaAsync();

        // Assert
        result.Should().HaveCount(8);
    }

    #endregion

    #region GetAlicuotasIvaAsync Tests

    [Fact]
    public async Task GetAlicuotasIvaAsync_ReturnsAllAlicuotas()
    {
        // Act
        var result = await _sut.GetAlicuotasIvaAsync();

        // Assert
        result.Should().NotBeEmpty();
        result.Should().Contain(a => a.Valor == 21m && a.Descripcion == "21%");
        result.Should().Contain(a => a.Valor == 10.5m && a.Descripcion == "10.5%");
        result.Should().Contain(a => a.Valor == 27m && a.Descripcion == "27%");
        result.Should().Contain(a => a.Valor == 0m);
    }

    [Fact]
    public async Task GetAlicuotasIvaAsync_Returns4Alicuotas()
    {
        // Act
        var result = await _sut.GetAlicuotasIvaAsync();

        // Assert
        result.Should().HaveCount(4);
    }

    #endregion

    #region GetTiposComprobanteAsync Tests

    [Fact]
    public async Task GetTiposComprobanteAsync_ReturnsAllTipos()
    {
        // Act
        var result = await _sut.GetTiposComprobanteAsync();

        // Assert
        result.Should().NotBeEmpty();
        result.Should().Contain(t => t.Codigo == "FA" && t.Descripcion == "Factura A");
        result.Should().Contain(t => t.Codigo == "FB" && t.Descripcion == "Factura B");
        result.Should().Contain(t => t.Codigo == "FC" && t.Descripcion == "Factura C");
        result.Should().Contain(t => t.Codigo == "NCA" && t.Descripcion == "Nota de Crédito A");
        result.Should().Contain(t => t.Codigo == "RX" && t.Descripcion == "Remito X");
    }

    [Fact]
    public async Task GetTiposComprobanteAsync_Returns10Tipos()
    {
        // Act
        var result = await _sut.GetTiposComprobanteAsync();

        // Assert
        result.Should().HaveCount(10);
    }

    #endregion

    #region Helper Methods

    private Moneda CreateMoneda(string codigo, string nombre, string simbolo, bool isDefault)
    {
        return new Moneda
        {
            Id = Guid.NewGuid(),
            Codigo = codigo,
            Nombre = nombre,
            Simbolo = simbolo,
            DecimalesStr = 2,
            IsDefault = isDefault,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    #endregion
}
