using FluentAssertions;
using Moq;
using Xunit;
using HolBill.Application.Services.Tenants;
using HolBill.Application.DTOs.Tenants;
using HolBill.Application.Interfaces;
using HolBill.Domain.Entities;
using HolBill.Domain.Exceptions;
using HolBill.Domain.Repositories;
using HolBill.UnitTests.Helpers;
using AutoMapper;

namespace HolBill.UnitTests.Services;

public class TenantServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ITenantRepository> _tenantRepositoryMock;
    private readonly Mock<ICurrentUserService> _currentUserMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly TenantService _tenantService;

    public TenantServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _tenantRepositoryMock = new Mock<ITenantRepository>();
        _currentUserMock = new Mock<ICurrentUserService>();
        _mapperMock = new Mock<IMapper>();

        _unitOfWorkMock.Setup(u => u.Tenants).Returns(_tenantRepositoryMock.Object);

        _currentUserMock.Setup(c => c.TenantId).Returns(TestDataHelper.TestTenantId);
        _currentUserMock.Setup(c => c.UserId).Returns(TestDataHelper.TestUserId);

        _tenantService = new TenantService(
            _unitOfWorkMock.Object,
            _currentUserMock.Object,
            _mapperMock.Object);
    }

    #region GetAsync Tests

    [Fact]
    public async Task GetAsync_WhenTenantExists_ReturnsTenantDto()
    {
        // Arrange
        var tenant = TestDataHelper.CreateTestTenant();
        var plan = TestDataHelper.CreateFreePlan();
        tenant.Plan = plan;

        var expectedDto = new TenantDto(
            tenant.Id,
            tenant.Cuit,
            tenant.RazonSocial,
            tenant.NombreFantasia,
            tenant.CondicionIva.ToString(),
            tenant.Domicilio,
            tenant.Localidad,
            tenant.Provincia,
            tenant.CodigoPostal,
            tenant.Email,
            tenant.Telefono,
            tenant.FechaInicioActividades,
            tenant.Logo,
            new PlanInfoDto(plan.Codigo, plan.Nombre, plan.MaxClientes, plan.MaxProductos, plan.MaxFacturasMes));

        _tenantRepositoryMock.Setup(r => r.GetByIdWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _mapperMock.Setup(m => m.Map<TenantDto>(tenant)).Returns(expectedDto);

        // Act
        var result = await _tenantService.GetAsync();

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(tenant.Id);
        result.Cuit.Should().Be(tenant.Cuit);
        result.RazonSocial.Should().Be(tenant.RazonSocial);
    }

    [Fact]
    public async Task GetAsync_WhenTenantNotFound_ThrowsNotFoundException()
    {
        // Arrange
        _tenantRepositoryMock.Setup(r => r.GetByIdWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tenant?)null);

        // Act & Assert
        await _tenantService.Invoking(s => s.GetAsync())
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
            "11-9999-8888");

        var expectedDto = new TenantDto(
            tenant.Id,
            tenant.Cuit,
            request.RazonSocial,
            request.NombreFantasia,
            tenant.CondicionIva.ToString(),
            request.Domicilio,
            request.Localidad,
            request.Provincia,
            request.CodigoPostal,
            request.Email,
            request.Telefono,
            tenant.FechaInicioActividades,
            tenant.Logo,
            new PlanInfoDto(plan.Codigo, plan.Nombre, plan.MaxClientes, plan.MaxProductos, plan.MaxFacturasMes));

        _tenantRepositoryMock.Setup(r => r.GetByIdWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _mapperMock.Setup(m => m.Map<TenantDto>(It.IsAny<Tenant>())).Returns(expectedDto);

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
            null);

        _tenantRepositoryMock.Setup(r => r.GetByIdWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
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

        _tenantRepositoryMock.Setup(r => r.GetByIdWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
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
        _tenantRepositoryMock.Setup(r => r.GetByIdWithPlanAsync(nonExistentTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Tenant?)null);

        // Act & Assert
        await _tenantService.Invoking(s => s.GetPlanAsync(nonExistentTenantId))
            .Should().ThrowAsync<NotFoundException>();
    }

    #endregion

    #region GetLimitsUsageAsync Tests

    [Fact]
    public async Task GetLimitsUsageAsync_ReturnsCorrectUsage()
    {
        // Arrange
        var plan = TestDataHelper.CreateFreePlan();
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.Plan = plan;

        var clienteRepositoryMock = new Mock<IClienteRepository>();
        var productoRepositoryMock = new Mock<IProductoRepository>();
        var comprobanteRepositoryMock = new Mock<IComprobanteRepository>();

        _unitOfWorkMock.Setup(u => u.Clientes).Returns(clienteRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Productos).Returns(productoRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Comprobantes).Returns(comprobanteRepositoryMock.Object);

        _tenantRepositoryMock.Setup(r => r.GetByIdWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        clienteRepositoryMock.Setup(r => r.CountByTenantAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(15);
        productoRepositoryMock.Setup(r => r.CountByTenantAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(25);
        comprobanteRepositoryMock.Setup(r => r.CountByTenantCurrentMonthAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(10);

        // Act
        var result = await _tenantService.GetLimitsUsageAsync();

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

    #region UpdateLogoAsync Tests

    [Fact]
    public async Task UpdateLogoAsync_WithValidUrl_UpdatesLogo()
    {
        // Arrange
        var tenant = TestDataHelper.CreateTestTenant();
        var plan = TestDataHelper.CreateFreePlan();
        tenant.Plan = plan;
        var logoUrl = "https://storage.holbill.com/logos/tenant123.png";

        _tenantRepositoryMock.Setup(r => r.GetByIdWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        // Act
        await _tenantService.UpdateLogoAsync(logoUrl);

        // Assert
        tenant.Logo.Should().Be(logoUrl);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateLogoAsync_WithNull_ClearsLogo()
    {
        // Arrange
        var tenant = TestDataHelper.CreateTestTenant();
        var plan = TestDataHelper.CreateFreePlan();
        tenant.Plan = plan;
        tenant.Logo = "https://old-logo.com/logo.png";

        _tenantRepositoryMock.Setup(r => r.GetByIdWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        // Act
        await _tenantService.UpdateLogoAsync(null);

        // Assert
        tenant.Logo.Should().BeNull();
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region CanCreateCliente/Producto/Comprobante Tests

    [Fact]
    public async Task CanCreateClienteAsync_WhenUnderLimit_ReturnsTrue()
    {
        // Arrange
        var plan = TestDataHelper.CreateFreePlan(); // MaxClientes = 30
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.Plan = plan;

        var clienteRepositoryMock = new Mock<IClienteRepository>();
        _unitOfWorkMock.Setup(u => u.Clientes).Returns(clienteRepositoryMock.Object);

        _tenantRepositoryMock.Setup(r => r.GetByIdWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        clienteRepositoryMock.Setup(r => r.CountByTenantAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(25);

        // Act
        var result = await _tenantService.CanCreateClienteAsync();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task CanCreateClienteAsync_WhenAtLimit_ReturnsFalse()
    {
        // Arrange
        var plan = TestDataHelper.CreateFreePlan(); // MaxClientes = 30
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.Plan = plan;

        var clienteRepositoryMock = new Mock<IClienteRepository>();
        _unitOfWorkMock.Setup(u => u.Clientes).Returns(clienteRepositoryMock.Object);

        _tenantRepositoryMock.Setup(r => r.GetByIdWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        clienteRepositoryMock.Setup(r => r.CountByTenantAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(30);

        // Act
        var result = await _tenantService.CanCreateClienteAsync();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task CanCreateProductoAsync_WhenUnderLimit_ReturnsTrue()
    {
        // Arrange
        var plan = TestDataHelper.CreateFreePlan(); // MaxProductos = 50
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.Plan = plan;

        var productoRepositoryMock = new Mock<IProductoRepository>();
        _unitOfWorkMock.Setup(u => u.Productos).Returns(productoRepositoryMock.Object);

        _tenantRepositoryMock.Setup(r => r.GetByIdWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        productoRepositoryMock.Setup(r => r.CountByTenantAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(40);

        // Act
        var result = await _tenantService.CanCreateProductoAsync();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task CanCreateComprobanteAsync_WhenUnderLimit_ReturnsTrue()
    {
        // Arrange
        var plan = TestDataHelper.CreateFreePlan(); // MaxFacturasMes = 30
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.Plan = plan;

        var comprobanteRepositoryMock = new Mock<IComprobanteRepository>();
        _unitOfWorkMock.Setup(u => u.Comprobantes).Returns(comprobanteRepositoryMock.Object);

        _tenantRepositoryMock.Setup(r => r.GetByIdWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        comprobanteRepositoryMock.Setup(r => r.CountByTenantCurrentMonthAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(20);

        // Act
        var result = await _tenantService.CanCreateComprobanteAsync();

        // Assert
        result.Should().BeTrue();
    }

    #endregion

    #region HasFeature Tests

    [Fact]
    public async Task HasDescuentosFeatureAsync_WithFreePlan_ReturnsFalse()
    {
        // Arrange
        var plan = TestDataHelper.CreateFreePlan(); // PermiteDescuentos = false
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.Plan = plan;

        _tenantRepositoryMock.Setup(r => r.GetByIdWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        // Act
        var result = await _tenantService.HasDescuentosFeatureAsync();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task HasDescuentosFeatureAsync_WithProPlan_ReturnsTrue()
    {
        // Arrange
        var plan = TestDataHelper.CreateProPlan(); // PermiteDescuentos = true
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.Plan = plan;

        _tenantRepositoryMock.Setup(r => r.GetByIdWithPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);

        // Act
        var result = await _tenantService.HasDescuentosFeatureAsync();

        // Assert
        result.Should().BeTrue();
    }

    #endregion
}
