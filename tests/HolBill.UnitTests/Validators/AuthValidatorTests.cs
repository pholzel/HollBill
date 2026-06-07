using FluentValidation.TestHelper;
using HolBill.Application.DTOs.Auth;
using HolBill.Application.Validators.Auth;
using Xunit;

namespace HolBill.UnitTests.Validators;

public class AuthValidatorTests
{
    private readonly RegisterRequestValidator _registerValidator;
    private readonly LoginRequestValidator _loginValidator;
    private readonly TenantRegistroRequestValidator _tenantValidator;
    private readonly ChangePasswordRequestValidator _changePasswordValidator;
    private readonly ResetPasswordRequestValidator _resetPasswordValidator;

    public AuthValidatorTests()
    {
        _registerValidator = new RegisterRequestValidator();
        _loginValidator = new LoginRequestValidator();
        _tenantValidator = new TenantRegistroRequestValidator();
        _changePasswordValidator = new ChangePasswordRequestValidator();
        _resetPasswordValidator = new ResetPasswordRequestValidator();
    }

    #region RegisterRequestValidator Tests

    [Fact]
    public void RegisterValidator_ValidRequest_ShouldNotHaveErrors()
    {
        // Arrange
        var request = CreateValidRegisterRequest();

        // Act
        var result = _registerValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void RegisterValidator_EmptyEmail_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidRegisterRequest() with { Email = "" };

        // Act
        var result = _registerValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("invalid@")]
    [InlineData("@invalid.com")]
    [InlineData("invalid.com")]
    public void RegisterValidator_InvalidEmailFormat_ShouldHaveError(string email)
    {
        // Arrange
        var request = CreateValidRegisterRequest() with { Email = email };

        // Act
        var result = _registerValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Theory]
    [InlineData("valid@example.com")]
    [InlineData("user.name@domain.org")]
    [InlineData("test123@test.co.ar")]
    public void RegisterValidator_ValidEmailFormat_ShouldNotHaveError(string email)
    {
        // Arrange
        var request = CreateValidRegisterRequest() with { Email = email };

        // Act
        var result = _registerValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void RegisterValidator_EmptyPassword_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidRegisterRequest() with { Password = "" };

        // Act
        var result = _registerValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Theory]
    [InlineData("1234567")]    // Too short
    [InlineData("abcdefgh")]   // No number
    [InlineData("12345678")]   // No letter
    public void RegisterValidator_WeakPassword_ShouldHaveError(string password)
    {
        // Arrange
        var request = CreateValidRegisterRequest() with { Password = password };

        // Act
        var result = _registerValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Theory]
    [InlineData("Password1")]
    [InlineData("SecurePass123")]
    [InlineData("Abc12345")]  // Cambiado: debe tener mayúscula
    [InlineData("Abcd1234")]  // Cambiado: debe tener mayúscula
    public void RegisterValidator_StrongPassword_ShouldNotHaveError(string password)
    {
        // Arrange
        var request = CreateValidRegisterRequest() with { Password = password };

        // Act
        var result = _registerValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void RegisterValidator_EmptyNombre_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidRegisterRequest() with { Nombre = "" };

        // Act
        var result = _registerValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Nombre);
    }

    [Fact]
    public void RegisterValidator_NombreTooLong_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidRegisterRequest() with { Nombre = new string('A', 101) };

        // Act
        var result = _registerValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Nombre);
    }

    [Fact]
    public void RegisterValidator_NullTenant_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidRegisterRequest() with { Tenant = null! };

        // Act
        var result = _registerValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Tenant);
    }

    #endregion

    #region TenantRegistrationRequestValidator Tests

    [Fact]
    public void TenantValidator_ValidRequest_ShouldNotHaveErrors()
    {
        // Arrange
        var request = CreateValidTenantRequest();

        // Act
        var result = _tenantValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void TenantValidator_EmptyCuit_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidTenantRequest() with { Cuit = "" };

        // Act
        var result = _tenantValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Cuit);
    }

    [Fact]
    public void TenantValidator_ValidCuit_ShouldNotHaveError()
    {
        // Arrange - Valid CUIT with correct check digit
        var request = CreateValidTenantRequest() with { Cuit = "20123456786" };

        // Act
        var result = _tenantValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Cuit);
    }

    [Fact]
    public void TenantValidator_InvalidCuitCheckDigit_ShouldHaveError()
    {
        // Arrange - Invalid CUIT with wrong check digit
        var request = CreateValidTenantRequest() with { Cuit = "20123456789" };

        // Act
        var result = _tenantValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Cuit);
    }

    [Fact]
    public void TenantValidator_CuitWrongLength_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidTenantRequest() with { Cuit = "123456789" };

        // Act
        var result = _tenantValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Cuit);
    }

    [Fact]
    public void TenantValidator_CuitWithLetters_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidTenantRequest() with { Cuit = "2012345ABC" };

        // Act
        var result = _tenantValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Cuit);
    }

    [Fact]
    public void TenantValidator_EmptyRazonSocial_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidTenantRequest() with { RazonSocial = "" };

        // Act
        var result = _tenantValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.RazonSocial);
    }

    [Fact]
    public void TenantValidator_RazonSocialTooLong_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidTenantRequest() with { RazonSocial = new string('A', 151) };

        // Act
        var result = _tenantValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.RazonSocial);
    }

    [Theory]
    [InlineData("RI")]
    [InlineData("MO")]
    [InlineData("EX")]
    public void TenantValidator_ValidCondicionIva_ShouldNotHaveError(string condicion)
    {
        // Arrange
        var request = CreateValidTenantRequest() with { CondicionIva = condicion };

        // Act
        var result = _tenantValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.CondicionIva);
    }

    [Theory]
    [InlineData("")]
    [InlineData("INVALID")]
    public void TenantValidator_InvalidCondicionIva_ShouldHaveError(string condicion)
    {
        // Arrange
        var request = CreateValidTenantRequest() with { CondicionIva = condicion };

        // Act
        var result = _tenantValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.CondicionIva);
    }

    [Fact]
    public void TenantValidator_EmptyDomicilio_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidTenantRequest() with { Domicilio = "" };

        // Act
        var result = _tenantValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Domicilio);
    }

    [Fact]
    public void TenantValidator_FutureFechaInicioActividades_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidTenantRequest() with { FechaInicioActividades = DateOnly.FromDateTime(DateTime.Today.AddDays(1)) };

        // Act
        var result = _tenantValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.FechaInicioActividades);
    }

    [Fact]
    public void TenantValidator_TodayFechaInicioActividades_ShouldNotHaveError()
    {
        // Arrange
        var request = CreateValidTenantRequest() with { FechaInicioActividades = DateOnly.FromDateTime(DateTime.Today) };

        // Act
        var result = _tenantValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.FechaInicioActividades);
    }

    #endregion

    #region LoginRequestValidator Tests

    [Fact]
    public void LoginValidator_ValidRequest_ShouldNotHaveErrors()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "user@example.com",
            Password = "Password123"
        };

        // Act
        var result = _loginValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void LoginValidator_EmptyEmail_ShouldHaveError()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "",
            Password = "Password123"
        };

        // Act
        var result = _loginValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void LoginValidator_InvalidEmailFormat_ShouldHaveError()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "invalid-email",
            Password = "Password123"
        };

        // Act
        var result = _loginValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void LoginValidator_EmptyPassword_ShouldHaveError()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "user@example.com",
            Password = ""
        };

        // Act
        var result = _loginValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    #endregion

    #region ChangePasswordRequestValidator Tests

    [Fact]
    public void ChangePasswordValidator_ValidRequest_ShouldNotHaveErrors()
    {
        // Arrange
        var request = new ChangePasswordRequest
        {
            CurrentPassword = "OldPassword1",
            NewPassword = "NewPassword1",
            ConfirmPassword = "NewPassword1"
        };

        // Act
        var result = _changePasswordValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ChangePasswordValidator_EmptyCurrentPassword_ShouldHaveError()
    {
        // Arrange
        var request = new ChangePasswordRequest
        {
            CurrentPassword = "",
            NewPassword = "NewPassword1",
            ConfirmPassword = "NewPassword1"
        };

        // Act
        var result = _changePasswordValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.CurrentPassword);
    }

    [Fact]
    public void ChangePasswordValidator_WeakNewPassword_ShouldHaveError()
    {
        // Arrange
        var request = new ChangePasswordRequest
        {
            CurrentPassword = "OldPassword1",
            NewPassword = "weak",
            ConfirmPassword = "weak"
        };

        // Act
        var result = _changePasswordValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.NewPassword);
    }

    [Fact]
    public void ChangePasswordValidator_PasswordMismatch_ShouldHaveError()
    {
        // Arrange
        var request = new ChangePasswordRequest
        {
            CurrentPassword = "OldPassword1",
            NewPassword = "NewPassword1",
            ConfirmPassword = "DifferentPassword1"
        };

        // Act
        var result = _changePasswordValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.ConfirmPassword);
    }

    [Fact]
    public void ChangePasswordValidator_SameAsCurrentPassword_ShouldHaveError()
    {
        // Arrange
        var request = new ChangePasswordRequest
        {
            CurrentPassword = "SamePassword1",
            NewPassword = "SamePassword1",
            ConfirmPassword = "SamePassword1"
        };

        // Act
        var result = _changePasswordValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.NewPassword);
    }

    #endregion

    #region ResetPasswordRequestValidator Tests

    [Fact]
    public void ResetPasswordValidator_ValidRequest_ShouldNotHaveErrors()
    {
        // Arrange
        var request = new ResetPasswordRequest
        {
            Token = "valid-token-123",
            Password = "NewPassword1",
            ConfirmPassword = "NewPassword1"
        };

        // Act
        var result = _resetPasswordValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ResetPasswordValidator_EmptyToken_ShouldHaveError()
    {
        // Arrange
        var request = new ResetPasswordRequest
        {
            Token = "",
            Password = "NewPassword1",
            ConfirmPassword = "NewPassword1"
        };

        // Act
        var result = _resetPasswordValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Token);
    }

    [Fact]
    public void ResetPasswordValidator_WeakPassword_ShouldHaveError()
    {
        // Arrange
        var request = new ResetPasswordRequest
        {
            Token = "valid-token-123",
            Password = "weak",
            ConfirmPassword = "weak"
        };

        // Act
        var result = _resetPasswordValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void ResetPasswordValidator_PasswordMismatch_ShouldHaveError()
    {
        // Arrange
        var request = new ResetPasswordRequest
        {
            Token = "valid-token-123",
            Password = "NewPassword1",
            ConfirmPassword = "DifferentPassword1"
        };

        // Act
        var result = _resetPasswordValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.ConfirmPassword);
    }

    #endregion

    #region Helper Methods

    private static RegisterRequest CreateValidRegisterRequest()
    {
        return new RegisterRequest
        {
            Email = "user@example.com",
            Password = "Password123",
            Nombre = "Juan Pérez",
            Tenant = CreateValidTenantRequest()
        };
    }

    private static TenantRegistroRequest CreateValidTenantRequest()
    {
        return new TenantRegistroRequest
        {
            Cuit = "20123456786",  // CUIT válido con dígito verificador correcto
            RazonSocial = "Mi Empresa SRL",
            CondicionIva = "RI",
            Domicilio = "Av. Corrientes 1234, CABA",
            FechaInicioActividades = DateOnly.FromDateTime(DateTime.Today.AddYears(-1))
        };
    }

    #endregion
}
