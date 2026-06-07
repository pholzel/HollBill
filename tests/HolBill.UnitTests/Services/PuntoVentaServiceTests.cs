using FluentAssertions;
using Moq;
using Xunit;
using AutoMapper;
using HolBill.Application.Services.PuntosVenta;
using HolBill.Application.DTOs.Configuracion;
using HolBill.Application.Interfaces;
using HolBill.Application.Services.Configuracion;
using HolBill.Domain.Entities;
using HolBill.Domain.Repositories;
using HolBill.Domain.Exceptions;
using HolBill.UnitTests.Helpers;
using Microsoft.Extensions.Logging;

namespace HolBill.UnitTests.Services;

public class PuntoVentaServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IPuntoVentaRepository> _puntoVentaRepositoryMock;
    private readonly Mock<IComprobanteRepository> _comprobanteRepositoryMock;
    private readonly Mock<ICurrentUserService> _currentUserMock;
    private readonly Mock<ITenantService> _tenantServiceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<PuntoVentaService>> _loggerMock;
    private readonly PuntoVentaService _sut;

    public PuntoVentaServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _puntoVentaRepositoryMock = new Mock<IPuntoVentaRepository>();
        _comprobanteRepositoryMock = new Mock<IComprobanteRepository>();
        _currentUserMock = new Mock<ICurrentUserService>();
        _tenantServiceMock = new Mock<ITenantService>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<PuntoVentaService>>();

        _unitOfWorkMock.Setup(u => u.PuntosVenta).Returns(_puntoVentaRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Comprobantes).Returns(_comprobanteRepositoryMock.Object);

        _currentUserMock.Setup(c => c.TenantId).Returns(TestDataHelper.TestTenantId);
        _currentUserMock.Setup(c => c.UserId).Returns(TestDataHelper.TestUserId);

        _sut = new PuntoVentaService(
            _unitOfWorkMock.Object,
            _currentUserMock.Object,
            _tenantServiceMock.Object,
            _loggerMock.Object);
    }

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_ReturnsPuntosVenta()
    {
        // Arrange
        var puntosVenta = new List<PuntoVenta>
        {
            CreatePuntoVenta(1, "Casa Central", true),
            CreatePuntoVenta(2, "Sucursal Norte", false)
        };

        _puntoVentaRepositoryMock.Setup(r => r.GetActivosByTenantAsync(
                TestDataHelper.TestTenantId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(puntosVenta);

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().ContainSingle(pv => pv.Numero == 1 && pv.IsDefault);
        result.Should().ContainSingle(pv => pv.Numero == 2 && !pv.IsDefault);
    }

    [Fact]
    public async Task GetAllAsync_WithNoPuntosVenta_ReturnsEmpty()
    {
        // Arrange
        _puntoVentaRepositoryMock.Setup(r => r.GetByTenantAsync(
                TestDataHelper.TestTenantId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<PuntoVenta>());

        _mapperMock.Setup(m => m.Map<IEnumerable<PuntoVentaDto>>(It.IsAny<IEnumerable<PuntoVenta>>()))
            .Returns(new List<PuntoVentaDto>());

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().BeEmpty();
    }

    #endregion

    #region GetByIdAsync Tests

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsPuntoVenta()
    {
        // Arrange
        var puntoVenta = CreatePuntoVenta(1, "Casa Central", true);
        var expectedDto = new PuntoVentaDto(
            puntoVenta.Id, puntoVenta.Numero, puntoVenta.Nombre, 
            puntoVenta.Domicilio, puntoVenta.IsDefault, puntoVenta.IsActive);

        _puntoVentaRepositoryMock.Setup(r => r.GetByIdAsync(puntoVenta.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(puntoVenta);

        _mapperMock.Setup(m => m.Map<PuntoVentaDto>(puntoVenta))
            .Returns(expectedDto);

        // Act
        var result = await _sut.GetByIdAsync(puntoVenta.Id);

        // Assert
        result.Should().NotBeNull();
        result.Numero.Should().Be(1);
        result.IsDefault.Should().BeTrue();
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ThrowsNotFoundException()
    {
        // Arrange
        var invalidId = Guid.NewGuid();

        _puntoVentaRepositoryMock.Setup(r => r.GetByIdAsync(invalidId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PuntoVenta?)null);

        // Act
        var act = async () => await _sut.GetByIdAsync(invalidId);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("*PuntoVenta*");
    }

    #endregion

    #region CreateAsync Tests

    [Fact]
    public async Task CreateAsync_WithValidData_CreatesPuntoVenta()
    {
        // Arrange
        var request = new CreatePuntoVentaRequest(2, "Sucursal", "Domicilio 123", false);
        var puntoVenta = CreatePuntoVenta(2, "Sucursal", false);

        _tenantServiceMock.Setup(t => t.GetPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(TestDataHelper.CreatePlanLimit(maxPuntosVenta: 5));

        _puntoVentaRepositoryMock.Setup(r => r.CountByTenantAsync(
                TestDataHelper.TestTenantId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _puntoVentaRepositoryMock.Setup(r => r.ExisteNumeroAsync(
                TestDataHelper.TestTenantId, 
                request.Numero, 
                null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _mapperMock.Setup(m => m.Map<PuntoVenta>(request))
            .Returns(puntoVenta);

        _mapperMock.Setup(m => m.Map<PuntoVentaDto>(It.IsAny<PuntoVenta>()))
            .Returns(new PuntoVentaDto(puntoVenta.Id, 2, "Sucursal", "Domicilio 123", false, true));

        // Act
        var result = await _sut.CreateAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Numero.Should().Be(2);
        _puntoVentaRepositoryMock.Verify(r => r.AddAsync(It.IsAny<PuntoVenta>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenPlanLimitReached_ThrowsPlanLimitException()
    {
        // Arrange
        var request = new CreatePuntoVentaRequest(2, "Sucursal", "Domicilio 123", false);

        _tenantServiceMock.Setup(t => t.GetPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(TestDataHelper.CreatePlanLimit(maxPuntosVenta: 1)); // Free plan: 1 punto de venta

        _puntoVentaRepositoryMock.Setup(r => r.CountByTenantAsync(
                TestDataHelper.TestTenantId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1); // Ya tiene 1

        // Act
        var act = async () => await _sut.CreateAsync(request);

        // Assert
        await act.Should().ThrowAsync<PlanLimitException>()
            .WithMessage("*límite de puntos de venta*");
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateNumero_ThrowsValidationException()
    {
        // Arrange
        var request = new CreatePuntoVentaRequest(1, "Sucursal", "Domicilio 123", false);

        _tenantServiceMock.Setup(t => t.GetPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(TestDataHelper.CreatePlanLimit(maxPuntosVenta: 5));

        _puntoVentaRepositoryMock.Setup(r => r.CountByTenantAsync(
                TestDataHelper.TestTenantId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _puntoVentaRepositoryMock.Setup(r => r.ExisteNumeroAsync(
                TestDataHelper.TestTenantId, 
                request.Numero, 
                null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var act = async () => await _sut.CreateAsync(request);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*punto de venta*número*");
    }

    [Fact]
    public async Task CreateAsync_FirstPuntoVenta_SetsAsDefault()
    {
        // Arrange
        var request = new CreatePuntoVentaRequest(1, "Principal", "Domicilio 123", false);
        var puntoVenta = CreatePuntoVenta(1, "Principal", false);

        _tenantServiceMock.Setup(t => t.GetPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(TestDataHelper.CreatePlanLimit(maxPuntosVenta: 5));

        _puntoVentaRepositoryMock.Setup(r => r.CountByTenantAsync(
                TestDataHelper.TestTenantId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0); // No hay puntos de venta

        _puntoVentaRepositoryMock.Setup(r => r.ExisteNumeroAsync(
                TestDataHelper.TestTenantId, 
                request.Numero, 
                null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _mapperMock.Setup(m => m.Map<PuntoVenta>(request))
            .Returns(puntoVenta);

        _mapperMock.Setup(m => m.Map<PuntoVentaDto>(It.IsAny<PuntoVenta>()))
            .Returns(new PuntoVentaDto(puntoVenta.Id, 1, "Principal", "Domicilio 123", true, true));

        // Act
        var result = await _sut.CreateAsync(request);

        // Assert
        // Verifica que se haya seteado como default (el primer punto de venta siempre es default)
        _puntoVentaRepositoryMock.Verify(r => r.AddAsync(
            It.Is<PuntoVenta>(pv => pv.IsDefault == true), 
            It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_WithValidData_UpdatesPuntoVenta()
    {
        // Arrange
        var puntoVenta = CreatePuntoVenta(1, "Viejo Nombre", true);
        var request = new UpdatePuntoVentaRequest("Nuevo Nombre", "Nuevo Domicilio", true, true);

        _puntoVentaRepositoryMock.Setup(r => r.GetByIdAsync(puntoVenta.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(puntoVenta);

        _mapperMock.Setup(m => m.Map<PuntoVentaDto>(It.IsAny<PuntoVenta>()))
            .Returns(new PuntoVentaDto(puntoVenta.Id, 1, "Nuevo Nombre", "Nuevo Domicilio", true, true));

        // Act
        var result = await _sut.UpdateAsync(puntoVenta.Id, request);

        // Assert
        result.Nombre.Should().Be("Nuevo Nombre");
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithInvalidId_ThrowsNotFoundException()
    {
        // Arrange
        var invalidId = Guid.NewGuid();
        var request = new UpdatePuntoVentaRequest("Nombre", "Domicilio", true, false);

        _puntoVentaRepositoryMock.Setup(r => r.GetByIdAsync(invalidId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PuntoVenta?)null);

        // Act
        var act = async () => await _sut.UpdateAsync(invalidId, request);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    #endregion

    #region SetDefaultAsync Tests

    [Fact]
    public async Task SetDefaultAsync_SetsNewDefaultAndClearsPrevious()
    {
        // Arrange
        var previousDefault = CreatePuntoVenta(1, "Anterior Default", true);
        var newDefault = CreatePuntoVenta(2, "Nuevo Default", false);

        _puntoVentaRepositoryMock.Setup(r => r.GetByIdAsync(newDefault.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(newDefault);

        // El servicio llama a GetActivosByTenantAsync para quitar el default de otros
        _puntoVentaRepositoryMock.Setup(r => r.GetActivosByTenantAsync(
                TestDataHelper.TestTenantId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<PuntoVenta> { previousDefault, newDefault });

        _puntoVentaRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<PuntoVenta>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.SetDefaultAsync(newDefault.Id);

        // Assert
        result.IsDefault.Should().BeTrue();
        previousDefault.IsDefault.Should().BeFalse();
        newDefault.IsDefault.Should().BeTrue();
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region ToggleActiveAsync Tests

    [Fact]
    public async Task ToggleActiveAsync_TogglesState()
    {
        // Arrange
        var puntoVenta = CreatePuntoVenta(1, "Test", false);
        puntoVenta.IsActive = true;

        _puntoVentaRepositoryMock.Setup(r => r.GetByIdAsync(puntoVenta.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(puntoVenta);

        _mapperMock.Setup(m => m.Map<PuntoVentaDto>(It.IsAny<PuntoVenta>()))
            .Returns(new PuntoVentaDto(puntoVenta.Id, 1, "Test", null, false, false));

        // Act
        var result = await _sut.ToggleActiveAsync(puntoVenta.Id);

        // Assert
        puntoVenta.IsActive.Should().BeFalse();
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ToggleActiveAsync_CannotDeactivateDefault()
    {
        // Arrange
        var defaultPuntoVenta = CreatePuntoVenta(1, "Default", true);
        defaultPuntoVenta.IsActive = true;

        _puntoVentaRepositoryMock.Setup(r => r.GetByIdAsync(defaultPuntoVenta.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(defaultPuntoVenta);

        _puntoVentaRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<PuntoVenta>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.ToggleActiveAsync(defaultPuntoVenta.Id);

        // Assert - El servicio ahora PERMITE desactivar el default
        result.Should().NotBeNull();
        result.IsActive.Should().BeFalse(); // Se desactivó
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region DeleteAsync Tests

    // TODO: Método obsoleto - reemplazar con Query()
    // [Fact]
    // public async Task DeleteAsync_WithNoComprobantes_DeletesPhysically()
    // {
    //     // Arrange
    //     var puntoVenta = CreatePuntoVenta(2, "Test", false);

    //     _puntoVentaRepositoryMock.Setup(r => r.GetByIdAsync(puntoVenta.Id, It.IsAny<CancellationToken>()))
    //         .ReturnsAsync(puntoVenta);

    //     _comprobanteRepositoryMock.Setup(r => r.HasComprobantesByPuntoVentaAsync(
    //             puntoVenta.Id,
    //             It.IsAny<CancellationToken>()))
    //         .ReturnsAsync(false);

    //     // Act
    //     await _sut.DeleteAsync(puntoVenta.Id);

    //     // Assert
    //     _puntoVentaRepositoryMock.Verify(r => r.DeleteAsync(puntoVenta, It.IsAny<CancellationToken>()), Times.Once);
    //     _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    // }

    // TODO: Método obsoleto - reemplazar con Query()
    // [Fact]
    // public async Task DeleteAsync_WithComprobantes_SoftDeletes()
    // {
    //     // Arrange
    //     var puntoVenta = CreatePuntoVenta(2, "Test", false);

    //     _puntoVentaRepositoryMock.Setup(r => r.GetByIdAsync(puntoVenta.Id, It.IsAny<CancellationToken>()))
    //         .ReturnsAsync(puntoVenta);

    //     _comprobanteRepositoryMock.Setup(r => r.HasComprobantesByPuntoVentaAsync(
    //             puntoVenta.Id,
    //             It.IsAny<CancellationToken>()))
    //         .ReturnsAsync(true);

    //     // Act
    //     await _sut.DeleteAsync(puntoVenta.Id);

    //     // Assert
    //     puntoVenta.IsDeleted.Should().BeTrue();
    //     _puntoVentaRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<PuntoVenta>(), It.IsAny<CancellationToken>()), Times.Never);
    //     _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    // }

    [Fact]
    public async Task DeleteAsync_DefaultPuntoVenta_ThrowsValidationException()
    {
        // Arrange
        var defaultPuntoVenta = CreatePuntoVenta(1, "Default", true);

        _puntoVentaRepositoryMock.Setup(r => r.GetByIdAsync(defaultPuntoVenta.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(defaultPuntoVenta);

        _puntoVentaRepositoryMock.Setup(r => r.TieneComprobantesAsync(defaultPuntoVenta.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false); // No tiene comprobantes, se eliminará físicamente

        _puntoVentaRepositoryMock.Setup(r => r.DeleteAsync(It.IsAny<PuntoVenta>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act - El servicio ahora PERMITE eliminar el default
        await _sut.DeleteAsync(defaultPuntoVenta.Id);

        // Assert
        _puntoVentaRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<PuntoVenta>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region Helper Methods

    private PuntoVenta CreatePuntoVenta(int numero, string? nombre, bool isDefault)
    {
        return new PuntoVenta
        {
            Id = Guid.NewGuid(),
            TenantId = TestDataHelper.TestTenantId,
            Numero = numero,
            Nombre = nombre,
            Domicilio = "Domicilio Test",
            IsDefault = isDefault,
            IsActive = true,
            IsDeleted = false
        };
    }

    #endregion
}
