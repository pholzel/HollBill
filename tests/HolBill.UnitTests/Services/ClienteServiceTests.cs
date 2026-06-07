using FluentAssertions;
using Moq;
using Xunit;
using HolBill.Application.DTOs.Clientes;
using HolBill.Application.Interfaces;
using HolBill.Application.Services.Clientes;
using HolBill.Application.Services.Configuracion;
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
    private readonly Mock<Microsoft.Extensions.Logging.ILogger<ClienteService>> _loggerMock;
    private readonly ClienteService _sut;

    public ClienteServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _clienteRepositoryMock = new Mock<IClienteRepository>();
        _currentUserMock = new Mock<ICurrentUserService>();
        _tenantServiceMock = new Mock<ITenantService>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<Microsoft.Extensions.Logging.ILogger<ClienteService>>();

        _unitOfWorkMock.Setup(x => x.Clientes).Returns(_clienteRepositoryMock.Object);

        _currentUserMock.Setup(x => x.TenantId).Returns(TestDataHelper.TestTenantId);
        _currentUserMock.Setup(x => x.UserId).Returns(TestDataHelper.TestUserId);

        _sut = new ClienteService(
            _unitOfWorkMock.Object,
            _currentUserMock.Object,
            _tenantServiceMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);
    }

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_ReturnsClientesList_WhenClientesExist()
    {
        // Arrange
        var clientes = TestDataHelper.CreateClientesList(5, TestDataHelper.TestTenantId);
        var clienteDtos = clientes.Select(c => new ClienteListDto
        {
            Id = c.Id,
            TipoDocumento = c.TipoDocumento.ToString(),
            NumeroDocumento = c.NumeroDocumento,
            RazonSocial = c.RazonSocial,
            CondicionIva = c.CondicionIva.ToString(),
            Email = c.Email,
            Telefono = c.Telefono,
            IsActive = c.IsActive
        }).ToList();

        var request = new ClienteFilterRequest
        {
            Search = null,
            CondicionIva = null,
            IsActive = null,
            Page = 1,
            PageSize = 20
        };

        _clienteRepositoryMock
            .Setup(x => x.Query())
            .Returns(clientes.AsQueryable());

        _mapperMock
            .Setup(x => x.Map<List<ClienteListDto>>(It.IsAny<List<Cliente>>()))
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
        var request = new ClienteFilterRequest
        {
            Search = null,
            CondicionIva = null,
            IsActive = null,
            Page = 1,
            PageSize = 20
        };

        _clienteRepositoryMock
            .Setup(x => x.Query())
            .Returns(new List<Cliente>().AsQueryable());

        _mapperMock
            .Setup(x => x.Map<List<ClienteListDto>>(It.IsAny<List<Cliente>>()))
            .Returns(new List<ClienteListDto>());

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
        // Asegurar que la búsqueda coincida
        clientes.ForEach(c => c.RazonSocial = $"Test Cliente {c.Id}");

        var clienteDtos = clientes.Select(c => new ClienteListDto
        {
            Id = c.Id,
            TipoDocumento = c.TipoDocumento.ToString(),
            NumeroDocumento = c.NumeroDocumento,
            RazonSocial = c.RazonSocial,
            CondicionIva = c.CondicionIva.ToString(),
            Email = c.Email,
            Telefono = c.Telefono,
            IsActive = c.IsActive
        }).ToList();

        var request = new ClienteFilterRequest
        {
            Search = searchTerm,
            CondicionIva = null,
            IsActive = null,
            Page = 1,
            PageSize = 20
        };

        _clienteRepositoryMock
            .Setup(x => x.Query())
            .Returns(clientes.AsQueryable());

        _mapperMock
            .Setup(x => x.Map<List<ClienteListDto>>(It.IsAny<List<Cliente>>()))
            .Returns(clienteDtos);

        // Act
        var result = await _sut.GetAllAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Data.Should().HaveCount(2);
    }

    #endregion

    #region GetByIdAsync Tests

    [Fact]
    public async Task GetByIdAsync_ReturnsCliente_WhenExists()
    {
        // Arrange
        var cliente = TestDataHelper.CreateTestCliente(TestDataHelper.TestTenantId);
        var clienteDto = new ClienteDto
        {
            Id = cliente.Id,
            TipoDocumento = cliente.TipoDocumento.ToString(),
            NumeroDocumento = cliente.NumeroDocumento,
            RazonSocial = cliente.RazonSocial,
            CondicionIva = cliente.CondicionIva.ToString(),
            Domicilio = cliente.Domicilio,
            Email = cliente.Email,
            Telefono = cliente.Telefono,
            DescuentoPct = cliente.DescuentoPct,
            IsActive = cliente.IsActive,
            CreatedAt = cliente.CreatedAt,
            UpdatedAt = cliente.UpdatedAt
        };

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
        var request = new CreateClienteRequest
        {
            TipoDocumento = "CUIT",
            NumeroDocumento = "30112233445",
            RazonSocial = "Nuevo Cliente SA",
            NombreFantasia = null,
            CondicionIva = "RI",
            Domicilio = "Calle Nueva 123",
            Localidad = "CABA",
            Provincia = "Buenos Aires",
            CodigoPostal = "1000",
            Email = "nuevo@cliente.com",
            Telefono = "11-9999-0000",
            DescuentoPct = null,
            Notas = "Notas"
        };

        var clienteDto = new ClienteDto
        {
            Id = Guid.NewGuid(),
            TipoDocumento = "CUIT",
            NumeroDocumento = "30112233445",
            RazonSocial = "Nuevo Cliente SA",
            CondicionIva = "RI",
            Domicilio = "Calle Nueva 123",
            Email = "nuevo@cliente.com",
            Telefono = "11-9999-0000",
            DescuentoPct = null,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null
        };

        _tenantServiceMock
            .Setup(x => x.CanAddClienteAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _clienteRepositoryMock
            .Setup(x => x.ExisteDocumentoAsync(
                TestDataHelper.TestTenantId, TipoDocumento.CUIT, "30112233445", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _clienteRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cliente c, CancellationToken ct) => c);

        _mapperMock
            .Setup(x => x.Map<ClienteDto>(It.IsAny<Cliente>()))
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
        var request = new CreateClienteRequest
        {
            TipoDocumento = "CUIT",
            NumeroDocumento = "30112233445",
            RazonSocial = "Nuevo Cliente SA",
            NombreFantasia = null,
            CondicionIva = "RI",
            Domicilio = null,
            Localidad = null,
            Provincia = null,
            CodigoPostal = null,
            Email = null,
            Telefono = null,
            DescuentoPct = null,
            Notas = null
        };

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
        var request = new CreateClienteRequest
        {
            TipoDocumento = "CUIT",
            NumeroDocumento = "30112233445",
            RazonSocial = "Nuevo Cliente SA",
            NombreFantasia = null,
            CondicionIva = "RI",
            Domicilio = null,
            Localidad = null,
            Provincia = null,
            CodigoPostal = null,
            Email = null,
            Telefono = null,
            DescuentoPct = null,
            Notas = null
        };

        _tenantServiceMock
            .Setup(x => x.CanAddClienteAsync(TestDataHelper.TestTenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _clienteRepositoryMock
            .Setup(x => x.ExisteDocumentoAsync(
                TestDataHelper.TestTenantId, TipoDocumento.CUIT, "30112233445", null, It.IsAny<CancellationToken>()))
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
        var request = new UpdateClienteRequest
        {
            TipoDocumento = "CUIT",
            NumeroDocumento = cliente.NumeroDocumento,
            RazonSocial = "Cliente Actualizado SA",
            NombreFantasia = null,
            CondicionIva = "RI",
            Domicilio = "Nueva Direccion 789",
            Localidad = "CABA",
            Provincia = "Buenos Aires",
            CodigoPostal = "1001",
            Email = "actualizado@cliente.com",
            Telefono = "11-8888-7777",
            DescuentoPct = 5.0m,
            Notas = "Notas actualizadas"
        };

        var clienteDto = new ClienteDto
        {
            Id = cliente.Id,
            TipoDocumento = "CUIT",
            NumeroDocumento = cliente.NumeroDocumento,
            RazonSocial = "Cliente Actualizado SA",
            CondicionIva = "RI",
            Domicilio = "Nueva Direccion 789",
            Email = "actualizado@cliente.com",
            Telefono = "11-8888-7777",
            DescuentoPct = 5.0m,
            IsActive = true,
            CreatedAt = cliente.CreatedAt,
            UpdatedAt = DateTime.UtcNow
        };

        _clienteRepositoryMock
            .Setup(x => x.GetByIdAsync(cliente.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cliente);

        _clienteRepositoryMock
            .Setup(x => x.ExisteDocumentoAsync(
                TestDataHelper.TestTenantId, TipoDocumento.CUIT, cliente.NumeroDocumento, cliente.Id, It.IsAny<CancellationToken>()))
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
        var request = new UpdateClienteRequest
        {
            TipoDocumento = "CUIT",
            NumeroDocumento = "30112233445",
            RazonSocial = "Cliente SA",
            NombreFantasia = null,
            CondicionIva = "RI",
            Domicilio = null,
            Localidad = null,
            Provincia = null,
            CodigoPostal = null,
            Email = null,
            Telefono = null,
            DescuentoPct = null,
            Notas = null
        };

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

        var clienteDto = new ClienteDto
        {
            Id = cliente.Id,
            TipoDocumento = "CUIT",
            NumeroDocumento = cliente.NumeroDocumento,
            RazonSocial = cliente.RazonSocial,
            CondicionIva = "RI",
            Domicilio = cliente.Domicilio,
            Email = cliente.Email,
            Telefono = cliente.Telefono,
            DescuentoPct = cliente.DescuentoPct,
            IsActive = false,
            CreatedAt = cliente.CreatedAt,
            UpdatedAt = DateTime.UtcNow
        };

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

    // TODO: Método obsoleto - reemplazar
    //[Fact]
    //public async Task DeleteAsync_DeletesPhysically_WhenNoComprobantes()
    //{
    //    // Arrange
    //    var cliente = TestDataHelper.CreateTestCliente(TestDataHelper.TestTenantId);
    //    cliente.Comprobantes = new List<Comprobante>();

    //    _clienteRepositoryMock
    //        .Setup(x => x.GetByIdWithComprobantesAsync(cliente.Id, It.IsAny<CancellationToken>()))
    //        .ReturnsAsync(cliente);

    //    // Act
    //    await _sut.DeleteAsync(cliente.Id);

    //    // Assert
    //    _clienteRepositoryMock.Verify(x => x.DeleteAsync(cliente, It.IsAny<CancellationToken>()), Times.Once);
    //    _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    //}

    // TODO: Método obsoleto - reemplazar
    //[Fact]
    //public async Task DeleteAsync_SoftDeletes_WhenHasComprobantes()
    //{
    //    // Arrange
    //    var cliente = TestDataHelper.CreateTestCliente(TestDataHelper.TestTenantId);
    //    cliente.Comprobantes = new List<Comprobante> { new Comprobante { Id = Guid.NewGuid() } };

    //    _clienteRepositoryMock
    //        .Setup(x => x.GetByIdWithComprobantesAsync(cliente.Id, It.IsAny<CancellationToken>()))
    //        .ReturnsAsync(cliente);

    //    // Act
    //    await _sut.DeleteAsync(cliente.Id);

    //    // Assert
    //    cliente.IsDeleted.Should().BeTrue();
    //    _clienteRepositoryMock.Verify(x => x.DeleteAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()), Times.Never);
    //    _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    //}

    #endregion
}
