using FluentAssertions;
using Moq;
using HolBill.Application.DTOs.Clientes;
using HolBill.Application.Interfaces;
using HolBill.Application.Services.Clientes;
using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using HolBill.Domain.Exceptions;
using HolBill.Domain.Repositories;
using HolBill.UnitTests.Helpers;
using AutoMapper;

namespace HolBill.UnitTests.Services;

public class ClienteServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IClienteRepository> _clienteRepositoryMock;
    private readonly Mock<ICurrentUserService> _currentUserMock;
    private readonly Mock<ITenantService> _tenantServiceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly ClienteService _sut;

    public ClienteServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _clienteRepositoryMock = new Mock<IClienteRepository>();
        _currentUserMock = new Mock<ICurrentUserService>();
        _tenantServiceMock = new Mock<ITenantService>();
        _mapperMock = new Mock<IMapper>();

        _unitOfWorkMock.Setup(x => x.Clientes).Returns(_clienteRepositoryMock.Object);

        _currentUserMock.Setup(x => x.TenantId).Returns(TestDataHelper.TestTenantId);
        _currentUserMock.Setup(x => x.UserId).Returns(TestDataHelper.TestUserId);

        _sut = new ClienteService(
            _unitOfWorkMock.Object,
            _currentUserMock.Object,
            _tenantServiceMock.Object,
            _mapperMock.Object);
    }

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_ReturnsClientesList_WhenClientesExist()
    {
        // Arrange
        var clientes = TestDataHelper.CreateClientesList(5, TestDataHelper.TestTenantId);
        var clienteDtos = clientes.Select(c => new ClienteDto(
            c.Id, c.TipoDocumento.ToString(), c.NumeroDocumento, c.RazonSocial,
            c.CondicionIva.ToString(), c.Domicilio, c.Email, c.Telefono,
            c.DescuentoPct, c.IsActive, c.CreatedAt, c.UpdatedAt)).ToList();

        var request = new ClienteFilterRequest(null, null, null, 1, 20);

        _clienteRepositoryMock
            .Setup(x => x.SearchAsync(
                TestDataHelper.TestTenantId, null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(clientes);

        _mapperMock
            .Setup(x => x.Map<IEnumerable<ClienteDto>>(clientes))
            .Returns(clienteDtos);

        // Act
        var result = await _sut.GetAllAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Data.Should().HaveCount(5);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmptyList_WhenNoClientesExist()
    {
        // Arrange
        var request = new ClienteFilterRequest(null, null, null, 1, 20);

        _clienteRepositoryMock
            .Setup(x => x.SearchAsync(
                TestDataHelper.TestTenantId, null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Cliente>());

        _mapperMock
            .Setup(x => x.Map<IEnumerable<ClienteDto>>(It.IsAny<IEnumerable<Cliente>>()))
            .Returns(new List<ClienteDto>());

        // Act
        var result = await _sut.GetAllAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Data.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllAsync_FiltersCorrectly_WhenSearchProvided()
    {
        // Arrange
        var searchTerm = "Test";
        var clientes = TestDataHelper.CreateClientesList(2, TestDataHelper.TestTenantId);
        var clienteDtos = clientes.Select(c => new ClienteDto(
            c.Id, c.TipoDocumento.ToString(), c.NumeroDocumento, c.RazonSocial,
            c.CondicionIva.ToString(), c.Domicilio, c.Email, c.Telefono,
            c.DescuentoPct, c.IsActive, c.CreatedAt, c.UpdatedAt)).ToList();

        var request = new ClienteFilterRequest(searchTerm, null, null, 1, 20);

        _clienteRepositoryMock
            .Setup(x => x.SearchAsync(
                TestDataHelper.TestTenantId, searchTerm, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(clientes);

        _mapperMock
            .Setup(x => x.Map<IEnumerable<ClienteDto>>(clientes))
            .Returns(clienteDtos);

        // Act
        var result = await _sut.GetAllAsync(request);

        // Assert
        result.Should().NotBeNull();
        _clienteRepositoryMock.Verify(
            x => x.SearchAsync(TestDataHelper.TestTenantId, searchTerm, null, null, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region GetByIdAsync Tests

    [Fact]
    public async Task GetByIdAsync_ReturnsCliente_WhenExists()
    {
        // Arrange
        var cliente = TestDataHelper.CreateTestCliente(TestDataHelper.TestTenantId);
        var clienteDto = new ClienteDto(
            cliente.Id, cliente.TipoDocumento.ToString(), cliente.NumeroDocumento,
            cliente.RazonSocial, cliente.CondicionIva.ToString(), cliente.Domicilio,
            cliente.Email, cliente.Telefono, cliente.DescuentoPct, cliente.IsActive,
            cliente.CreatedAt, cliente.UpdatedAt);

        _clienteRepositoryMock
            .Setup(x => x.GetByIdAsync(cliente.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        _mapperMock
            .Setup(x => x.Map<ClienteDto>(cliente))
            .Returns(clienteDto);

        // Act
        var result = await _sut.GetByIdAsync(cliente.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(cliente.Id);
        result.RazonSocial.Should().Be(cliente.RazonSocial);
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsNotFoundException_WhenClienteNotExists()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        _clienteRepositoryMock
            .Setup(x => x.GetByIdAsync(nonExistentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cliente?)null);

        // Act
        var act = async () => await _sut.GetByIdAsync(nonExistentId);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    #endregion

    #region CreateAsync Tests

    [Fact]
    public async Task CreateAsync_CreatesCliente_WhenValid()
    {
        // Arrange
        var plan = TestDataHelper.CreateFreePlan();
        var request = new CreateClienteRequest(
            "CUIT", "30112233445", "Nuevo Cliente SA", "RI",
            "Calle Nueva 123", "CABA", "Buenos Aires", "1000",
            "nuevo@cliente.com", "11-9999-0000", null, "Notas");

        var cliente = new Cliente
        {
            Id = Guid.NewGuid(),
            TenantId = TestDataHelper.TestTenantId,
            TipoDocumento = TipoDocumento.CUIT,
            NumeroDocumento = "30112233445",
            RazonSocial = "Nuevo Cliente SA",
            CondicionIva = CondicionIva.RI,
            CreatedAt = DateTime.UtcNow
        };

        var clienteDto = new ClienteDto(
            cliente.Id, "CUIT", "30112233445", "Nuevo Cliente SA", "RI",
            "Calle Nueva 123", "nuevo@cliente.com", "11-9999-0000",
            null, true, cliente.CreatedAt, null);

        _tenantServiceMock
            .Setup(x => x.GetPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plan);

        _clienteRepositoryMock
            .Setup(x => x.CountByTenantAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(5);

        _clienteRepositoryMock
            .Setup(x => x.ExisteDocumentoAsync(
                TestDataHelper.TestTenantId, "CUIT", "30112233445", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _mapperMock
            .Setup(x => x.Map<Cliente>(request))
            .Returns(cliente);

        _clienteRepositoryMock
            .Setup(x => x.AddAsync(cliente, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        _mapperMock
            .Setup(x => x.Map<ClienteDto>(cliente))
            .Returns(clienteDto);

        // Act
        var result = await _sut.CreateAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.RazonSocial.Should().Be("Nuevo Cliente SA");
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ThrowsPlanLimitException_WhenLimitReached()
    {
        // Arrange
        var plan = TestDataHelper.CreateFreePlan();
        var request = new CreateClienteRequest(
            "CUIT", "30112233445", "Nuevo Cliente SA", "RI",
            null, null, null, null, null, null, null, null);

        _tenantServiceMock
            .Setup(x => x.GetPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plan);

        _clienteRepositoryMock
            .Setup(x => x.CountByTenantAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plan.MaxClientes); // Ya en el límite

        // Act
        var act = async () => await _sut.CreateAsync(request);

        // Assert
        await act.Should().ThrowAsync<PlanLimitException>()
            .WithMessage("*límite de clientes*");
    }

    [Fact]
    public async Task CreateAsync_ThrowsValidationException_WhenDocumentoDuplicate()
    {
        // Arrange
        var plan = TestDataHelper.CreateFreePlan();
        var request = new CreateClienteRequest(
            "CUIT", "30112233445", "Nuevo Cliente SA", "RI",
            null, null, null, null, null, null, null, null);

        _tenantServiceMock
            .Setup(x => x.GetPlanAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plan);

        _clienteRepositoryMock
            .Setup(x => x.CountByTenantAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(5);

        _clienteRepositoryMock
            .Setup(x => x.ExisteDocumentoAsync(
                TestDataHelper.TestTenantId, "CUIT", "30112233445", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true); // Documento ya existe

        // Act
        var act = async () => await _sut.CreateAsync(request);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*documento*");
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_UpdatesCliente_WhenValid()
    {
        // Arrange
        var cliente = TestDataHelper.CreateTestCliente(TestDataHelper.TestTenantId);
        var request = new UpdateClienteRequest(
            "CUIT", cliente.NumeroDocumento, "Cliente Actualizado SA", "RI",
            "Nueva Direccion 789", "CABA", "Buenos Aires", "1001",
            "actualizado@cliente.com", "11-8888-7777", 5.0m, "Notas actualizadas");

        var clienteDto = new ClienteDto(
            cliente.Id, "CUIT", cliente.NumeroDocumento, "Cliente Actualizado SA", "RI",
            "Nueva Direccion 789", "actualizado@cliente.com", "11-8888-7777",
            5.0m, true, cliente.CreatedAt, DateTime.UtcNow);

        _clienteRepositoryMock
            .Setup(x => x.GetByIdAsync(cliente.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        _clienteRepositoryMock
            .Setup(x => x.ExisteDocumentoAsync(
                TestDataHelper.TestTenantId, "CUIT", cliente.NumeroDocumento, cliente.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _mapperMock
            .Setup(x => x.Map<ClienteDto>(cliente))
            .Returns(clienteDto);

        // Act
        var result = await _sut.UpdateAsync(cliente.Id, request);

        // Assert
        result.Should().NotBeNull();
        result.RazonSocial.Should().Be("Cliente Actualizado SA");
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ThrowsNotFoundException_WhenClienteNotExists()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var request = new UpdateClienteRequest(
            "CUIT", "30112233445", "Cliente SA", "RI",
            null, null, null, null, null, null, null, null);

        _clienteRepositoryMock
            .Setup(x => x.GetByIdAsync(nonExistentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cliente?)null);

        // Act
        var act = async () => await _sut.UpdateAsync(nonExistentId, request);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    #endregion

    #region ToggleActiveAsync Tests

    [Fact]
    public async Task ToggleActiveAsync_TogglesActive_WhenClienteExists()
    {
        // Arrange
        var cliente = TestDataHelper.CreateTestCliente(TestDataHelper.TestTenantId);
        cliente.IsActive = true;

        var clienteDto = new ClienteDto(
            cliente.Id, "CUIT", cliente.NumeroDocumento, cliente.RazonSocial, "RI",
            cliente.Domicilio, cliente.Email, cliente.Telefono,
            cliente.DescuentoPct, false, cliente.CreatedAt, DateTime.UtcNow);

        _clienteRepositoryMock
            .Setup(x => x.GetByIdAsync(cliente.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        _mapperMock
            .Setup(x => x.Map<ClienteDto>(cliente))
            .Returns(clienteDto);

        // Act
        var result = await _sut.ToggleActiveAsync(cliente.Id);

        // Assert
        result.Should().NotBeNull();
        cliente.IsActive.Should().BeFalse();
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region DeleteAsync Tests

    [Fact]
    public async Task DeleteAsync_DeletesPhysically_WhenNoComprobantes()
    {
        // Arrange
        var cliente = TestDataHelper.CreateTestCliente(TestDataHelper.TestTenantId);
        cliente.Comprobantes = new List<Comprobante>();

        _clienteRepositoryMock
            .Setup(x => x.GetByIdWithComprobantesAsync(cliente.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        // Act
        await _sut.DeleteAsync(cliente.Id);

        // Assert
        _clienteRepositoryMock.Verify(x => x.DeleteAsync(cliente, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_SoftDeletes_WhenHasComprobantes()
    {
        // Arrange
        var cliente = TestDataHelper.CreateTestCliente(TestDataHelper.TestTenantId);
        cliente.Comprobantes = new List<Comprobante> { new Comprobante { Id = Guid.NewGuid() } };

        _clienteRepositoryMock
            .Setup(x => x.GetByIdWithComprobantesAsync(cliente.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        // Act
        await _sut.DeleteAsync(cliente.Id);

        // Assert
        cliente.IsDeleted.Should().BeTrue();
        _clienteRepositoryMock.Verify(x => x.DeleteAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion
}
