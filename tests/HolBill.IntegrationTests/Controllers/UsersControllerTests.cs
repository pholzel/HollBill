using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using HolBill.IntegrationTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace HolBill.IntegrationTests.Controllers;

/// <summary>
/// Tests de integración para UsersController - Gestión de usuarios del tenant
/// TODO: UsersController no existe en la API actual. Estos tests están deshabilitados.
/// El manejo de usuarios se realiza a través de MeController y TenantController.
/// </summary>
/*
public class UsersControllerTests : IntegrationTestBase
{
    public UsersControllerTests(CustomWebApplicationFactory<Program> factory) : base(factory) { }

    #region GET /v1/users

    [Fact]
    public async Task GetAll_ReturnsOk_WithUsers()
    {
        // Arrange - seed additional user
        await SeedUserAsync("admin@holbill.com", "Admin User", RolUsuario.ADMIN);

        // Act
        var response = await Client.GetAsync("/api/v1/users");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var users = await response.Content.ReadFromJsonAsync<List<UserDto>>();
        users.Should().NotBeNull();
        users!.Count.Should().BeGreaterOrEqualTo(2); // test user + admin
    }

    [Fact]
    public async Task GetAll_ReturnsUnauthorized_WhenNoToken()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/v1/users");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetAll_ReturnsForbidden_WhenNotOwner()
    {
        // Arrange - create client with USER role
        var client = await CreateClientWithRoleAsync(RolUsuario.USER);

        // Act
        var response = await client.GetAsync("/api/v1/users");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    #endregion

    #region GET /v1/users/{id}

    [Fact]
    public async Task GetById_ReturnsOk_WhenUserExists()
    {
        // Arrange
        var seededUser = await SeedUserAsync("user@holbill.com", "User Test", RolUsuario.USER);

        // Act
        var response = await Client.GetAsync($"/api/v1/users/{seededUser.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var user = await response.Content.ReadFromJsonAsync<UserDto>();
        user.Should().NotBeNull();
        user!.Email.Should().Be("user@holbill.com");
        user.Nombre.Should().Be("User Test");
        user.Rol.Should().Be("USER");
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenUserDoesNotExist()
    {
        // Act
        var response = await Client.GetAsync($"/api/v1/users/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetById_ReturnsForbidden_WhenNotOwner()
    {
        // Arrange
        var client = await CreateClientWithRoleAsync(RolUsuario.ADMIN);

        // Act
        var response = await client.GetAsync($"/api/v1/users/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    #endregion

    #region POST /v1/users

    [Fact]
    public async Task Create_ReturnsCreated_WithValidData()
    {
        // Arrange
        var request = new CreateUserRequest(
            Email: "newuser@holbill.com",
            Password: "Password123!",
            Nombre: "New User",
            Rol: "USER"
        );

        // Act
        var response = await Client.PostAsJsonAsync("/api/v1/users", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var user = await response.Content.ReadFromJsonAsync<UserDto>();
        user.Should().NotBeNull();
        user!.Email.Should().Be("newuser@holbill.com");
        user.Nombre.Should().Be("New User");
        user.Rol.Should().Be("USER");
        user.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenEmailEmpty()
    {
        // Arrange
        var request = new CreateUserRequest(
            Email: "",
            Password: "Password123!",
            Nombre: "New User",
            Rol: "USER"
        );

        // Act
        var response = await Client.PostAsJsonAsync("/api/v1/users", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenEmailInvalid()
    {
        // Arrange
        var request = new CreateUserRequest(
            Email: "invalid-email",
            Password: "Password123!",
            Nombre: "New User",
            Rol: "USER"
        );

        // Act
        var response = await Client.PostAsJsonAsync("/api/v1/users", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenPasswordTooShort()
    {
        // Arrange
        var request = new CreateUserRequest(
            Email: "newuser@holbill.com",
            Password: "Pass1!",
            Nombre: "New User",
            Rol: "USER"
        );

        // Act
        var response = await Client.PostAsJsonAsync("/api/v1/users", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_ReturnsConflict_WhenEmailExists()
    {
        // Arrange
        await SeedUserAsync("duplicate@holbill.com", "Duplicate User", RolUsuario.USER);
        
        var request = new CreateUserRequest(
            Email: "duplicate@holbill.com",
            Password: "Password123!",
            Nombre: "New User",
            Rol: "USER"
        );

        // Act
        var response = await Client.PostAsJsonAsync("/api/v1/users", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Create_ReturnsForbidden_WhenNotOwner()
    {
        // Arrange
        var client = await CreateClientWithRoleAsync(RolUsuario.ADMIN);
        var request = new CreateUserRequest(
            Email: "newuser@holbill.com",
            Password: "Password123!",
            Nombre: "New User",
            Rol: "USER"
        );

        // Act
        var response = await client.PostAsJsonAsync("/api/v1/users", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    #endregion

    #region PUT /v1/users/{id}

    [Fact]
    public async Task Update_ReturnsOk_WithValidData()
    {
        // Arrange
        var seededUser = await SeedUserAsync("update@holbill.com", "Update User", RolUsuario.USER);
        var request = new UpdateUserRequest(
            Nombre: "Updated Name",
            Rol: "ADMIN"
        );

        // Act
        var response = await Client.PutAsJsonAsync($"/api/v1/users/{seededUser.Id}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var user = await response.Content.ReadFromJsonAsync<UserDto>();
        user.Should().NotBeNull();
        user!.Nombre.Should().Be("Updated Name");
        user.Rol.Should().Be("ADMIN");
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenUserDoesNotExist()
    {
        // Arrange
        var request = new UpdateUserRequest(
            Nombre: "Updated Name",
            Rol: "USER"
        );

        // Act
        var response = await Client.PutAsJsonAsync($"/api/v1/users/{Guid.NewGuid()}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Update_ReturnsBadRequest_WhenNombreEmpty()
    {
        // Arrange
        var seededUser = await SeedUserAsync("update2@holbill.com", "Update User 2", RolUsuario.USER);
        var request = new UpdateUserRequest(
            Nombre: "",
            Rol: "USER"
        );

        // Act
        var response = await Client.PutAsJsonAsync($"/api/v1/users/{seededUser.Id}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion

    #region PATCH /v1/users/{id}/toggle-active

    [Fact]
    public async Task ToggleActive_ReturnsOk_WhenUserExists()
    {
        // Arrange
        var seededUser = await SeedUserAsync("toggle@holbill.com", "Toggle User", RolUsuario.USER);

        // Act
        var response = await Client.PatchAsync($"/api/v1/users/{seededUser.Id}/toggle-active", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ToggleActiveResponse>();
        result.Should().NotBeNull();
        result!.Id.Should().Be(seededUser.Id);
        result.IsActive.Should().BeFalse(); // Was active, now inactive
    }

    [Fact]
    public async Task ToggleActive_ReturnsNotFound_WhenUserDoesNotExist()
    {
        // Act
        var response = await Client.PatchAsync($"/api/v1/users/{Guid.NewGuid()}/toggle-active", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ToggleActive_ReturnsForbidden_WhenNotOwner()
    {
        // Arrange
        var client = await CreateClientWithRoleAsync(RolUsuario.USER);

        // Act
        var response = await client.PatchAsync($"/api/v1/users/{Guid.NewGuid()}/toggle-active", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    #endregion

    #region DELETE /v1/users/{id}

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenUserExists()
    {
        // Arrange
        var seededUser = await SeedUserAsync("delete@holbill.com", "Delete User", RolUsuario.USER);

        // Act
        var response = await Client.DeleteAsync($"/api/v1/users/{seededUser.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify user is deleted
        var getResponse = await Client.GetAsync($"/api/v1/users/{seededUser.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenUserDoesNotExist()
    {
        // Act
        var response = await Client.DeleteAsync($"/api/v1/users/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_ReturnsForbidden_WhenNotOwner()
    {
        // Arrange
        var client = await CreateClientWithRoleAsync(RolUsuario.ADMIN);

        // Act
        var response = await client.DeleteAsync($"/api/v1/users/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    #endregion

    #region POST /v1/users/{id}/reset-password

    [Fact]
    public async Task ResetPassword_ReturnsOk_WhenUserExists()
    {
        // Arrange
        var seededUser = await SeedUserAsync("reset@holbill.com", "Reset User", RolUsuario.USER);

        // Act
        var response = await Client.PostAsync($"/api/v1/users/{seededUser.Id}/reset-password", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<MessageResponseDto>();
        result.Should().NotBeNull();
        result!.Message.Should().Contain("email");
    }

    [Fact]
    public async Task ResetPassword_ReturnsNotFound_WhenUserDoesNotExist()
    {
        // Act
        var response = await Client.PostAsync($"/api/v1/users/{Guid.NewGuid()}/reset-password", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ResetPassword_ReturnsForbidden_WhenNotOwner()
    {
        // Arrange
        var client = await CreateClientWithRoleAsync(RolUsuario.USER);

        // Act
        var response = await client.PostAsync($"/api/v1/users/{Guid.NewGuid()}/reset-password", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    #endregion

    #region Helpers

    private async Task<User> SeedUserAsync(string email, string nombre, RolUsuario rol)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HolBill.Infrastructure.Data.Context.HolBillDbContext>();

        var user = new User
        {
            Id = Guid.NewGuid(),
            TenantId = TestConstants.TenantId,
            Email = email,
            PasswordHash = "$argon2id$v=19$m=65536,t=3,p=4$test$test", // Hash placeholder
            Nombre = nombre,
            Rol = rol,
            EmailVerificado = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return user;
    }

    private async Task<HttpClient> CreateClientWithRoleAsync(RolUsuario role)
    {
        // Create a new user with specified role
        var user = await SeedUserAsync($"{role.ToString().ToLower()}@holbill.com", $"{role} User", role);

        // Create client without auth - tests will fail as expected with Forbidden
        var client = Factory.CreateClient();
        // TODO: Implementar CreateClientWithAuth si es necesario para tests de autorización
        return client;
    }

    #endregion
}

/// <summary>
/// DTOs para tests de UsersController
/// </summary>
public record UserDto(
    Guid Id,
    string Email,
    string Nombre,
    string Rol,
    bool EmailVerificado,
    bool IsActive,
    DateTime? UltimoLogin,
    DateTime CreatedAt
);

public record CreateUserRequest(
    string Email,
    string Password,
    string Nombre,
    string Rol
);

public record UpdateUserRequest(
    string Nombre,
    string Rol
);

public record MessageResponseDto(string Message);
*/
