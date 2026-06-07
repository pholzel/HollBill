using FluentAssertions;
using HolBill.Application.DTOs.Auth;
using HolBill.Application.DTOs.Configuracion;
using HolBill.Application.Interfaces;
using HolBill.Application.Services.Configuracion;
using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using HolBill.Domain.Exceptions;
using HolBill.Domain.Repositories;
using Moq;
using Xunit;
using AutoMapper;

namespace HolBill.UnitTests.Services;

public class UserProfileServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<ICurrentUserService> _currentUserServiceMock;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<Microsoft.Extensions.Logging.ILogger<UserProfileService>> _loggerMock;
    private readonly UserProfileService _sut;

    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _tenantId = Guid.NewGuid();

    public UserProfileServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _passwordHasherMock = new Mock<IPasswordHasher>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<Microsoft.Extensions.Logging.ILogger<UserProfileService>>();

        _unitOfWorkMock.Setup(u => u.Users).Returns(_userRepositoryMock.Object);
        _currentUserServiceMock.Setup(c => c.UserId).Returns(_userId);
        _currentUserServiceMock.Setup(c => c.TenantId).Returns(_tenantId);

        _sut = new UserProfileService(
            _unitOfWorkMock.Object,
            _currentUserServiceMock.Object,
            _passwordHasherMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);
    }

    #region GetProfileAsync Tests

    [Fact]
    public async Task GetProfileAsync_ReturnsUserProfile_WhenUserExists()
    {
        // Arrange
        var user = CreateUser();
        _userRepositoryMock.Setup(r => r.GetByIdAsync(_userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _sut.GetProfileAsync();

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(user.Id);
        result.Email.Should().Be(user.Email);
        result.Nombre.Should().Be(user.Nombre);
        result.Rol.Should().Be(user.Rol.ToString());
    }

    [Fact]
    public async Task GetProfileAsync_ThrowsNotFoundException_WhenUserNotFound()
    {
        // Arrange
        _userRepositoryMock.Setup(r => r.GetByIdAsync(_userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var act = () => _sut.GetProfileAsync();

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("*Usuario*");
    }

    #endregion

    #region UpdateProfileAsync Tests

    [Fact]
    public async Task UpdateProfileAsync_UpdatesUser_WhenValidRequest()
    {
        // Arrange
        var user = CreateUser();
        var request = new UpdateProfileRequest("Juan Pablo Pérez");

        _userRepositoryMock.Setup(r => r.GetByIdAsync(_userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _sut.UpdateProfileAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Nombre.Should().Be("Juan Pablo Pérez");
        _userRepositoryMock.Verify(r => r.UpdateAsync(It.Is<User>(u => u.Nombre == "Juan Pablo Pérez"), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateProfileAsync_ThrowsNotFoundException_WhenUserNotFound()
    {
        // Arrange
        var request = new UpdateProfileRequest("Nuevo Nombre");
        _userRepositoryMock.Setup(r => r.GetByIdAsync(_userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var act = () => _sut.UpdateProfileAsync(request);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    #endregion

    #region ChangePasswordAsync Tests

    [Fact]
    public async Task ChangePasswordAsync_ChangesPassword_WhenValidRequest()
    {
        // Arrange
        var user = CreateUser();
        var request = new HolBill.Application.DTOs.Configuracion.ChangePasswordRequest(
            "OldPassword123",
            "NewPassword456",
            "NewPassword456"
        );

        _userRepositoryMock.Setup(r => r.GetByIdAsync(_userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasherMock.Setup(p => p.Verify("OldPassword123", user.PasswordHash))
            .Returns(true);
        _passwordHasherMock.Setup(p => p.Hash("NewPassword456"))
            .Returns("new_hashed_password");

        // Act
        await _sut.ChangePasswordAsync(request);

        // Assert
        _userRepositoryMock.Verify(r => r.UpdateAsync(
            It.Is<User>(u => u.PasswordHash == "new_hashed_password"),
            It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ChangePasswordAsync_ThrowsValidationException_WhenCurrentPasswordWrong()
    {
        // Arrange
        var user = CreateUser();
        var request = new HolBill.Application.DTOs.Configuracion.ChangePasswordRequest(
            "WrongPassword",
            "NewPassword456",
            "NewPassword456"
        );

        _userRepositoryMock.Setup(r => r.GetByIdAsync(_userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasherMock.Setup(p => p.Verify("WrongPassword", user.PasswordHash))
            .Returns(false);

        // Act
        var act = () => _sut.ChangePasswordAsync(request);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*contraseña actual*");
    }

    [Fact]
    public async Task ChangePasswordAsync_ThrowsValidationException_WhenPasswordsDoNotMatch()
    {
        // Arrange
        var user = CreateUser();
        var request = new HolBill.Application.DTOs.Configuracion.ChangePasswordRequest(
            "OldPassword123",
            "NewPassword456",
            "DifferentPassword"
        );

        _userRepositoryMock.Setup(r => r.GetByIdAsync(_userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasherMock.Setup(p => p.Verify("OldPassword123", user.PasswordHash))
            .Returns(true);

        // Act
        var act = () => _sut.ChangePasswordAsync(request);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*no coinciden*");
    }

    [Fact]
    public async Task ChangePasswordAsync_ThrowsNotFoundException_WhenUserNotFound()
    {
        // Arrange
        var request = new HolBill.Application.DTOs.Configuracion.ChangePasswordRequest(
            "Old",
            "New",
            "New"
        );
        _userRepositoryMock.Setup(r => r.GetByIdAsync(_userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var act = () => _sut.ChangePasswordAsync(request);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    #endregion

    #region Helper Methods

    private User CreateUser()
    {
        return new User
        {
            Id = _userId,
            TenantId = _tenantId,
            Email = "usuario@test.com",
            PasswordHash = "hashed_password",
            Nombre = "Juan Pérez",
            Rol = RolUsuario.OWNER,
            EmailVerificado = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    #endregion
}
