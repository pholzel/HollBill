using FluentAssertions;
using Moq;
using Xunit;
using HolBill.Application.Services.Auth;
using HolBill.Application.DTOs.Auth;
using HolBill.Application.Interfaces;
using HolBill.Application.Interfaces.External;
using HolBill.Application.Services.Configuracion;
using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using HolBill.Domain.Exceptions;
using HolBill.Domain.Repositories;
using HolBill.Infrastructure.Identity;
using HolBill.UnitTests.Helpers;
using AutoMapper;

namespace HolBill.UnitTests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<ITenantRepository> _tenantRepositoryMock;
    private readonly Mock<IPlanLimitRepository> _planLimitRepositoryMock;
    private readonly Mock<IPuntoVentaRepository> _puntoVentaRepositoryMock;
    private readonly Mock<IMonedaRepository> _monedaRepositoryMock;
    private readonly Mock<IJwtService> _jwtServiceMock;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly Mock<IEmailService> _emailServiceMock;
    private readonly Mock<ICurrentUserService> _currentUserServiceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<Microsoft.Extensions.Logging.ILogger<AuthService>> _loggerMock;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _tenantRepositoryMock = new Mock<ITenantRepository>();
        _planLimitRepositoryMock = new Mock<IPlanLimitRepository>();
        _puntoVentaRepositoryMock = new Mock<IPuntoVentaRepository>();
        _monedaRepositoryMock = new Mock<IMonedaRepository>();
        _jwtServiceMock = new Mock<IJwtService>();
        _passwordHasherMock = new Mock<IPasswordHasher>();
        _emailServiceMock = new Mock<IEmailService>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<Microsoft.Extensions.Logging.ILogger<AuthService>>();

        _unitOfWorkMock.Setup(u => u.Users).Returns(_userRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Tenants).Returns(_tenantRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.PlanLimits).Returns(_planLimitRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.PuntosVenta).Returns(_puntoVentaRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Monedas).Returns(_monedaRepositoryMock.Object);

        _authService = new AuthService(
            _unitOfWorkMock.Object,
            _jwtServiceMock.Object,
            _passwordHasherMock.Object,
            _emailServiceMock.Object,
            _currentUserServiceMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);
    }

    #region Login Tests

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsAuthResponse()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "Password123"
        };
        var plan = TestDataHelper.CreateFreePlan();
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.PlanId = plan.Id;
        var user = TestDataHelper.CreateTestUser(tenant);
        user.EmailVerificado = true;
        user.Tenant = tenant;

        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email.ToLowerInvariant(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _tenantRepositoryMock.Setup(r => r.GetByIdAsync(tenant.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _planLimitRepositoryMock.Setup(r => r.GetByIdAsync(plan.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plan);
        _passwordHasherMock.Setup(p => p.Verify(request.Password, user.PasswordHash))
            .Returns(true);
        _passwordHasherMock.Setup(p => p.Hash(It.IsAny<string>()))
            .Returns("hashed_refresh_token");
        _jwtServiceMock.Setup(j => j.GenerateAccessToken(user, tenant))
            .Returns("access_token");
        _jwtServiceMock.Setup(j => j.GenerateRefreshToken())
            .Returns("refresh_token");

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.AccessToken.Should().Be("access_token");
        result.RefreshToken.Should().Be("refresh_token");
        result.User.Should().NotBeNull();
        result.Tenant.Should().NotBeNull();
    }

    [Fact]
    public async Task LoginAsync_WithInvalidEmail_ThrowsUnauthorizedException()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "nonexistent@example.com",
            Password = "Password123"
        };
        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email.ToLowerInvariant(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act & Assert
        await _authService.Invoking(s => s.LoginAsync(request))
            .Should().ThrowAsync<UnauthorizedException>()
            .WithMessage("*contraseña*");
    }

    [Fact]
    public async Task LoginAsync_WithInvalidPassword_ThrowsUnauthorizedException()
    {
        // Arrange
        var request = new LoginRequest { Email = "test@example.com", Password = "WrongPassword" };
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant);
        user.Tenant = tenant;

        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email.ToLowerInvariant(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasherMock.Setup(p => p.Verify(request.Password, user.PasswordHash))
            .Returns(false);

        // Act & Assert
        await _authService.Invoking(s => s.LoginAsync(request))
            .Should().ThrowAsync<UnauthorizedException>()
            .WithMessage("*contraseña*");
    }

    [Fact]
    public async Task LoginAsync_WithUnverifiedEmail_ThrowsUnauthorizedException()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "Password123"
        };
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant);
        user.EmailVerificado = false;
        user.Tenant = tenant;

        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email.ToLowerInvariant(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasherMock.Setup(p => p.Verify(request.Password, user.PasswordHash))
            .Returns(true);

        // Act & Assert
        await _authService.Invoking(s => s.LoginAsync(request))
            .Should().ThrowAsync<UnauthorizedException>()
            .WithMessage("*verificado*");
    }

    [Fact]
    public async Task LoginAsync_WithInactiveUser_ThrowsUnauthorizedException()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "Password123"
        };
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant);
        user.EmailVerificado = true;
        user.IsActive = false;
        user.Tenant = tenant;

        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasherMock.Setup(p => p.Verify(request.Password, user.PasswordHash))
            .Returns(true);

        // Act & Assert
        await _authService.Invoking(s => s.LoginAsync(request))
            .Should().ThrowAsync<UnauthorizedException>()
            .WithMessage("*deshabilitada*");
    }

    #endregion

    #region Register Tests

    [Fact]
    public async Task RegisterAsync_WithValidData_CreatesUserAndTenant()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "newuser@example.com",
            Password = "Password123",
            Nombre = "Juan Pérez",
            Tenant = new TenantRegistroRequest
            {
                Cuit = "20123456789",
                RazonSocial = "Mi Empresa",
                CondicionIva = "MO",
                Domicilio = "Av. Corrientes 1234",
                FechaInicioActividades = DateOnly.FromDateTime(DateTime.Today.AddYears(-2)),
                NombreFantasia = "Empresa SA",
                Email = "empresa@example.com",
                Telefono = "11-1234-5678"
            }
        };

        var freePlan = TestDataHelper.CreateFreePlan();

        _userRepositoryMock.Setup(r => r.ExisteEmailAsync(request.Email, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _tenantRepositoryMock.Setup(r => r.ExisteCuitAsync(request.Tenant.Cuit, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _planLimitRepositoryMock.Setup(r => r.GetPlanGratuitoAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(freePlan);
        _passwordHasherMock.Setup(p => p.Hash(request.Password))
            .Returns("hashed_password");

        // Mock ExecuteInTransactionAsync para que ejecute el callback inmediatamente
        _unitOfWorkMock.Setup(u => u.ExecuteInTransactionAsync(
            It.IsAny<Func<CancellationToken, Task<(User, Tenant)>>>(),
            It.IsAny<CancellationToken>()))
            .Returns<Func<CancellationToken, Task<(User, Tenant)>>, CancellationToken>(
                async (callback, ct) => await callback(ct));

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Email.Should().Be(request.Email.ToLowerInvariant());
        _emailServiceMock.Verify(e => e.EnviarVerificacionEmailAsync(
            request.Email.ToLowerInvariant(),
            request.Nombre,
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_WithExistingEmail_ThrowsValidationException()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "existing@example.com",
            Password = "Password123",
            Nombre = "Juan Pérez",
            Tenant = new TenantRegistroRequest
            {
                Cuit = "20123456789",
                RazonSocial = "Mi Empresa",
                CondicionIva = "MO",
                Domicilio = "Av. Corrientes 1234",
                FechaInicioActividades = DateOnly.FromDateTime(DateTime.Today.AddYears(-2)),
                NombreFantasia = "Empresa SA",
                Email = "empresa@example.com",
                Telefono = "11-1234-5678"
            }
        };

        _userRepositoryMock.Setup(r => r.ExisteEmailAsync(request.Email, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act & Assert
        await _authService.Invoking(s => s.RegisterAsync(request))
            .Should().ThrowAsync<ValidationException>()
            .WithMessage("*email*");
    }

    [Fact]
    public async Task RegisterAsync_WithExistingCuit_ThrowsValidationException()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "newuser@example.com",
            Password = "Password123",
            Nombre = "Juan Pérez",
            Tenant = new TenantRegistroRequest
            {
                Cuit = "20123456789",
                RazonSocial = "Mi Empresa",
                CondicionIva = "MO",
                Domicilio = "Av. Corrientes 1234",
                FechaInicioActividades = DateOnly.FromDateTime(DateTime.Today.AddYears(-2)),
                NombreFantasia = "Empresa SA",
                Email = "empresa@example.com",
                Telefono = "11-1234-5678"
            }
        };

        _userRepositoryMock.Setup(r => r.ExisteEmailAsync(request.Email, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _tenantRepositoryMock.Setup(r => r.ExisteCuitAsync(request.Tenant.Cuit, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act & Assert
        await _authService.Invoking(s => s.RegisterAsync(request))
            .Should().ThrowAsync<ValidationException>()
            .WithMessage("*CUIT*");
    }

    #endregion

    #region Verify Email Tests

    [Fact]
    public async Task VerifyEmailAsync_WithValidToken_VerifiesUser()
    {
        // Arrange
        var request = new VerifyEmailRequest { Token = "valid_token" };
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant);
        user.TokenVerificacion = "valid_token";
        user.TokenExpiracion = DateTime.UtcNow.AddHours(1);
        user.EmailVerificado = false;

        _userRepositoryMock.Setup(r => r.GetByTokenVerificacionAsync(request.Token, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _authService.VerifyEmailAsync(request);

        // Assert
        result.Message.Should().Contain("verificado");
        user.EmailVerificado.Should().BeTrue();
        user.TokenVerificacion.Should().BeNull();
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task VerifyEmailAsync_WithInvalidToken_ThrowsValidationException()
    {
        // Arrange
        var request = new VerifyEmailRequest { Token = "invalid_token" };
        _userRepositoryMock.Setup(r => r.GetByTokenVerificacionAsync(request.Token, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act & Assert
        await _authService.Invoking(s => s.VerifyEmailAsync(request))
            .Should().ThrowAsync<ValidationException>()
            .WithMessage("*token*");
    }

    [Fact]
    public async Task VerifyEmailAsync_WithExpiredToken_ThrowsValidationException()
    {
        // Arrange
        var request = new VerifyEmailRequest { Token = "expired_token" };
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant);
        user.TokenVerificacion = "expired_token";
        user.TokenExpiracion = DateTime.UtcNow.AddHours(-1); // Expired

        _userRepositoryMock.Setup(r => r.GetByTokenVerificacionAsync(request.Token, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act & Assert
        await _authService.Invoking(s => s.VerifyEmailAsync(request))
            .Should().ThrowAsync<ValidationException>()
            .WithMessage("*token*"); // El servicio retorna INVALID_TOKEN para tokens expirados o inválidos
    }

    #endregion

    #region Forgot Password Tests

    [Fact]
    public async Task ForgotPasswordAsync_WithExistingEmail_SendsRecoveryEmail()
    {
        // Arrange
        var request = new ForgotPasswordRequest { Email = "test@example.com" };
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant);

        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email.ToLowerInvariant(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _authService.ForgotPasswordAsync(request);

        // Assert
        result.Message.Should().Contain("instrucciones");
        user.TokenRecuperacion.Should().NotBeNull();
        user.TokenExpiracion.Should().NotBeNull();
        _emailServiceMock.Verify(e => e.EnviarRecuperacionPasswordAsync(
            user.Email,
            user.Nombre,
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ForgotPasswordAsync_WithNonExistingEmail_ReturnsSuccessWithoutError()
    {
        // Arrange
        var request = new ForgotPasswordRequest { Email = "nonexistent@example.com" };
        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email.ToLowerInvariant(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _authService.ForgotPasswordAsync(request);

        // Assert
        // Should not reveal if email exists or not (security best practice)
        result.Message.Should().Contain("instrucciones");
        _emailServiceMock.Verify(e => e.EnviarRecuperacionPasswordAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region Reset Password Tests

    [Fact]
    public async Task ResetPasswordAsync_WithValidToken_ResetsPassword()
    {
        // Arrange
        var request = new ResetPasswordRequest
        {
            Token = "valid_token",
            Password = "NewPassword123",
            ConfirmPassword = "NewPassword123"
        };
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant);
        user.TokenRecuperacion = "valid_token";
        user.TokenExpiracion = DateTime.UtcNow.AddHours(1);

        _userRepositoryMock.Setup(r => r.GetByTokenRecuperacionAsync(request.Token, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasherMock.Setup(p => p.Hash(request.Password))
            .Returns("new_hashed_password");

        // Act
        var result = await _authService.ResetPasswordAsync(request);

        // Assert
        result.Message.Should().Contain("restablecida");
        user.PasswordHash.Should().Be("new_hashed_password");
        user.TokenRecuperacion.Should().BeNull();
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    // NOTA: La validación de contraseñas que coincidan la hace FluentValidation ANTES de llegar al servicio.
    // Este test se omite porque el validador ResetPasswordRequestValidator ya valida que Password == ConfirmPassword.
    // Los tests de validadores están en ValidatorTests.

    #endregion

    #region Refresh Token Tests

    [Fact]
    public async Task RefreshTokenAsync_WithValidToken_ReturnsNewTokens()
    {
        // Arrange
        var request = new RefreshTokenRequest { RefreshToken = "valid_refresh_token" };
        var plan = TestDataHelper.CreateFreePlan();
        var tenant = TestDataHelper.CreateTestTenant();
        tenant.PlanId = plan.Id;
        var user = TestDataHelper.CreateTestUser(tenant);
        user.RefreshToken = "hashed_refresh_token";
        user.RefreshTokenExpiracion = DateTime.UtcNow.AddDays(1);
        user.Tenant = tenant;

        _userRepositoryMock.Setup(r => r.GetByRefreshTokenAsync(request.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _tenantRepositoryMock.Setup(r => r.GetByIdAsync(tenant.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tenant);
        _planLimitRepositoryMock.Setup(r => r.GetByIdAsync(plan.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plan);
        _passwordHasherMock.Setup(p => p.Verify(request.RefreshToken, user.RefreshToken))
            .Returns(true);
        _passwordHasherMock.Setup(p => p.Hash(It.IsAny<string>()))
            .Returns("new_hashed_refresh_token");
        _jwtServiceMock.Setup(j => j.GenerateAccessToken(user, tenant))
            .Returns("new_access_token");
        _jwtServiceMock.Setup(j => j.GenerateRefreshToken())
            .Returns("new_refresh_token");

        // Act
        var result = await _authService.RefreshTokenAsync(request);

        // Assert
        result.AccessToken.Should().Be("new_access_token");
        result.RefreshToken.Should().Be("new_refresh_token");
    }

    [Fact]
    public async Task RefreshTokenAsync_WithInvalidToken_ThrowsUnauthorizedException()
    {
        // Arrange
        var request = new RefreshTokenRequest { RefreshToken = "invalid_refresh_token" };
        _userRepositoryMock.Setup(r => r.GetByRefreshTokenAsync(request.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act & Assert
        await _authService.Invoking(s => s.RefreshTokenAsync(request))
            .Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task RefreshTokenAsync_WithExpiredToken_ThrowsUnauthorizedException()
    {
        // Arrange
        var request = new RefreshTokenRequest { RefreshToken = "expired_refresh_token" };
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant);
        user.RefreshToken = "expired_refresh_token";
        user.RefreshTokenExpiracion = DateTime.UtcNow.AddDays(-1); // Expired
        user.Tenant = tenant;

        _userRepositoryMock.Setup(r => r.GetByRefreshTokenAsync(request.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act & Assert
        await _authService.Invoking(s => s.RefreshTokenAsync(request))
            .Should().ThrowAsync<UnauthorizedException>();
    }

    #endregion
}
