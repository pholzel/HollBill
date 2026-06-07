using FluentAssertions;
using Moq;
using Xunit;
using HolBill.Application.Services.Configuracion;
using HolBill.Application.DTOs.Configuracion;
using HolBill.Application.Interfaces;
using HolBill.Application.Interfaces.External;
using HolBill.Domain.Entities;
using HolBill.Domain.Exceptions;
using HolBill.Domain.Repositories;
using HolBill.UnitTests.Helpers;
using Microsoft.Extensions.Logging;

namespace HolBill.UnitTests.Services;

public class TenantServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ITenantRepository> _tenantRepositoryMock;
    private readonly Mock<ICurrentUserService> _currentUserMock;
    private readonly Mock<IStorageService> _storageServiceMock;
    private readonly Mock<ILogger<TenantService>> _loggerMock;
    private readonly TenantService _tenantService;

    public TenantServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _tenantRepositoryMock = new Mock<ITenantRepository>();
        _currentUserMock = new Mock<ICurrentUserService>();
        _storageServiceMock = new Mock<IStorageService>();
        _loggerMock = new Mock<ILogger<TenantService>>();

        _unitOfWorkMock.Setup(u => u.Tenants).Returns(_tenantRepositoryMock.Object);

        _currentUserMock.Setup(c => c.TenantId).Returns(TestDataHelper.TestTenantId);
        _currentUserMock.Setup(c => c.UserId).Returns(TestDataHelper.TestUserId);

        _tenantService = new TenantService(
            _unitOfWorkMock.Object,
            _currentUserMock.Object,
            _storageServiceMock.Object,
            _loggerMock.Object);
    }

    #region GetCurrentAsync Tests

    [Fact]
    public async Task GetCurrentAsync_WhenTenantExists_ReturnsTenantDto()
    {
        // Arrange
        var tenant = TestDataHelper.CreateTestTenant();
        var plan = TestDataHelper.CreateFreePlan();
        tenant.Plan = plan;

        _tenantRepositoryMock.Setup(r => r.GetWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        // Act
        var result = await _tenantService.GetCurrentAsync();

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(tenant.Id);
        result.Cuit.Should().Be(tenant.Cuit);
        result.RazonSocial.Should().Be(tenant.RazonSocial);
        result.Plan.Should().NotBeNull();
        result.Plan!.Codigo.Should().Be(plan.Codigo);
    }

    [Fact]
    public async Task GetCurrentAsync_WhenTenantNotFound_ThrowsNotFoundException()
    {
        // Arrange
        _tenantRepositoryMock.Setup(r => r.GetWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tenant?)null);

        // Act & Assert
        await _tenantService.Invoking(s => s.GetCurrentAsync())
            .Should().ThrowAsync<NotFoundException>();
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_WithValidData_UpdatesTenant()
    {
        // Arrange
        var tenant = TestDataHelper.CreateTestTenant();
        var plan = TestDataHelper.CreateFreePlan();
        tenant.Plan = plan;

        var request = new UpdateTenantRequest(
            "Nueva Razón Social",
            "Nombre Fantasía",
            "Nuevo Domicilio 123",
            "Nueva Localidad",
            "Buenos Aires",
            "1234",
            "nuevo@email.com",
            "11-9999-8888",
            DateOnly.FromDateTime(DateTime.Now),
            null, // Logo
            null  // MonedaDefaultId
        );

        _tenantRepositoryMock.Setup(r => r.GetByIdAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _tenantRepositoryMock.Setup(r => r.GetWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        // Act
        var result = await _tenantService.UpdateAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.RazonSocial.Should().Be(request.RazonSocial);
        tenant.RazonSocial.Should().Be(request.RazonSocial);
        tenant.NombreFantasia.Should().Be(request.NombreFantasia);
        tenant.Domicilio.Should().Be(request.Domicilio);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenTenantNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var request = new UpdateTenantRequest(
            "Nueva Razón Social",
            null,
            "Nuevo Domicilio",
            null,
            null,
            null,
            null,
            null,
            DateOnly.FromDateTime(DateTime.Now),
            null,
            null
        );

        _tenantRepositoryMock.Setup(r => r.GetByIdAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tenant?)null);

        // Act & Assert
        await _tenantService.Invoking(s => s.UpdateAsync(request))
            .Should().ThrowAsync<NotFoundException>();
    }

    #endregion

    #region GetPlanAsync Tests

    [Fact]
    public async Task GetPlanAsync_WhenTenantExists_ReturnsPlanLimit()
    {
        // Arrange
        var plan = TestDataHelper.CreateFreePlan();
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.Plan = plan;

        _tenantRepositoryMock.Setup(r => r.GetWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        // Act
        var result = await _tenantService.GetPlanAsync(TestDataHelper.TestTenantId);

        // Assert
        result.Should().NotBeNull();
        result.Codigo.Should().Be("FREE");
        result.MaxClientes.Should().Be(30);
        result.MaxProductos.Should().Be(50);
        result.MaxFacturasMes.Should().Be(30);
    }

    [Fact]
    public async Task GetPlanAsync_WhenTenantNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var nonExistentTenantId = Guid.NewGuid();
        _tenantRepositoryMock.Setup(r => r.GetWithPlanAsync(nonExistentTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tenant?)null);

        // Act & Assert
        await _tenantService.Invoking(s => s.GetPlanAsync(nonExistentTenantId))
            .Should().ThrowAsync<NotFoundException>();
    }

    #endregion

    #region GetLimitesAsync Tests

    [Fact]
    public async Task GetLimitesAsync_ReturnsCorrectUsage()
    {
        // Arrange
        var plan = TestDataHelper.CreateFreePlan();
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.Plan = plan;

        var clienteRepositoryMock = new Mock<IClienteRepository>();
        var productoRepositoryMock = new Mock<IProductoRepository>();
        var comprobanteRepositoryMock = new Mock<IComprobanteRepository>();
        var puntoVentaRepositoryMock = new Mock<IPuntoVentaRepository>();
        var userRepositoryMock = new Mock<IUserRepository>();

        _unitOfWorkMock.Setup(u => u.Clientes).Returns(clienteRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Productos).Returns(productoRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Comprobantes).Returns(comprobanteRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.PuntosVenta).Returns(puntoVentaRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Users).Returns(userRepositoryMock.Object);

        _tenantRepositoryMock.Setup(r => r.GetWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        clienteRepositoryMock.Setup(r => r.CountByTenantAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(15);
        productoRepositoryMock.Setup(r => r.CountByTenantAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(25);
        comprobanteRepositoryMock.Setup(r => r.CountByTenantMesAsync(TestDataHelper.TestTenantId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(10);
        puntoVentaRepositoryMock.Setup(r => r.CountByTenantAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        userRepositoryMock.Setup(r => r.CountByTenantAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _tenantService.GetLimitesAsync();

        // Assert
        result.Should().NotBeNull();
        result.ClientesUsados.Should().Be(15);
        result.ClientesMax.Should().Be(30);
        result.ProductosUsados.Should().Be(25);
        result.ProductosMax.Should().Be(50);
        result.FacturasUsadas.Should().Be(10);
        result.FacturasMax.Should().Be(30);
    }

    #endregion

    // TODO: UpdateLogoAsync ya no existe como método separado - ahora es parte de UpdateAsync con ProcessLogoAsync privado
    // Se maneja el logo mediante el campo Logo del UpdateTenantRequest que acepta Base64 o URL

    #region CanAdd Tests

    [Fact]
    public async Task CanAddClienteAsync_WhenUnderLimit_ReturnsTrue()
    {
        // Arrange
        var plan = TestDataHelper.CreateFreePlan(); // MaxClientes = 30
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.Plan = plan;

        var clienteRepositoryMock = new Mock<IClienteRepository>();
        _unitOfWorkMock.Setup(u => u.Clientes).Returns(clienteRepositoryMock.Object);

        _tenantRepositoryMock.Setup(r => r.GetWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        clienteRepositoryMock.Setup(r => r.CountByTenantAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(25);

        // Act
        var result = await _tenantService.CanAddClienteAsync(TestDataHelper.TestTenantId);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task CanAddClienteAsync_WhenAtLimit_ReturnsFalse()
    {
        // Arrange
        var plan = TestDataHelper.CreateFreePlan(); // MaxClientes = 30
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.Plan = plan;

        var clienteRepositoryMock = new Mock<IClienteRepository>();
        _unitOfWorkMock.Setup(u => u.Clientes).Returns(clienteRepositoryMock.Object);

        _tenantRepositoryMock.Setup(r => r.GetWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        clienteRepositoryMock.Setup(r => r.CountByTenantAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(30);

        // Act
        var result = await _tenantService.CanAddClienteAsync(TestDataHelper.TestTenantId);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task CanAddProductoAsync_WhenUnderLimit_ReturnsTrue()
    {
        // Arrange
        var plan = TestDataHelper.CreateFreePlan(); // MaxProductos = 50
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.Plan = plan;

        var productoRepositoryMock = new Mock<IProductoRepository>();
        _unitOfWorkMock.Setup(u => u.Productos).Returns(productoRepositoryMock.Object);

        _tenantRepositoryMock.Setup(r => r.GetWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        productoRepositoryMock.Setup(r => r.CountByTenantAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(40);

        // Act
        var result = await _tenantService.CanAddProductoAsync(TestDataHelper.TestTenantId);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task CanAddComprobanteAsync_WhenUnderLimit_ReturnsTrue()
    {
        // Arrange
        var plan = TestDataHelper.CreateFreePlan(); // MaxFacturasMes = 30
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.Plan = plan;

        var comprobanteRepositoryMock = new Mock<IComprobanteRepository>();
        _unitOfWorkMock.Setup(u => u.Comprobantes).Returns(comprobanteRepositoryMock.Object);

        _tenantRepositoryMock.Setup(r => r.GetWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        comprobanteRepositoryMock.Setup(r => r.CountByTenantMesAsync(TestDataHelper.TestTenantId, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(20);

        // Act
        var result = await _tenantService.CanAddComprobanteAsync(TestDataHelper.TestTenantId);

        // Assert
        result.Should().BeTrue();
    }

    #endregion

    #region PermiteFeatures Tests

    [Fact]
    public async Task PermiteDescuentosAsync_WithFreePlan_ReturnsFalse()
    {
        // Arrange
        var plan = TestDataHelper.CreateFreePlan(); // PermiteDescuentos = false
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.Plan = plan;

        _tenantRepositoryMock.Setup(r => r.GetWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        // Act
        var result = await _tenantService.PermiteDescuentosAsync(TestDataHelper.TestTenantId);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task PermiteDescuentosAsync_WithProPlan_ReturnsTrue()
    {
        // Arrange
        var plan = TestDataHelper.CreateProPlan(); // PermiteDescuentos = true
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.Plan = plan;

        _tenantRepositoryMock.Setup(r => r.GetWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        // Act
        var result = await _tenantService.PermiteDescuentosAsync(TestDataHelper.TestTenantId);

        // Assert
        result.Should().BeTrue();
    }

    #endregion
}
