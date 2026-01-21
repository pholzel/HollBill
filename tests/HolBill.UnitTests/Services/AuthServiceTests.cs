using FluentAssertions;
using Moq;
using Xunit;
using HolBill.Application.Services.Auth;
using HolBill.Application.DTOs.Auth;
using HolBill.Application.Interfaces;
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
    private readonly Mock<IMapper> _mapperMock;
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
        _mapperMock = new Mock<IMapper>();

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
            _mapperMock.Object);
    }

    #region Login Tests

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsAuthResponse()
    {
        // Arrange
        var request = new LoginRequest("test@example.com", "Password123");
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant.Id);
        user.EmailVerificado = true;
        user.Tenant = tenant;

        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasherMock.Setup(p => p.Verify(request.Password, user.PasswordHash))
            .Returns(true);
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
        var request = new LoginRequest("nonexistent@example.com", "Password123");
        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act & Assert
        await _authService.Invoking(s => s.LoginAsync(request))
            .Should().ThrowAsync<UnauthorizedException>()
            .WithMessage("*credenciales*");
    }

    [Fact]
    public async Task LoginAsync_WithInvalidPassword_ThrowsUnauthorizedException()
    {
        // Arrange
        var request = new LoginRequest("test@example.com", "WrongPassword");
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant.Id);
        user.Tenant = tenant;

        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasherMock.Setup(p => p.Verify(request.Password, user.PasswordHash))
            .Returns(false);

        // Act & Assert
        await _authService.Invoking(s => s.LoginAsync(request))
            .Should().ThrowAsync<UnauthorizedException>()
            .WithMessage("*credenciales*");
    }

    [Fact]
    public async Task LoginAsync_WithUnverifiedEmail_ThrowsUnauthorizedException()
    {
        // Arrange
        var request = new LoginRequest("test@example.com", "Password123");
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant.Id);
        user.EmailVerificado = false;
        user.Tenant = tenant;

        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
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
        var request = new LoginRequest("test@example.com", "Password123");
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant.Id);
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
        var request = new RegisterRequest(
            "newuser@example.com",
            "Password123",
            "Juan Pérez",
            new TenantRegistrationDto(
                "20123456789",
                "Mi Empresa",
                "MO",
                "Av. Corrientes 1234",
                DateTime.Today.AddYears(-2)));

        var freePlan = TestDataHelper.CreateFreePlan();
        var moneda = TestDataHelper.CreateMonedaARS();

        _userRepositoryMock.Setup(r => r.ExistsByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _tenantRepositoryMock.Setup(r => r.ExistsByCuitAsync(request.Tenant.Cuit, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _planLimitRepositoryMock.Setup(r => r.GetByCodigoAsync("FREE", It.IsAny<CancellationToken>()))
            .ReturnsAsync(freePlan);
        _monedaRepositoryMock.Setup(r => r.GetDefaultAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(moneda);
        _passwordHasherMock.Setup(p => p.Hash(request.Password))
            .Returns("hashed_password");

        _mapperMock.Setup(m => m.Map<RegisterResponse>(It.IsAny<User>()))
            .Returns(new RegisterResponse(
                Guid.NewGuid(),
                request.Email,
                request.Nombre,
                Guid.NewGuid(),
                "Se ha enviado un email de verificación"));

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Email.Should().Be(request.Email);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _emailServiceMock.Verify(e => e.SendVerificationEmailAsync(
            request.Email, 
            request.Nombre, 
            It.IsAny<string>(), 
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_WithExistingEmail_ThrowsValidationException()
    {
        // Arrange
        var request = new RegisterRequest(
            "existing@example.com",
            "Password123",
            "Juan Pérez",
            new TenantRegistrationDto(
                "20123456789",
                "Mi Empresa",
                "MO",
                "Av. Corrientes 1234",
                DateTime.Today.AddYears(-2)));

        _userRepositoryMock.Setup(r => r.ExistsByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act & Assert
        await _authService.Invoking(s => s.RegisterAsync(request))
            .Should().ThrowAsync<ValidationException>()
            .Where(e => e.Code == "EMAIL_EXISTS");
    }

    [Fact]
    public async Task RegisterAsync_WithExistingCuit_ThrowsValidationException()
    {
        // Arrange
        var request = new RegisterRequest(
            "newuser@example.com",
            "Password123",
            "Juan Pérez",
            new TenantRegistrationDto(
                "20123456789",
                "Mi Empresa",
                "MO",
                "Av. Corrientes 1234",
                DateTime.Today.AddYears(-2)));

        _userRepositoryMock.Setup(r => r.ExistsByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _tenantRepositoryMock.Setup(r => r.ExistsByCuitAsync(request.Tenant.Cuit, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act & Assert
        await _authService.Invoking(s => s.RegisterAsync(request))
            .Should().ThrowAsync<ValidationException>()
            .Where(e => e.Code == "CUIT_EXISTS");
    }

    #endregion

    #region Verify Email Tests

    [Fact]
    public async Task VerifyEmailAsync_WithValidToken_VerifiesUser()
    {
        // Arrange
        var request = new VerifyEmailRequest("valid_token");
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant.Id);
        user.TokenVerificacion = "valid_token";
        user.TokenExpiracion = DateTime.UtcNow.AddHours(1);
        user.EmailVerificado = false;

        _userRepositoryMock.Setup(r => r.GetByVerificationTokenAsync(request.Token, It.IsAny<CancellationToken>()))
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
        var request = new VerifyEmailRequest("invalid_token");
        _userRepositoryMock.Setup(r => r.GetByVerificationTokenAsync(request.Token, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act & Assert
        await _authService.Invoking(s => s.VerifyEmailAsync(request))
            .Should().ThrowAsync<ValidationException>()
            .Where(e => e.Code == "INVALID_TOKEN");
    }

    [Fact]
    public async Task VerifyEmailAsync_WithExpiredToken_ThrowsValidationException()
    {
        // Arrange
        var request = new VerifyEmailRequest("expired_token");
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant.Id);
        user.TokenVerificacion = "expired_token";
        user.TokenExpiracion = DateTime.UtcNow.AddHours(-1); // Expired

        _userRepositoryMock.Setup(r => r.GetByVerificationTokenAsync(request.Token, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act & Assert
        await _authService.Invoking(s => s.VerifyEmailAsync(request))
            .Should().ThrowAsync<ValidationException>()
            .Where(e => e.Code == "TOKEN_EXPIRED");
    }

    #endregion

    #region Forgot Password Tests

    [Fact]
    public async Task ForgotPasswordAsync_WithExistingEmail_SendsRecoveryEmail()
    {
        // Arrange
        var request = new ForgotPasswordRequest("test@example.com");
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant.Id);

        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _authService.ForgotPasswordAsync(request);

        // Assert
        result.Message.Should().Contain("instrucciones");
        user.TokenRecuperacion.Should().NotBeNull();
        user.TokenExpiracion.Should().NotBeNull();
        _emailServiceMock.Verify(e => e.SendPasswordRecoveryEmailAsync(
            request.Email,
            user.Nombre,
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ForgotPasswordAsync_WithNonExistingEmail_ReturnsSuccessWithoutError()
    {
        // Arrange
        var request = new ForgotPasswordRequest("nonexistent@example.com");
        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _authService.ForgotPasswordAsync(request);

        // Assert
        // Should not reveal if email exists or not (security best practice)
        result.Message.Should().Contain("instrucciones");
        _emailServiceMock.Verify(e => e.SendPasswordRecoveryEmailAsync(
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
        var request = new ResetPasswordRequest("valid_token", "NewPassword123", "NewPassword123");
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant.Id);
        user.TokenRecuperacion = "valid_token";
        user.TokenExpiracion = DateTime.UtcNow.AddHours(1);

        _userRepositoryMock.Setup(r => r.GetByRecoveryTokenAsync(request.Token, It.IsAny<CancellationToken>()))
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

    [Fact]
    public async Task ResetPasswordAsync_WithMismatchedPasswords_ThrowsValidationException()
    {
        // Arrange
        var request = new ResetPasswordRequest("valid_token", "Password123", "DifferentPassword");

        // Act & Assert
        await _authService.Invoking(s => s.ResetPasswordAsync(request))
            .Should().ThrowAsync<ValidationException>()
            .Where(e => e.Code == "PASSWORD_MISMATCH");
    }

    #endregion

    #region Refresh Token Tests

    [Fact]
    public async Task RefreshTokenAsync_WithValidToken_ReturnsNewTokens()
    {
        // Arrange
        var request = new RefreshTokenRequest("valid_refresh_token");
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant.Id);
        user.RefreshToken = "valid_refresh_token";
        user.RefreshTokenExpiration = DateTime.UtcNow.AddDays(1);
        user.Tenant = tenant;

        _userRepositoryMock.Setup(r => r.GetByRefreshTokenAsync(request.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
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
        var request = new RefreshTokenRequest("invalid_refresh_token");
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
        var request = new RefreshTokenRequest("expired_refresh_token");
        var tenant = TestDataHelper.CreateTestTenant();
        var user = TestDataHelper.CreateTestUser(tenant.Id);
        user.RefreshToken = "expired_refresh_token";
        user.RefreshTokenExpiration = DateTime.UtcNow.AddDays(-1); // Expired
        user.Tenant = tenant;

        _userRepositoryMock.Setup(r => r.GetByRefreshTokenAsync(request.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act & Assert
        await _authService.Invoking(s => s.RefreshTokenAsync(request))
            .Should().ThrowAsync<UnauthorizedException>();
    }

    #endregion
}
