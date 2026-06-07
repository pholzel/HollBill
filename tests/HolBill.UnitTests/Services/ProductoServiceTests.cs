using FluentAssertions;
using Moq;
using Xunit;
using HolBill.Application.DTOs.Productos;
using HolBill.Application.Interfaces;
using HolBill.Application.Services.Productos;
using HolBill.Application.Services.Configuracion;
using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using HolBill.Domain.Exceptions;
using HolBill.Domain.Repositories;
using HolBill.UnitTests.Helpers;
using AutoMapper;

namespace HolBill.UnitTests.Services;

public class ProductoServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IProductoRepository> _productoRepositoryMock;
    private readonly Mock<IMonedaRepository> _monedaRepositoryMock;
    private readonly Mock<ICurrentUserService> _currentUserMock;
    private readonly Mock<ITenantService> _tenantServiceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<Microsoft.Extensions.Logging.ILogger<ProductoService>> _loggerMock;
    private readonly ProductoService _sut;

    public ProductoServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _productoRepositoryMock = new Mock<IProductoRepository>();
        _monedaRepositoryMock = new Mock<IMonedaRepository>();
        _currentUserMock = new Mock<ICurrentUserService>();
        _tenantServiceMock = new Mock<ITenantService>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<Microsoft.Extensions.Logging.ILogger<ProductoService>>();

        _unitOfWorkMock.Setup(x => x.Productos).Returns(_productoRepositoryMock.Object);
        _unitOfWorkMock.Setup(x => x.Monedas).Returns(_monedaRepositoryMock.Object);

        _currentUserMock.Setup(x => x.TenantId).Returns(TestDataHelper.TestTenantId);
        _currentUserMock.Setup(x => x.UserId).Returns(TestDataHelper.TestUserId);

        _sut = new ProductoService(
            _unitOfWorkMock.Object,
            _currentUserMock.Object,
            _tenantServiceMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);
    }

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_ReturnsProductosList_WhenProductosExist()
    {
        // Arrange
        var productos = TestDataHelper.CreateProductosList(5, TestDataHelper.TestTenantId);
        var moneda = TestDataHelper.CreateMonedaARS();

        var request = new ProductoFilterRequest
        {
            Search = null,
            Tipo = null,
            IsActive = null,
            Page = 1,
            PageSize = 20
        };

        _productoRepositoryMock
            .Setup(x => x.Query())
            .Returns(productos.AsQueryable());

        _monedaRepositoryMock
            .Setup(x => x.Query())
            .Returns(new List<Moneda> { moneda }.AsQueryable());

        // Act
        var result = await _sut.GetAllAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Data.Should().HaveCount(5);
    }

    [Fact]
    public async Task GetAllAsync_FiltersCorrectly_WhenTipoProvided()
    {
        // Arrange
        var productos = TestDataHelper.CreateProductosList(3, TestDataHelper.TestTenantId);
        productos.ForEach(p => p.Tipo = TipoProducto.S);
        var moneda = TestDataHelper.CreateMonedaARS();

        var request = new ProductoFilterRequest
        {
            Search = null,
            Tipo = "S",
            IsActive = null,
            Page = 1,
            PageSize = 20
        };

        _productoRepositoryMock
            .Setup(x => x.Query())
            .Returns(productos.AsQueryable());

        _monedaRepositoryMock
            .Setup(x => x.Query())
            .Returns(new List<Moneda> { moneda }.AsQueryable());

        // Act
        var result = await _sut.GetAllAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Data.Should().OnlyContain(p => p.Tipo == "Servicio");
    }

    #endregion

    #region GetByIdAsync Tests

    [Fact]
    public async Task GetByIdAsync_ReturnsProducto_WhenExists()
    {
        // Arrange
        var producto = TestDataHelper.CreateTestProducto(TestDataHelper.TestTenantId);
        var moneda = TestDataHelper.CreateMonedaARS();
        var productoDto = new ProductoDto
        {
            Id = producto.Id,
            Codigo = producto.Codigo,
            Descripcion = producto.Descripcion,
            Tipo = producto.Tipo.ToString(),
            PrecioUnitario = producto.PrecioUnitario,
            MonedaId = producto.MonedaId,
            MonedaCodigo = "ARS",
            UnidadMedida = producto.UnidadMedida.ToString(),
            AlicuotaIva = producto.AlicuotaIva,
            DescuentoPct = producto.DescuentoPct,
            IsActive = producto.IsActive,
            CreatedAt = producto.CreatedAt,
            UpdatedAt = producto.UpdatedAt
        };

        _productoRepositoryMock
            .Setup(x => x.GetByIdAsync(producto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(producto);

        _monedaRepositoryMock
            .Setup(x => x.GetByIdAsync(producto.MonedaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(moneda);

        _mapperMock
            .Setup(x => x.Map<ProductoDto>(producto))
            .Returns(productoDto);

        // Act
        var result = await _sut.GetByIdAsync(producto.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(producto.Id);
        result.Descripcion.Should().Be(producto.Descripcion);
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsNotFoundException_WhenProductoNotExists()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        _productoRepositoryMock
            .Setup(x => x.GetByIdAsync(nonExistentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Producto?)null);

        // Act
        var act = async () => await _sut.GetByIdAsync(nonExistentId);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    #endregion

    #region CreateAsync Tests

    [Fact]
    public async Task CreateAsync_CreatesProducto_WhenValid()
    {
        // Arrange
        var moneda = TestDataHelper.CreateMonedaARS();

        var request = new CreateProductoRequest
        {
            Codigo = "NUEVO-001",
            Descripcion = "Nuevo Producto",
            Tipo = "P",
            PrecioUnitario = 500.00m,
            MonedaId = moneda.Id,
            UnidadMedida = "UN",
            AlicuotaIva = 21.00m,
            DescuentoPct = null
        };

        var productoDto = new ProductoDto
        {
            Id = Guid.NewGuid(),
            Codigo = "NUEVO-001",
            Descripcion = "Nuevo Producto",
            Tipo = "P",
            PrecioUnitario = 500.00m,
            MonedaId = moneda.Id,
            MonedaCodigo = "ARS",
            UnidadMedida = "UN",
            AlicuotaIva = 21.00m,
            DescuentoPct = null,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null
        };

        _tenantServiceMock
            .Setup(x => x.CanAddProductoAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _productoRepositoryMock
            .Setup(x => x.ExisteCodigoAsync(
                TestDataHelper.TestTenantId, "NUEVO-001", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _monedaRepositoryMock
            .Setup(x => x.GetByIdAsync(moneda.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(moneda);

        _productoRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Producto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Producto p, CancellationToken ct) => p);

        _mapperMock
            .Setup(x => x.Map<ProductoDto>(It.IsAny<Producto>()))
            .Returns(productoDto);

        // Act
        var result = await _sut.CreateAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Codigo.Should().Be("NUEVO-001");
        result.Descripcion.Should().Be("Nuevo Producto");
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ThrowsPlanLimitException_WhenLimitReached()
    {
        // Arrange
        var plan = TestDataHelper.CreateFreePlan();
        var request = new CreateProductoRequest
        {
            Codigo = "NUEVO-001",
            Descripcion = "Nuevo Producto",
            Tipo = "P",
            PrecioUnitario = 500.00m,
            MonedaId = Guid.NewGuid(),
            UnidadMedida = "UN",
            AlicuotaIva = 21.00m,
            DescuentoPct = null
        };

        _tenantServiceMock
            .Setup(x => x.GetPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plan);

        _productoRepositoryMock
            .Setup(x => x.CountByTenantAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plan.MaxProductos); // Ya en el límite

        // Act
        var act = async () => await _sut.CreateAsync(request);

        // Assert
        await act.Should().ThrowAsync<PlanLimitException>()
            .WithMessage("*límite de productos*");
    }

    [Fact]
    public async Task CreateAsync_ThrowsValidationException_WhenCodigoDuplicate()
    {
        // Arrange
        var moneda = TestDataHelper.CreateMonedaARS();
        var request = new CreateProductoRequest
        {
            Codigo = "EXISTENTE-001",
            Descripcion = "Producto Duplicado",
            Tipo = "P",
            PrecioUnitario = 500.00m,
            MonedaId = moneda.Id,
            UnidadMedida = "UN",
            AlicuotaIva = 21.00m,
            DescuentoPct = null
        };

        _tenantServiceMock
            .Setup(x => x.CanAddProductoAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _productoRepositoryMock
            .Setup(x => x.ExisteCodigoAsync(
                TestDataHelper.TestTenantId, "EXISTENTE-001", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true); // Código ya existe

        // Act
        var act = async () => await _sut.CreateAsync(request);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*código*");
    }

    [Fact]
    public async Task CreateAsync_AllowsNullCodigo_WhenNotProvided()
    {
        // Arrange
        var moneda = TestDataHelper.CreateMonedaARS();
        var request = new CreateProductoRequest
        {
            Codigo = null,
            Descripcion = "Producto Sin Código",
            Tipo = "S",
            PrecioUnitario = 1000.00m,
            MonedaId = moneda.Id,
            UnidadMedida = "HS",
            AlicuotaIva = 21.00m,
            DescuentoPct = null
        };

        var productoDto = new ProductoDto
        {
            Id = Guid.NewGuid(),
            Codigo = null,
            Descripcion = "Producto Sin Código",
            Tipo = "S",
            PrecioUnitario = 1000.00m,
            MonedaId = moneda.Id,
            MonedaCodigo = "ARS",
            UnidadMedida = "HS",
            AlicuotaIva = 21.00m,
            DescuentoPct = null,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null
        };

        _tenantServiceMock
            .Setup(x => x.CanAddProductoAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _monedaRepositoryMock
            .Setup(x => x.GetByIdAsync(moneda.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(moneda);

        _productoRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Producto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Producto p, CancellationToken ct) => p);

        _mapperMock
            .Setup(x => x.Map<ProductoDto>(It.IsAny<Producto>()))
            .Returns(productoDto);

        // Act
        var result = await _sut.CreateAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Codigo.Should().BeNull();
        // No debe verificar duplicado de código si es null
        _productoRepositoryMock.Verify(
            x => x.ExisteCodigoAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_UpdatesProducto_WhenValid()
    {
        // Arrange
        var producto = TestDataHelper.CreateTestProducto(TestDataHelper.TestTenantId);
        var request = new UpdateProductoRequest
        {
            Codigo = "ACTUALIZADO-001",
            Descripcion = "Producto Actualizado",
            Tipo = "S",
            PrecioUnitario = 750.00m,
            MonedaId = producto.MonedaId,
            UnidadMedida = "HS",
            AlicuotaIva = 10.50m,
            DescuentoPct = 5.0m
        };

        var productoDto = new ProductoDto
        {
            Id = producto.Id,
            Codigo = "ACTUALIZADO-001",
            Descripcion = "Producto Actualizado",
            Tipo = "S",
            PrecioUnitario = 750.00m,
            MonedaId = producto.MonedaId,
            MonedaCodigo = "ARS",
            UnidadMedida = "HS",
            AlicuotaIva = 10.50m,
            DescuentoPct = 5.0m,
            IsActive = true,
            CreatedAt = producto.CreatedAt,
            UpdatedAt = DateTime.UtcNow
        };

        _productoRepositoryMock
            .Setup(x => x.GetByIdAsync(producto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(producto);

        _productoRepositoryMock
            .Setup(x => x.ExisteCodigoAsync(
                TestDataHelper.TestTenantId, "ACTUALIZADO-001", producto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _mapperMock
            .Setup(x => x.Map<ProductoDto>(producto))
            .Returns(productoDto);

        // Act
        var result = await _sut.UpdateAsync(producto.Id, request);

        // Assert
        result.Should().NotBeNull();
        result.Descripcion.Should().Be("Producto Actualizado");
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region ToggleActiveAsync Tests

    [Fact]
    public async Task ToggleActiveAsync_TogglesActive_WhenProductoExists()
    {
        // Arrange
        var producto = TestDataHelper.CreateTestProducto(TestDataHelper.TestTenantId);
        producto.IsActive = true;

        var productoDto = new ProductoDto
        {
            Id = producto.Id,
            Codigo = producto.Codigo,
            Descripcion = producto.Descripcion,
            Tipo = producto.Tipo.ToString(),
            PrecioUnitario = producto.PrecioUnitario,
            MonedaId = producto.MonedaId,
            MonedaCodigo = "ARS",
            UnidadMedida = producto.UnidadMedida.ToString(),
            AlicuotaIva = producto.AlicuotaIva,
            DescuentoPct = producto.DescuentoPct,
            IsActive = false,
            CreatedAt = producto.CreatedAt,
            UpdatedAt = DateTime.UtcNow
        };

        _productoRepositoryMock
            .Setup(x => x.GetByIdAsync(producto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(producto);

        _mapperMock
            .Setup(x => x.Map<ProductoDto>(producto))
            .Returns(productoDto);

        // Act
        var result = await _sut.ToggleActiveAsync(producto.Id);

        // Assert
        result.Should().NotBeNull();
        producto.IsActive.Should().BeFalse();
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region DeleteAsync Tests

    // TODO: Método obsoleto - reemplazar
    //[Fact]
    //public async Task DeleteAsync_DeletesPhysically_WhenNoDetalles()
    //{
    //    // Arrange
    //    var producto = TestDataHelper.CreateTestProducto(TestDataHelper.TestTenantId);
    //    producto.ComprobanteDetalles = new List<ComprobanteDetalle>();

    //    _productoRepositoryMock
    //        .Setup(x => x.GetByIdWithDetallesAsync(producto.Id, It.IsAny<CancellationToken>()))
    //        .ReturnsAsync(producto);

    //    // Act
    //    await _sut.DeleteAsync(producto.Id);

    //    // Assert
    //    _productoRepositoryMock.Verify(x => x.DeleteAsync(producto, It.IsAny<CancellationToken>()), Times.Once);
    //    _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    //}

    // TODO: Método obsoleto - reemplazar
    //[Fact]
    //public async Task DeleteAsync_SoftDeletes_WhenHasDetalles()
    //{
    //    // Arrange
    //    var producto = TestDataHelper.CreateTestProducto(TestDataHelper.TestTenantId);
    //    producto.ComprobanteDetalles = new List<ComprobanteDetalle>
    //    {
    //        new ComprobanteDetalle { Id = Guid.NewGuid() }
    //    };

    //    _productoRepositoryMock
    //        .Setup(x => x.GetByIdWithDetallesAsync(producto.Id, It.IsAny<CancellationToken>()))
    //        .ReturnsAsync(producto);

    //    // Act
    //    await _sut.DeleteAsync(producto.Id);

    //    // Assert
    //    producto.IsDeleted.Should().BeTrue();
    //    _productoRepositoryMock.Verify(x => x.DeleteAsync(It.IsAny<Producto>(), It.IsAny<CancellationToken>()), Times.Never);
    //    _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    //}

    #endregion

    #region GetDescuentosAsync Tests

    // TODO: Método obsoleto - reemplazar
    //[Fact]
    //public async Task GetDescuentosAsync_ReturnsDescuentos_WhenProductoExists()
    //{
    //    // Arrange
    //    var producto = TestDataHelper.CreateTestProducto(TestDataHelper.TestTenantId);
    //    var descuentos = new List<DescuentoCantidad>
    //    {
    //        new() { Id = Guid.NewGuid(), ProductoId = producto.Id, CantidadMinima = 5, DescuentoPct = 5 },
    //        new() { Id = Guid.NewGuid(), ProductoId = producto.Id, CantidadMinima = 10, DescuentoPct = 10 },
    //        new() { Id = Guid.NewGuid(), ProductoId = producto.Id, CantidadMinima = 20, DescuentoPct = 15 }
    //    };
    //    producto.DescuentosCantidad = descuentos;

    //    _productoRepositoryMock
    //        .Setup(x => x.GetByIdWithDescuentosAsync(producto.Id, It.IsAny<CancellationToken>()))
    //        .ReturnsAsync(producto);

    //    // Act
    //    var result = await _sut.GetDescuentosAsync(producto.Id);

    //    // Assert
    //    result.Should().HaveCount(3);
    //    result.Should().BeInAscendingOrder(d => d.CantidadMinima);
    //}

    #endregion
}
