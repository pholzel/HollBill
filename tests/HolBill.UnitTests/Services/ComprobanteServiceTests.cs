using FluentAssertions;
using Moq;
using Xunit;
using HolBill.Application.Services.Comprobantes;
using HolBill.Application.DTOs.Comprobantes;
using HolBill.Application.Interfaces;
using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using HolBill.Domain.Exceptions;
using HolBill.Domain.Repositories;
using HolBill.Infrastructure.Services.Arca;
using HolBill.Infrastructure.Services.Pdf;
using HolBill.Infrastructure.Services.Email;
using HolBill.UnitTests.Helpers;
using AutoMapper;

namespace HolBill.UnitTests.Services;

public class ComprobanteServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IComprobanteRepository> _comprobanteRepositoryMock;
    private readonly Mock<IClienteRepository> _clienteRepositoryMock;
    private readonly Mock<IProductoRepository> _productoRepositoryMock;
    private readonly Mock<IPuntoVentaRepository> _puntoVentaRepositoryMock;
    private readonly Mock<ISecuenciaComprobanteRepository> _secuenciaRepositoryMock;
    private readonly Mock<IMonedaRepository> _monedaRepositoryMock;
    private readonly Mock<ICurrentUserService> _currentUserMock;
    private readonly Mock<ITenantService> _tenantServiceMock;
    private readonly Mock<IArcaFacturacionService> _arcaServiceMock;
    private readonly Mock<IPdfService> _pdfServiceMock;
    private readonly Mock<IEmailService> _emailServiceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly ComprobanteService _comprobanteService;

    public ComprobanteServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _comprobanteRepositoryMock = new Mock<IComprobanteRepository>();
        _clienteRepositoryMock = new Mock<IClienteRepository>();
        _productoRepositoryMock = new Mock<IProductoRepository>();
        _puntoVentaRepositoryMock = new Mock<IPuntoVentaRepository>();
        _secuenciaRepositoryMock = new Mock<ISecuenciaComprobanteRepository>();
        _monedaRepositoryMock = new Mock<IMonedaRepository>();
        _currentUserMock = new Mock<ICurrentUserService>();
        _tenantServiceMock = new Mock<ITenantService>();
        _arcaServiceMock = new Mock<IArcaFacturacionService>();
        _pdfServiceMock = new Mock<IPdfService>();
        _emailServiceMock = new Mock<IEmailService>();
        _mapperMock = new Mock<IMapper>();

        _unitOfWorkMock.Setup(u => u.Comprobantes).Returns(_comprobanteRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Clientes).Returns(_clienteRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Productos).Returns(_productoRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.PuntosVenta).Returns(_puntoVentaRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.SecuenciasComprobante).Returns(_secuenciaRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Monedas).Returns(_monedaRepositoryMock.Object);

        _currentUserMock.Setup(c => c.TenantId).Returns(TestDataHelper.TestTenantId);
        _currentUserMock.Setup(c => c.UserId).Returns(TestDataHelper.TestUserId);

        _comprobanteService = new ComprobanteService(
            _unitOfWorkMock.Object,
            _currentUserMock.Object,
            _tenantServiceMock.Object,
            _arcaServiceMock.Object,
            _pdfServiceMock.Object,
            _emailServiceMock.Object,
            _mapperMock.Object);
    }

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_ReturnsComprobantes()
    {
        // Arrange
        var comprobantes = new List<Comprobante>
        {
            CreateTestComprobante(TipoComprobante.FC, 1),
            CreateTestComprobante(TipoComprobante.FC, 2),
            CreateTestComprobante(TipoComprobante.FC, 3)
        };

        var request = new ComprobanteFilterRequest(null, null, null, null, null, 1, 20);

        _comprobanteRepositoryMock.Setup(r => r.GetFilteredAsync(
            TestDataHelper.TestTenantId,
            It.IsAny<Guid?>(),
            It.IsAny<TipoComprobante?>(),
            It.IsAny<EstadoComprobante?>(),
            It.IsAny<DateTime?>(),
            It.IsAny<DateTime?>(),
            It.IsAny<int>(),
            It.IsAny<int>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync((comprobantes, 3));

        _mapperMock.Setup(m => m.Map<IEnumerable<ComprobanteListDto>>(comprobantes))
            .Returns(comprobantes.Select(c => new ComprobanteListDto(
                c.Id,
                c.TipoComprobante.ToString(),
                c.NumeroComprobante,
                $"C 0001-{c.NumeroComprobante:D8}",
                c.Fecha,
                c.ClienteRazonSocial,
                c.Total,
                c.Estado.ToString(),
                c.CAE)));

        // Act
        var result = await _comprobanteService.GetAllAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Data.Should().HaveCount(3);
        result.Pagination.TotalCount.Should().Be(3);
    }

    [Fact]
    public async Task GetAllAsync_FiltersByCliente_ReturnsFilteredResults()
    {
        // Arrange
        var clienteId = Guid.NewGuid();
        var comprobantes = new List<Comprobante>
        {
            CreateTestComprobante(TipoComprobante.FC, 1)
        };

        var request = new ComprobanteFilterRequest(clienteId, null, null, null, null, 1, 20);

        _comprobanteRepositoryMock.Setup(r => r.GetFilteredAsync(
            TestDataHelper.TestTenantId,
            clienteId,
            It.IsAny<TipoComprobante?>(),
            It.IsAny<EstadoComprobante?>(),
            It.IsAny<DateTime?>(),
            It.IsAny<DateTime?>(),
            It.IsAny<int>(),
            It.IsAny<int>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync((comprobantes, 1));

        _mapperMock.Setup(m => m.Map<IEnumerable<ComprobanteListDto>>(comprobantes))
            .Returns(comprobantes.Select(c => new ComprobanteListDto(
                c.Id, c.TipoComprobante.ToString(), c.NumeroComprobante,
                $"C 0001-{c.NumeroComprobante:D8}", c.Fecha, c.ClienteRazonSocial,
                c.Total, c.Estado.ToString(), c.CAE)));

        // Act
        var result = await _comprobanteService.GetAllAsync(request);

        // Assert
        result.Data.Should().HaveCount(1);
    }

    #endregion

    #region GetByIdAsync Tests

    [Fact]
    public async Task GetByIdAsync_WhenExists_ReturnsComprobante()
    {
        // Arrange
        var comprobante = CreateTestComprobante(TipoComprobante.FC, 1);
        comprobante.Detalles = new List<ComprobanteDetalle>
        {
            new ComprobanteDetalle
            {
                Id = Guid.NewGuid(),
                Descripcion = "Producto Test",
                Cantidad = 2,
                PrecioUnitario = 1000m,
                Subtotal = 2000m,
                Total = 2000m
            }
        };

        var expectedDto = new ComprobanteDto(
            comprobante.Id,
            comprobante.TipoComprobante.ToString(),
            comprobante.NumeroComprobante,
            "C 0001-00000001",
            comprobante.Fecha,
            null,
            new ClienteSnapshotDto(
                comprobante.ClienteTipoDoc,
                comprobante.ClienteNumeroDoc,
                comprobante.ClienteRazonSocial,
                comprobante.ClienteCondicionIva.ToString(),
                comprobante.ClienteDomicilio),
            new List<ComprobanteDetalleDto>(),
            comprobante.Subtotal,
            comprobante.TotalIva,
            comprobante.Total,
            new MonedaDto(Guid.NewGuid(), "ARS", "Peso Argentino", "$"),
            comprobante.TipoCambio,
            comprobante.CAE,
            comprobante.CAEVencimiento,
            comprobante.Estado.ToString(),
            null,
            null,
            comprobante.CreatedAt);

        _comprobanteRepositoryMock.Setup(r => r.GetByIdWithDetailsAsync(comprobante.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(comprobante);
        _mapperMock.Setup(m => m.Map<ComprobanteDto>(comprobante)).Returns(expectedDto);

        // Act
        var result = await _comprobanteService.GetByIdAsync(comprobante.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(comprobante.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotExists_ThrowsNotFoundException()
    {
        // Arrange
        var id = Guid.NewGuid();
        _comprobanteRepositoryMock.Setup(r => r.GetByIdWithDetailsAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Comprobante?)null);

        // Act & Assert
        await _comprobanteService.Invoking(s => s.GetByIdAsync(id))
            .Should().ThrowAsync<NotFoundException>();
    }

    #endregion

    #region EmitirAsync Tests

    [Fact]
    public async Task EmitirAsync_WithValidData_EmitsComprobante()
    {
        // Arrange
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.CondicionIva = CondicionIva.MO; // Monotributista
        var cliente = TestDataHelper.CreateTestCliente(tenant.Id);
        cliente.CondicionIva = CondicionIva.CF; // Consumidor Final
        var producto = TestDataHelper.CreateTestProducto(tenant.Id);
        var puntoVenta = TestDataHelper.CreateTestPuntoVenta(tenant.Id);
        var moneda = TestDataHelper.CreateMonedaARS();
        var plan = TestDataHelper.CreateFreePlan();

        var request = new EmitirComprobanteRequest(
            puntoVenta.Id,
            cliente.Id,
            null,
            DateTime.Today,
            moneda.Id,
            1m,
            null,
            new List<DetalleRequest>
            {
                new DetalleRequest(producto.Id, null, 2, 1000m, 0, null, null)
            });

        var arcaResponse = new ResultadoEmision(
            Exitoso: true,
            CAE: "12345678901234",
            CAEVencimiento: DateTime.Today.AddDays(10),
            NumeroComprobante: 1,
            ErrorCodigo: null,
            ErrorMensaje: null);

        _tenantServiceMock.Setup(s => s.CanCreateComprobanteAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _tenantServiceMock.Setup(s => s.GetPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plan);

        _puntoVentaRepositoryMock.Setup(r => r.GetByIdAsync(puntoVenta.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(puntoVenta);
        _clienteRepositoryMock.Setup(r => r.GetByIdAsync(cliente.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);
        _productoRepositoryMock.Setup(r => r.GetByIdAsync(producto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(producto);
        _monedaRepositoryMock.Setup(r => r.GetByIdAsync(moneda.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(moneda);

        var tenantRepo = new Mock<ITenantRepository>();
        _unitOfWorkMock.Setup(u => u.Tenants).Returns(tenantRepo.Object);
        tenantRepo.Setup(r => r.GetByIdAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        _secuenciaRepositoryMock.Setup(r => r.GetNextNumberAsync(
            puntoVenta.Id, 
            TipoComprobante.FC, 
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _arcaServiceMock.Setup(s => s.EmitirComprobanteAsync(
            TestDataHelper.TestTenantId,
            It.IsAny<ComprobanteParaEmitir>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(arcaResponse);

        _pdfServiceMock.Setup(s => s.GenerarComprobantePdfAsync(
            It.IsAny<Comprobante>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync("/pdfs/comprobante.pdf");

        var expectedDto = new ComprobanteEmitidoDto(
            Guid.NewGuid(),
            "FC",
            1,
            "C 0001-00000001",
            DateTime.Today,
            2000m,
            "12345678901234",
            DateTime.Today.AddDays(10),
            "EMITIDA",
            "/pdfs/comprobante.pdf");

        _mapperMock.Setup(m => m.Map<ComprobanteEmitidoDto>(It.IsAny<Comprobante>()))
            .Returns(expectedDto);

        // Act
        var result = await _comprobanteService.EmitirAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.CAE.Should().Be("12345678901234");
        result.Estado.Should().Be("EMITIDA");
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
    }

    [Fact]
    public async Task EmitirAsync_WhenPlanLimitReached_ThrowsPlanLimitException()
    {
        // Arrange
        var request = new EmitirComprobanteRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            null,
            DateTime.Today,
            Guid.NewGuid(),
            1m,
            null,
            new List<DetalleRequest>());

        _tenantServiceMock.Setup(s => s.CanCreateComprobanteAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act & Assert
        await _comprobanteService.Invoking(s => s.EmitirAsync(request))
            .Should().ThrowAsync<PlanLimitException>()
            .WithMessage("*límite de facturas*");
    }

    [Fact]
    public async Task EmitirAsync_WhenArcaFails_SavesAsError()
    {
        // Arrange
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.CondicionIva = CondicionIva.MO;
        var cliente = TestDataHelper.CreateTestCliente(tenant.Id);
        var producto = TestDataHelper.CreateTestProducto(tenant.Id);
        var puntoVenta = TestDataHelper.CreateTestPuntoVenta(tenant.Id);
        var moneda = TestDataHelper.CreateMonedaARS();
        var plan = TestDataHelper.CreateFreePlan();

        var request = new EmitirComprobanteRequest(
            puntoVenta.Id,
            cliente.Id,
            null,
            DateTime.Today,
            moneda.Id,
            1m,
            null,
            new List<DetalleRequest>
            {
                new DetalleRequest(producto.Id, null, 1, 1000m, 0, null, null)
            });

        var arcaResponse = new ResultadoEmision(
            Exitoso: false,
            CAE: null,
            CAEVencimiento: null,
            NumeroComprobante: null,
            ErrorCodigo: "10048",
            ErrorMensaje: "Error de numeración");

        _tenantServiceMock.Setup(s => s.CanCreateComprobanteAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _tenantServiceMock.Setup(s => s.GetPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plan);

        _puntoVentaRepositoryMock.Setup(r => r.GetByIdAsync(puntoVenta.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(puntoVenta);
        _clienteRepositoryMock.Setup(r => r.GetByIdAsync(cliente.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);
        _productoRepositoryMock.Setup(r => r.GetByIdAsync(producto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(producto);
        _monedaRepositoryMock.Setup(r => r.GetByIdAsync(moneda.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(moneda);

        var tenantRepo = new Mock<ITenantRepository>();
        _unitOfWorkMock.Setup(u => u.Tenants).Returns(tenantRepo.Object);
        tenantRepo.Setup(r => r.GetByIdAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        _arcaServiceMock.Setup(s => s.EmitirComprobanteAsync(
            TestDataHelper.TestTenantId,
            It.IsAny<ComprobanteParaEmitir>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(arcaResponse);

        // Act & Assert
        await _comprobanteService.Invoking(s => s.EmitirAsync(request))
            .Should().ThrowAsync<DomainException>()
            .WithMessage("*ARCA*");
    }

    #endregion

    #region DeterminarTipoComprobante Tests

    [Theory]
    [InlineData(CondicionIva.RI, CondicionIva.RI, TipoComprobante.FA)]
    [InlineData(CondicionIva.RI, CondicionIva.MO, TipoComprobante.FB)]
    [InlineData(CondicionIva.RI, CondicionIva.CF, TipoComprobante.FB)]
    [InlineData(CondicionIva.RI, CondicionIva.EX, TipoComprobante.FB)]
    [InlineData(CondicionIva.MO, CondicionIva.RI, TipoComprobante.FC)]
    [InlineData(CondicionIva.MO, CondicionIva.MO, TipoComprobante.FC)]
    [InlineData(CondicionIva.MO, CondicionIva.CF, TipoComprobante.FC)]
    [InlineData(CondicionIva.EX, CondicionIva.RI, TipoComprobante.FC)]
    [InlineData(CondicionIva.EX, CondicionIva.CF, TipoComprobante.FC)]
    public void DeterminarTipoComprobante_ReturnsCorrectType(
        CondicionIva emisor, 
        CondicionIva receptor, 
        TipoComprobante expected)
    {
        // Act
        var result = ComprobanteService.DeterminarTipoComprobante(emisor, receptor);

        // Assert
        result.Should().Be(expected);
    }

    #endregion

    #region EnviarPorEmailAsync Tests

    [Fact]
    public async Task EnviarPorEmailAsync_WhenComprobanteEmitido_SendsEmail()
    {
        // Arrange
        var comprobante = CreateTestComprobante(TipoComprobante.FC, 1);
        comprobante.Estado = EstadoComprobante.EMITIDA;
        comprobante.PdfUrl = "/pdfs/comprobante.pdf";

        var request = new EnviarEmailRequest(null, null);

        _comprobanteRepositoryMock.Setup(r => r.GetByIdAsync(comprobante.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(comprobante);

        var cliente = TestDataHelper.CreateTestCliente(TestDataHelper.TestTenantId);
        cliente.Email = "cliente@example.com";
        _clienteRepositoryMock.Setup(r => r.GetByIdAsync(comprobante.ClienteId!.Value, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        // Act
        var result = await _comprobanteService.EnviarPorEmailAsync(comprobante.Id, request);

        // Assert
        result.Should().NotBeNull();
        result.Estado.Should().Be("ENVIADA");
        comprobante.Estado.Should().Be(EstadoComprobante.ENVIADA);
        _emailServiceMock.Verify(e => e.SendComprobanteEmailAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<Comprobante>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task EnviarPorEmailAsync_WhenBorrador_ThrowsValidationException()
    {
        // Arrange
        var comprobante = CreateTestComprobante(TipoComprobante.FC, 1);
        comprobante.Estado = EstadoComprobante.BORRADOR;

        _comprobanteRepositoryMock.Setup(r => r.GetByIdAsync(comprobante.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(comprobante);

        // Act & Assert
        await _comprobanteService.Invoking(s => s.EnviarPorEmailAsync(comprobante.Id, new EnviarEmailRequest(null, null)))
            .Should().ThrowAsync<ValidationException>()
            .WithMessage("*borrador*");
    }

    #endregion

    #region DeleteAsync Tests

    [Fact]
    public async Task DeleteAsync_WhenBorrador_DeletesComprobante()
    {
        // Arrange
        var comprobante = CreateTestComprobante(TipoComprobante.FC, null);
        comprobante.Estado = EstadoComprobante.BORRADOR;

        _comprobanteRepositoryMock.Setup(r => r.GetByIdAsync(comprobante.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(comprobante);

        // Act
        await _comprobanteService.DeleteAsync(comprobante.Id);

        // Assert
        _comprobanteRepositoryMock.Verify(r => r.DeleteAsync(comprobante, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenEmitida_ThrowsValidationException()
    {
        // Arrange
        var comprobante = CreateTestComprobante(TipoComprobante.FC, 1);
        comprobante.Estado = EstadoComprobante.EMITIDA;

        _comprobanteRepositoryMock.Setup(r => r.GetByIdAsync(comprobante.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(comprobante);

        // Act & Assert
        await _comprobanteService.Invoking(s => s.DeleteAsync(comprobante.Id))
            .Should().ThrowAsync<ValidationException>()
            .WithMessage("*emitido*");
    }

    #endregion

    #region Helper Methods

    private Comprobante CreateTestComprobante(TipoComprobante tipo, long? numero)
    {
        return new Comprobante
        {
            Id = Guid.NewGuid(),
            TenantId = TestDataHelper.TestTenantId,
            PuntoVentaId = Guid.NewGuid(),
            ClienteId = Guid.NewGuid(),
            TipoComprobante = tipo,
            NumeroComprobante = numero,
            Fecha = DateTime.Today,
            ClienteTipoDoc = "DNI",
            ClienteNumeroDoc = "12345678",
            ClienteRazonSocial = "Cliente Test",
            ClienteCondicionIva = CondicionIva.CF,
            MonedaId = Guid.NewGuid(),
            TipoCambio = 1m,
            Subtotal = 1000m,
            TotalIva = 0m,
            Total = 1000m,
            CAE = numero.HasValue ? "12345678901234" : null,
            CAEVencimiento = numero.HasValue ? DateTime.Today.AddDays(10) : null,
            Estado = numero.HasValue ? EstadoComprobante.EMITIDA : EstadoComprobante.BORRADOR,
            CreatedAt = DateTime.UtcNow
        };
    }

    #endregion
}
