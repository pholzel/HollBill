using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using HolBill.IntegrationTests.Infrastructure;
using Xunit;

namespace HolBill.IntegrationTests.Controllers;

/// <summary>
/// Tests de integración para MeController - Perfil del usuario autenticado
/// </summary>
public class MeControllerTests : IntegrationTestBase
{
    public MeControllerTests(CustomWebApplicationFactory<Program> factory) : base(factory) { }

    #region GET /v1/me

    [Fact]
    public async Task GetProfile_ReturnsOk_WithUserProfile()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/me");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var profile = await response.Content.ReadFromJsonAsync<UserProfileDto>();
        profile.Should().NotBeNull();
        profile!.Email.Should().Be("test@holbill.com");
        profile.Nombre.Should().Be("Test User");
        profile.Rol.Should().Be("OWNER");
        profile.EmailVerificado.Should().BeTrue();
    }

    [Fact]
    public async Task GetProfile_ReturnsUnauthorized_WhenNoToken()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/v1/me");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    #endregion

    #region PUT /v1/me

    [Fact]
    public async Task UpdateProfile_ReturnsOk_WithValidData()
    {
        // Arrange
        var request = new UpdateProfileRequest("Juan Pérez Actualizado");

        // Act
        var response = await Client.PutAsJsonAsync("/api/v1/me", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var profile = await response.Content.ReadFromJsonAsync<UserProfileDto>();
        profile.Should().NotBeNull();
        profile!.Nombre.Should().Be("Juan Pérez Actualizado");
    }

    [Fact]
    public async Task UpdateProfile_ReturnsBadRequest_WhenNombreEmpty()
    {
        // Arrange
        var request = new UpdateProfileRequest("");

        // Act
        var response = await Client.PutAsJsonAsync("/api/v1/me", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateProfile_ReturnsBadRequest_WhenNombreTooLong()
    {
        // Arrange
        var request = new UpdateProfileRequest(new string('A', 101));

        // Act
        var response = await Client.PutAsJsonAsync("/api/v1/me", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion

    #region PUT /v1/me/password

    [Fact]
    public async Task ChangePassword_ReturnsOk_WithValidData()
    {
        // Arrange
        var request = new ChangePasswordRequest(
            CurrentPassword: "Password123!",
            NewPassword: "NewPassword456!",
            ConfirmPassword: "NewPassword456!"
        );

        // Act
        var response = await Client.PutAsJsonAsync("/api/v1/me/password", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<MessageResponse>();
        result.Should().NotBeNull();
        result!.Message.Should().Contain("correctamente");
    }

    [Fact]
    public async Task ChangePassword_ReturnsBadRequest_WhenCurrentPasswordWrong()
    {
        // Arrange
        var request = new ChangePasswordRequest(
            CurrentPassword: "WrongPassword!",
            NewPassword: "NewPassword456!",
            ConfirmPassword: "NewPassword456!"
        );

        // Act
        var response = await Client.PutAsJsonAsync("/api/v1/me/password", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ChangePassword_ReturnsBadRequest_WhenPasswordsDoNotMatch()
    {
        // Arrange
        var request = new ChangePasswordRequest(
            CurrentPassword: "Password123!",
            NewPassword: "NewPassword456!",
            ConfirmPassword: "DifferentPassword789!"
        );

        // Act
        var response = await Client.PutAsJsonAsync("/api/v1/me/password", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ChangePassword_ReturnsBadRequest_WhenNewPasswordTooShort()
    {
        // Arrange
        var request = new ChangePasswordRequest(
            CurrentPassword: "Password123!",
            NewPassword: "Short1!",
            ConfirmPassword: "Short1!"
        );

        // Act
        var response = await Client.PutAsJsonAsync("/api/v1/me/password", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ChangePassword_ReturnsBadRequest_WhenNewPasswordNoNumber()
    {
        // Arrange
        var request = new ChangePasswordRequest(
            CurrentPassword: "Password123!",
            NewPassword: "NewPasswordNoNumber!",
            ConfirmPassword: "NewPasswordNoNumber!"
        );

        // Act
        var response = await Client.PutAsJsonAsync("/api/v1/me/password", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion
}

/// <summary>
/// DTOs para tests de MeController
/// </summary>
public record UserProfileDto(
    Guid Id,
    string Email,
    string Nombre,
    string Rol,
    bool EmailVerificado,
    DateTime? UltimoLogin
);

public record UpdateProfileRequest(string Nombre);

public record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword,
    string ConfirmPassword
);

public record MessageResponse(string Message);
