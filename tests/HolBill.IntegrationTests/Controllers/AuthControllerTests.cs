using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using HolBill.IntegrationTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using HolBill.Infrastructure.Data.Context;
using HolBill.Domain.Entities;

namespace HolBill.IntegrationTests.Controllers;

public class AuthControllerTests : IntegrationTestBase
{
    public AuthControllerTests(CustomWebApplicationFactory<Program> factory) 
        : base(factory) { }

    #region POST /auth/register

    [Fact]
    public async Task Register_ReturnsCreated_WithValidData()
    {
        // Arrange
        var request = new RegisterRequest(
            Email: $"newuser{Guid.NewGuid():N}@example.com",
            Password: "Password123!",
            Nombre: "Nuevo Usuario",
            Tenant: new TenantRegistrationRequest(
                Cuit: GenerateValidCuit(),
                RazonSocial: "Nueva Empresa SRL",
                CondicionIva: "MO",
                Domicilio: "Av. Test 123",
                FechaInicioActividades: DateTime.Today.AddYears(-1)
            )
        );

        // Act
        var response = await PostResponseAsync("/v1/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var result = await response.Content.ReadFromJsonAsync<RegisterResponse>(JsonOptions);
        result.Should().NotBeNull();
        result!.Email.Should().Be(request.Email);
        result.Nombre.Should().Be(request.Nombre);
        result.TenantId.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WithInvalidEmail()
    {
        // Arrange
        var request = new RegisterRequest(
            Email: "invalid-email",
            Password: "Password123!",
            Nombre: "Test User",
            Tenant: new TenantRegistrationRequest(
                Cuit: GenerateValidCuit(),
                RazonSocial: "Test SRL",
                CondicionIva: "MO",
                Domicilio: "Test 123",
                FechaInicioActividades: DateTime.Today.AddYears(-1)
            )
        );

        // Act
        var response = await PostResponseAsync("/v1/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WithWeakPassword()
    {
        // Arrange
        var request = new RegisterRequest(
            Email: $"test{Guid.NewGuid():N}@example.com",
            Password: "123",
            Nombre: "Test User",
            Tenant: new TenantRegistrationRequest(
                Cuit: GenerateValidCuit(),
                RazonSocial: "Test SRL",
                CondicionIva: "MO",
                Domicilio: "Test 123",
                FechaInicioActividades: DateTime.Today.AddYears(-1)
            )
        );

        // Act
        var response = await PostResponseAsync("/v1/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WithInvalidCuit()
    {
        // Arrange
        var request = new RegisterRequest(
            Email: $"test{Guid.NewGuid():N}@example.com",
            Password: "Password123!",
            Nombre: "Test User",
            Tenant: new TenantRegistrationRequest(
                Cuit: "12345678901",
                RazonSocial: "Test SRL",
                CondicionIva: "MO",
                Domicilio: "Test 123",
                FechaInicioActividades: DateTime.Today.AddYears(-1)
            )
        );

        // Act
        var response = await PostResponseAsync("/v1/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Register_ReturnsConflict_WhenEmailExists()
    {
        // Arrange - use the seeded user email
        var request = new RegisterRequest(
            Email: "test@example.com",
            Password: "Password123!",
            Nombre: "Another User",
            Tenant: new TenantRegistrationRequest(
                Cuit: GenerateValidCuit(),
                RazonSocial: "Another SRL",
                CondicionIva: "MO",
                Domicilio: "Test 123",
                FechaInicioActividades: DateTime.Today.AddYears(-1)
            )
        );

        // Act
        var response = await PostResponseAsync("/v1/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Register_ReturnsConflict_WhenCuitExists()
    {
        // Arrange - use the seeded tenant CUIT
        var request = new RegisterRequest(
            Email: $"new{Guid.NewGuid():N}@example.com",
            Password: "Password123!",
            Nombre: "New User",
            Tenant: new TenantRegistrationRequest(
                Cuit: "20123456789",
                RazonSocial: "New SRL",
                CondicionIva: "MO",
                Domicilio: "Test 123",
                FechaInicioActividades: DateTime.Today.AddYears(-1)
            )
        );

        // Act
        var response = await PostResponseAsync("/v1/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    #endregion

    #region POST /auth/login

    [Fact]
    public async Task Login_ReturnsOk_WithValidCredentials()
    {
        // Arrange
        var request = new LoginRequest("test@example.com", "Password123!");

        // Act
        var response = await PostResponseAsync("/v1/auth/login", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<LoginResponse>(JsonOptions);
        result.Should().NotBeNull();
        result!.AccessToken.Should().NotBeNullOrEmpty();
        result.RefreshToken.Should().NotBeNullOrEmpty();
        result.User.Should().NotBeNull();
        result.User.Email.Should().Be("test@example.com");
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WithInvalidPassword()
    {
        // Arrange
        var request = new LoginRequest("test@example.com", "WrongPassword!");

        // Act
        var response = await PostResponseAsync("/v1/auth/login", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WithNonExistentEmail()
    {
        // Arrange
        var request = new LoginRequest("nonexistent@example.com", "Password123!");

        // Act
        var response = await PostResponseAsync("/v1/auth/login", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_ReturnsBadRequest_WithEmptyEmail()
    {
        // Arrange
        var request = new LoginRequest("", "Password123!");

        // Act
        var response = await PostResponseAsync("/v1/auth/login", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion

    #region POST /auth/refresh

    [Fact]
    public async Task Refresh_ReturnsOk_WithValidRefreshToken()
    {
        // Arrange - First login to get tokens
        var loginRequest = new LoginRequest("test@example.com", "Password123!");
        var loginResponse = await PostResponseAsync("/v1/auth/login", loginRequest);
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>(JsonOptions);

        var refreshRequest = new RefreshTokenRequest(loginResult!.RefreshToken);

        // Act
        var response = await PostResponseAsync("/v1/auth/refresh", refreshRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<RefreshTokenResponse>(JsonOptions);
        result.Should().NotBeNull();
        result!.AccessToken.Should().NotBeNullOrEmpty();
        result.RefreshToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Refresh_ReturnsUnauthorized_WithInvalidRefreshToken()
    {
        // Arrange
        var request = new RefreshTokenRequest("invalid-refresh-token");

        // Act
        var response = await PostResponseAsync("/v1/auth/refresh", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion

    #region POST /auth/verify-email

    [Fact]
    public async Task VerifyEmail_ReturnsOk_WithValidToken()
    {
        // Arrange
        var verificationToken = await SeedUserWithVerificationToken();
        var request = new VerifyEmailRequest(verificationToken);

        // Act
        var response = await PostResponseAsync("/v1/auth/verify-email", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task VerifyEmail_ReturnsBadRequest_WithInvalidToken()
    {
        // Arrange
        var request = new VerifyEmailRequest("invalid-token");

        // Act
        var response = await PostResponseAsync("/v1/auth/verify-email", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion

    #region POST /auth/forgot-password

    [Fact]
    public async Task ForgotPassword_ReturnsOk_WhenEmailExists()
    {
        // Arrange
        var request = new ForgotPasswordRequest("test@example.com");

        // Act
        var response = await PostResponseAsync("/v1/auth/forgot-password", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ForgotPassword_ReturnsOk_WhenEmailNotExists()
    {
        // Arrange - Should still return OK to prevent email enumeration
        var request = new ForgotPasswordRequest("nonexistent@example.com");

        // Act
        var response = await PostResponseAsync("/v1/auth/forgot-password", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    #endregion

    #region POST /auth/reset-password

    [Fact]
    public async Task ResetPassword_ReturnsOk_WithValidToken()
    {
        // Arrange
        var recoveryToken = await SeedUserWithRecoveryToken();
        var request = new ResetPasswordRequest(recoveryToken, "NewPassword123!", "NewPassword123!");

        // Act
        var response = await PostResponseAsync("/v1/auth/reset-password", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ResetPassword_ReturnsBadRequest_WithInvalidToken()
    {
        // Arrange
        var request = new ResetPasswordRequest("invalid-token", "NewPassword123!", "NewPassword123!");

        // Act
        var response = await PostResponseAsync("/v1/auth/reset-password", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ResetPassword_ReturnsBadRequest_WithMismatchedPasswords()
    {
        // Arrange
        var recoveryToken = await SeedUserWithRecoveryToken();
        var request = new ResetPasswordRequest(recoveryToken, "NewPassword123!", "DifferentPassword!");

        // Act
        var response = await PostResponseAsync("/v1/auth/reset-password", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion

    #region Helpers

    private async Task<string> SeedUserWithVerificationToken()
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HolBillDbContext>();

        var token = Guid.NewGuid().ToString();
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = TestConstants.TenantId,
            Email = $"verify{Guid.NewGuid():N}@example.com",
            PasswordHash = "$argon2id$v=19$m=65536,t=3,p=4$test",
            Nombre = "Verify User",
            Rol = Domain.Enums.RolUsuario.USER,
            EmailVerificado = false,
            TokenVerificacion = token,
            TokenExpiracion = DateTime.UtcNow.AddHours(24),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return token;
    }

    private async Task<string> SeedUserWithRecoveryToken()
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HolBillDbContext>();

        var token = Guid.NewGuid().ToString();
        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = TestConstants.TenantId,
            Email = $"recover{Guid.NewGuid():N}@example.com",
            PasswordHash = "$argon2id$v=19$m=65536,t=3,p=4$test",
            Nombre = "Recover User",
            Rol = Domain.Enums.RolUsuario.USER,
            EmailVerificado = true,
            TokenRecuperacion = token,
            TokenExpiracion = DateTime.UtcNow.AddHours(24),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return token;
    }

    private string GenerateValidCuit()
    {
        var random = new Random();
        var prefix = random.Next(0, 2) == 0 ? "20" : "30";
        var middle = random.Next(10000000, 99999999).ToString();
        var baseNum = prefix + middle;
        
        int[] mult = { 5, 4, 3, 2, 7, 6, 5, 4, 3, 2 };
        int sum = 0;
        for (int i = 0; i < 10; i++)
            sum += int.Parse(baseNum[i].ToString()) * mult[i];
        
        int checkDigit = 11 - (sum % 11);
        if (checkDigit == 11) checkDigit = 0;
        if (checkDigit == 10) checkDigit = 9;
        
        return baseNum + checkDigit.ToString();
    }

    #endregion

    #region DTOs

    private record RegisterRequest(
        string Email,
        string Password,
        string Nombre,
        TenantRegistrationRequest Tenant
    );

    private record TenantRegistrationRequest(
        string Cuit,
        string RazonSocial,
        string CondicionIva,
        string Domicilio,
        DateTime FechaInicioActividades
    );

    private record RegisterResponse(
        Guid Id,
        string Email,
        string Nombre,
        Guid TenantId,
        string Message
    );

    private record LoginRequest(string Email, string Password);

    private record LoginResponse(
        string AccessToken,
        string RefreshToken,
        int ExpiresIn,
        UserDto User,
        TenantDto Tenant
    );

    private record UserDto(
        Guid Id,
        string Email,
        string Nombre,
        string Rol
    );

    private record TenantDto(
        Guid Id,
        string RazonSocial,
        string CondicionIva,
        string Plan
    );

    private record RefreshTokenRequest(string RefreshToken);

    private record RefreshTokenResponse(
        string AccessToken,
        string RefreshToken,
        int ExpiresIn
    );

    private record VerifyEmailRequest(string Token);

    private record ForgotPasswordRequest(string Email);

    private record ResetPasswordRequest(
        string Token,
        string Password,
        string ConfirmPassword
    );

    #endregion
}
