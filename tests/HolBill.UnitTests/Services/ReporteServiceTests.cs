using FluentAssertions;
using Moq;
using Xunit;
using HolBill.Application.Services.Reportes;
using HolBill.Application.Services.Configuracion;
using HolBill.Application.DTOs.Reportes;
using HolBill.Application.Interfaces;
using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using HolBill.Domain.Repositories;
using HolBill.UnitTests.Helpers;
using Microsoft.Extensions.Logging;

namespace HolBill.UnitTests.Services;

public class ReporteServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IComprobanteRepository> _comprobanteRepositoryMock;
    private readonly Mock<IComprobanteDetalleRepository> _comprobanteDetalleRepositoryMock;
    private readonly Mock<IClienteRepository> _clienteRepositoryMock;
    private readonly Mock<IProductoRepository> _productoRepositoryMock;
    private readonly Mock<ITenantRepository> _tenantRepositoryMock;
    private readonly Mock<ICurrentUserService> _currentUserMock;
    private readonly Mock<ITenantService> _tenantServiceMock;
    private readonly Mock<ILogger<ReporteService>> _loggerMock;
    private readonly ReporteService _sut;

    public ReporteServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _comprobanteRepositoryMock = new Mock<IComprobanteRepository>();
        _comprobanteDetalleRepositoryMock = new Mock<IComprobanteDetalleRepository>();
        _clienteRepositoryMock = new Mock<IClienteRepository>();
        _productoRepositoryMock = new Mock<IProductoRepository>();
        _tenantRepositoryMock = new Mock<ITenantRepository>();
        _currentUserMock = new Mock<ICurrentUserService>();
        _tenantServiceMock = new Mock<ITenantService>();
        _loggerMock = new Mock<ILogger<ReporteService>>();

        _unitOfWorkMock.Setup(u => u.Comprobantes).Returns(_comprobanteRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.ComprobanteDetalles).Returns(_comprobanteDetalleRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Clientes).Returns(_clienteRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Productos).Returns(_productoRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Tenants).Returns(_tenantRepositoryMock.Object);

        _currentUserMock.Setup(c => c.TenantId).Returns(TestDataHelper.TestTenantId);
        _currentUserMock.Setup(c => c.UserId).Returns(TestDataHelper.TestUserId);

        _sut = new ReporteService(
            _unitOfWorkMock.Object,
            _currentUserMock.Object,
            _tenantServiceMock.Object,
            _loggerMock.Object);
    }

    #region GetDashboardAsync Tests

    // TODO: Métodos obsoletos - GetByTenantAndMonthAsync, GetPendientesEnvioAsync ya no existen en IComprobanteRepository
    // El servicio ahora usa Query() directamente para filtrar comprobantes
    // Estos tests necesitan ser reescritos para mockear IQueryable en lugar de métodos específicos de repositorio

    /*
    [Fact]
    public async Task GetDashboardAsync_ReturnsCorrectData()
    {
        // Arrange
        var tenant = TestDataHelper.CreateTenant();
        var comprobantes = new List<Comprobante>
        {
            CreateComprobante(50000m, EstadoComprobante.ENVIADA),
            CreateComprobante(75000m, EstadoComprobante.ENVIADA),
            CreateComprobante(25000m, EstadoComprobante.EMITIDA)
        };

        _tenantRepositoryMock.Setup(r => r.GetByIdAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        _comprobanteRepositoryMock.Setup(r => r.GetByTenantAndMonthAsync(
                TestDataHelper.TestTenantId,
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(comprobantes);

        _comprobanteRepositoryMock.Setup(r => r.GetPendientesEnvioAsync(
                TestDataHelper.TestTenantId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Comprobante> { comprobantes[2] });

        _comprobanteRepositoryMock.Setup(r => r.GetUltimosAsync(
                TestDataHelper.TestTenantId,
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(comprobantes);

        _tenantServiceMock.Setup(t => t.GetLimitsUsageAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LimitsUsageDto(25, 30, 18, 50, 3, 30, "FREE", "Gratuito"));

        // Act
        var result = await _sut.GetDashboardAsync();

        // Assert
        result.Should().NotBeNull();
        result.MesActual.Should().NotBeNull();
        result.MesActual.TotalFacturado.Should().Be(150000m);
        result.MesActual.CantidadFacturas.Should().Be(3);
        result.PendientesEnvio.Should().Be(1);
        result.UltimasFacturas.Should().HaveCount(3);
        result.LimitesPlan.Should().NotBeNull();
    }

    [Fact]
    public async Task GetDashboardAsync_WithNoComprobantes_ReturnsZeros()
    {
        // Arrange
        var tenant = TestDataHelper.CreateTenant();

        _tenantRepositoryMock.Setup(r => r.GetByIdAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        _comprobanteRepositoryMock.Setup(r => r.GetByTenantAndMonthAsync(
                TestDataHelper.TestTenantId,
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Comprobante>());

        _comprobanteRepositoryMock.Setup(r => r.GetPendientesEnvioAsync(
                TestDataHelper.TestTenantId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Comprobante>());

        _comprobanteRepositoryMock.Setup(r => r.GetUltimosAsync(
                TestDataHelper.TestTenantId,
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Comprobante>());

        _tenantServiceMock.Setup(t => t.GetLimitsUsageAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LimitsUsageDto(0, 30, 0, 50, 0, 30, "FREE", "Gratuito"));

        // Act
        var result = await _sut.GetDashboardAsync();

        // Assert
        result.MesActual.TotalFacturado.Should().Be(0);
        result.MesActual.CantidadFacturas.Should().Be(0);
        result.PendientesEnvio.Should().Be(0);
        result.UltimasFacturas.Should().BeEmpty();
    }
    */

    #endregion

    #region GetFacturacionMensualAsync Tests

    // TODO: Método obsoleto - GetByTenantAndYearAsync ya no existe en IComprobanteRepository
    // El servicio ahora usa Query() directamente para filtrar comprobantes por rango de fechas
    // Estos tests necesitan ser reescritos para mockear IQueryable en lugar de métodos específicos de repositorio

    /*
    [Fact]
    public async Task GetFacturacionMensualAsync_ReturnsAllMonths()
    {
        // Arrange
        var year = 2025;
        var comprobantes = new List<Comprobante>
        {
            CreateComprobanteWithDate(50000m, new DateTime(2025, 1, 15)),
            CreateComprobanteWithDate(75000m, new DateTime(2025, 1, 20)),
            CreateComprobanteWithDate(100000m, new DateTime(2025, 3, 10)),
            CreateComprobanteWithDate(80000m, new DateTime(2025, 6, 5))
        };

        _comprobanteRepositoryMock.Setup(r => r.GetByTenantAndYearAsync(
                TestDataHelper.TestTenantId,
                year,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(comprobantes);

        // Act
        var result = await _sut.GetFacturacionMensualAsync(year);

        // Assert
        result.Should().NotBeNull();
        result.Anio.Should().Be(year);
        result.Meses.Should().HaveCount(12);

        // Enero
        var enero = result.Meses.First(m => m.Mes == 1);
        enero.Cantidad.Should().Be(2);
        enero.Total.Should().Be(125000m);

        // Marzo
        var marzo = result.Meses.First(m => m.Mes == 3);
        marzo.Cantidad.Should().Be(1);
        marzo.Total.Should().Be(100000m);

        // Junio
        var junio = result.Meses.First(m => m.Mes == 6);
        junio.Cantidad.Should().Be(1);
        junio.Total.Should().Be(80000m);

        // Meses sin facturas
        var febrero = result.Meses.First(m => m.Mes == 2);
        febrero.Cantidad.Should().Be(0);
        febrero.Total.Should().Be(0);

        // Total anual
        result.CantidadAnual.Should().Be(4);
        result.TotalAnual.Should().Be(305000m);
    }

    [Fact]
    public async Task GetFacturacionMensualAsync_WithNoComprobantes_ReturnsEmptyMonths()
    {
        // Arrange
        var year = 2025;

        _comprobanteRepositoryMock.Setup(r => r.GetByTenantAndYearAsync(
                TestDataHelper.TestTenantId,
                year,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Comprobante>());

        // Act
        var result = await _sut.GetFacturacionMensualAsync(year);

        // Assert
        result.Anio.Should().Be(year);
        result.Meses.Should().HaveCount(12);
        result.Meses.Should().AllSatisfy(m =>
        {
            m.Cantidad.Should().Be(0);
            m.Total.Should().Be(0);
        });
        result.CantidadAnual.Should().Be(0);
        result.TotalAnual.Should().Be(0);
    }

    [Fact]
    public async Task GetFacturacionMensualAsync_DefaultsToCurrentYear()
    {
        // Arrange
        _comprobanteRepositoryMock.Setup(r => r.GetByTenantAndYearAsync(
                TestDataHelper.TestTenantId,
                DateTime.Now.Year,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Comprobante>());

        // Act
        var result = await _sut.GetFacturacionMensualAsync(null);

        // Assert
        result.Anio.Should().Be(DateTime.Now.Year);
    }
    */

    #endregion

    #region GetFacturacionPorClienteAsync Tests

    // TODO: Método obsoleto - GetFacturacionPorClienteAsync ya no existe en IReporteService
    // El servicio ahora usa GetEstadisticasClientesAsync que funciona diferente
    // Este test necesita ser eliminado o reescrito para GetEstadisticasClientesAsync

    /*
    [Fact]
    public async Task GetFacturacionPorClienteAsync_ReturnsGroupedByCliente()
    {
        // Arrange
        var cliente1Id = Guid.NewGuid();
        var cliente2Id = Guid.NewGuid();

        var comprobantes = new List<Comprobante>
        {
            CreateComprobanteForCliente(cliente1Id, "Cliente 1", 50000m),
            CreateComprobanteForCliente(cliente1Id, "Cliente 1", 30000m),
            CreateComprobanteForCliente(cliente2Id, "Cliente 2", 100000m)
        };

        _comprobanteRepositoryMock.Setup(r => r.GetByTenantAndDateRangeAsync(
                TestDataHelper.TestTenantId,
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(comprobantes);

        // Act
        var result = await _sut.GetFacturacionPorClienteAsync(
            DateTime.Now.AddMonths(-1),
            DateTime.Now);

        // Assert
        result.Should().HaveCount(2);

        var resultCliente1 = result.First(r => r.ClienteId == cliente1Id);
        resultCliente1.CantidadComprobantes.Should().Be(2);
        resultCliente1.TotalFacturado.Should().Be(80000m);

        var resultCliente2 = result.First(r => r.ClienteId == cliente2Id);
        resultCliente2.CantidadComprobantes.Should().Be(1);
        resultCliente2.TotalFacturado.Should().Be(100000m);
    }
    */

    #endregion

    #region GetFacturacionPorProductoAsync Tests

    // TODO: Método obsoleto - GetFacturacionPorProductoAsync ya no existe en IReporteService
    // El servicio ahora usa GetEstadisticasProductosAsync que funciona diferente
    // Este test necesita ser eliminado o reescrito para GetEstadisticasProductosAsync

    /*
    [Fact]
    public async Task GetFacturacionPorProductoAsync_ReturnsGroupedByProducto()
    {
        // Arrange
        var producto1Id = Guid.NewGuid();
        var producto2Id = Guid.NewGuid();

        var detalles = new List<ComprobanteDetalle>
        {
            CreateDetalle(producto1Id, "Producto 1", 10, 1000m),
            CreateDetalle(producto1Id, "Producto 1", 5, 1000m),
            CreateDetalle(producto2Id, "Producto 2", 3, 5000m)
        };

        _comprobanteRepositoryMock.Setup(r => r.GetDetallesByTenantAndDateRangeAsync(
                TestDataHelper.TestTenantId,
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(detalles);

        // Act
        var result = await _sut.GetFacturacionPorProductoAsync(
            DateTime.Now.AddMonths(-1),
            DateTime.Now);

        // Assert
        result.Should().HaveCount(2);

        var resultProducto1 = result.First(r => r.ProductoId == producto1Id);
        resultProducto1.CantidadVendida.Should().Be(15);
        resultProducto1.TotalVendido.Should().Be(15000m);

        var resultProducto2 = result.First(r => r.ProductoId == producto2Id);
        resultProducto2.CantidadVendida.Should().Be(3);
        resultProducto2.TotalVendido.Should().Be(15000m);
    }
    */

    #endregion

    #region ExportarFacturacionAsync Tests

    // TODO: Método obsoleto - ExportarFacturacionAsync ya no existe en IReporteService
    // El servicio ahora usa ExportarFacturacionMensualCsvAsync que exporta el reporte mensual
    // Este test necesita ser eliminado o reescrito para ExportarFacturacionMensualCsvAsync

    /*
    [Fact]
    public async Task ExportarFacturacionAsync_ReturnsCsvBytes()
    {
        // Arrange
        var comprobantes = new List<Comprobante>
        {
            CreateComprobante(50000m, EstadoComprobante.ENVIADA),
            CreateComprobante(75000m, EstadoComprobante.ENVIADA)
        };

        _comprobanteRepositoryMock.Setup(r => r.GetByTenantAndDateRangeAsync(
                TestDataHelper.TestTenantId,
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(comprobantes);

        // Act
        var result = await _sut.ExportarFacturacionAsync(
            DateTime.Now.AddMonths(-1),
            DateTime.Now,
            "csv");

        // Assert
        result.Should().NotBeNull();
        result.ContentType.Should().Be("text/csv");
        result.FileName.Should().Contain(".csv");
        result.Content.Should().NotBeEmpty();
    }
    */

    #endregion

    #region Helper Methods

    private Comprobante CreateComprobante(decimal total, EstadoComprobante estado)
    {
        return new Comprobante
        {
            Id = Guid.NewGuid(),
            TenantId = TestDataHelper.TestTenantId,
            TipoComprobante = TipoComprobante.FC,
            NumeroComprobante = 1,
            Fecha = DateTime.Now,
            Total = total,
            Estado = estado,
            ClienteRazonSocial = "Cliente Test",
            ClienteTipoDoc = TipoDocumento.CUIT,
            ClienteNumeroDoc = "20123456789",
            ClienteCondicionIva = CondicionIva.CF,
            Subtotal = total,
            TotalIva = 0,
            TipoCambio = 1
        };
    }

    private Comprobante CreateComprobanteWithDate(decimal total, DateTime fecha)
    {
        var comprobante = CreateComprobante(total, EstadoComprobante.ENVIADA);
        comprobante.Fecha = fecha;
        return comprobante;
    }

    private Comprobante CreateComprobanteForCliente(Guid clienteId, string razonSocial, decimal total)
    {
        var comprobante = CreateComprobante(total, EstadoComprobante.ENVIADA);
        comprobante.ClienteId = clienteId;
        comprobante.ClienteRazonSocial = razonSocial;
        return comprobante;
    }

    private ComprobanteDetalle CreateDetalle(Guid productoId, string descripcion, decimal cantidad, decimal precio)
    {
        return new ComprobanteDetalle
        {
            Id = Guid.NewGuid(),
            ProductoId = productoId,
            Descripcion = descripcion,
            Cantidad = cantidad,
            PrecioUnitario = precio,
            Subtotal = cantidad * precio,
            Total = cantidad * precio,
            AlicuotaIva = 0,
            MontoIva = 0,
            DescuentoPct = 0
        };
    }

    #endregion
}
