using FluentAssertions;
using FluentValidation.TestHelper;
using HolBill.Application.DTOs.Clientes;
using HolBill.Application.Validators.Clientes;
using Xunit;

namespace HolBill.UnitTests.Validators;

public class CreateClienteRequestValidatorTests
{
    private readonly CreateClienteRequestValidator _validator;

    public CreateClienteRequestValidatorTests()
    {
        _validator = new CreateClienteRequestValidator();
    }

    #region TipoDocumento Tests

    [Fact]
    public void TipoDocumento_ShouldHaveError_WhenEmpty()
    {
        // Arrange
        var request = CreateValidRequest() with { TipoDocumento = "" };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.TipoDocumento);
    }

    [Theory]
    [InlineData("CUIT")]
    [InlineData("CUIL")]
    [InlineData("DNI")]
    public void TipoDocumento_ShouldNotHaveError_WhenValid(string tipo)
    {
        // Arrange
        var request = CreateValidRequest() with { TipoDocumento = tipo };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.TipoDocumento);
    }

    [Fact]
    public void TipoDocumento_ShouldHaveError_WhenInvalidType()
    {
        // Arrange
        var request = CreateValidRequest() with { TipoDocumento = "INVALID" };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.TipoDocumento);
    }

    #endregion

    #region NumeroDocumento Tests

    [Fact]
    public void NumeroDocumento_ShouldHaveError_WhenEmpty()
    {
        // Arrange
        var request = CreateValidRequest() with { NumeroDocumento = "" };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.NumeroDocumento);
    }

    [Fact]
    public void NumeroDocumento_ShouldNotHaveError_WhenValidCuit()
    {
        // Arrange - CUIT con dígito verificador correcto
        var request = CreateValidRequest() with
        {
            TipoDocumento = "CUIT",
            NumeroDocumento = "20123456786"  // CUIT válido
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.NumeroDocumento);
    }

    [Fact]
    public void NumeroDocumento_ShouldHaveError_WhenInvalidCuitCheckDigit()
    {
        // Arrange - CUIT con dígito verificador incorrecto
        var request = CreateValidRequest() with
        {
            TipoDocumento = "CUIT",
            NumeroDocumento = "20123456789"
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.NumeroDocumento)
            .WithErrorMessage("Número de documento inválido");  // Mensaje genérico
    }

    [Fact]
    public void NumeroDocumento_ShouldHaveError_WhenCuitWrongLength()
    {
        // Arrange
        var request = CreateValidRequest() with 
        { 
            TipoDocumento = "CUIT", 
            NumeroDocumento = "1234567890" // 10 dígitos
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.NumeroDocumento);
    }

    [Theory]
    [InlineData("12345678")]
    [InlineData("1234567")]
    public void NumeroDocumento_ShouldNotHaveError_WhenValidDni(string dni)
    {
        // Arrange
        var request = CreateValidRequest() with 
        { 
            TipoDocumento = "DNI", 
            NumeroDocumento = dni 
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.NumeroDocumento);
    }

    [Fact]
    public void NumeroDocumento_ShouldHaveError_WhenDniTooLong()
    {
        // Arrange
        var request = CreateValidRequest() with 
        { 
            TipoDocumento = "DNI", 
            NumeroDocumento = "123456789" // 9 dígitos
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.NumeroDocumento);
    }

    #endregion

    #region RazonSocial Tests

    [Fact]
    public void RazonSocial_ShouldHaveError_WhenEmpty()
    {
        // Arrange
        var request = CreateValidRequest() with { RazonSocial = "" };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.RazonSocial);
    }

    [Fact]
    public void RazonSocial_ShouldHaveError_WhenTooLong()
    {
        // Arrange
        var request = CreateValidRequest() with { RazonSocial = new string('A', 151) };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.RazonSocial)
            .WithErrorMessage("La razón social no puede exceder 150 caracteres");
    }

    [Fact]
    public void RazonSocial_ShouldNotHaveError_WhenValid()
    {
        // Arrange
        var request = CreateValidRequest() with { RazonSocial = "Empresa Test SRL" };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.RazonSocial);
    }

    #endregion

    #region CondicionIva Tests

    [Fact]
    public void CondicionIva_ShouldHaveError_WhenEmpty()
    {
        // Arrange
        var request = CreateValidRequest() with { CondicionIva = "" };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.CondicionIva);
    }

    [Theory]
    [InlineData("RI")]
    [InlineData("MO")]
    [InlineData("CF")]
    [InlineData("EX")]
    [InlineData("NR")]
    public void CondicionIva_ShouldNotHaveError_WhenValid(string condicion)
    {
        // Arrange
        var request = CreateValidRequest() with { CondicionIva = condicion };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.CondicionIva);
    }

    [Fact]
    public void CondicionIva_ShouldHaveError_WhenInvalid()
    {
        // Arrange
        var request = CreateValidRequest() with { CondicionIva = "INVALID" };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.CondicionIva);
    }

    #endregion

    #region Email Tests

    [Fact]
    public void Email_ShouldNotHaveError_WhenEmpty()
    {
        // Arrange - Email es opcional
        var request = CreateValidRequest() with { Email = null };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Email_ShouldNotHaveError_WhenValid()
    {
        // Arrange
        var request = CreateValidRequest() with { Email = "test@example.com" };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Email_ShouldHaveError_WhenInvalidFormat()
    {
        // Arrange
        var request = CreateValidRequest() with { Email = "invalid-email" };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    #endregion

    #region DescuentoPct Tests

    [Fact]
    public void DescuentoPct_ShouldNotHaveError_WhenNull()
    {
        // Arrange
        var request = CreateValidRequest() with { DescuentoPct = null };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.DescuentoPct);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    [InlineData(100)]
    public void DescuentoPct_ShouldNotHaveError_WhenInRange(decimal descuento)
    {
        // Arrange
        var request = CreateValidRequest() with { DescuentoPct = descuento };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.DescuentoPct);
    }

    [Fact]
    public void DescuentoPct_ShouldHaveError_WhenNegative()
    {
        // Arrange
        var request = CreateValidRequest() with { DescuentoPct = -1 };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DescuentoPct);
    }

    [Fact]
    public void DescuentoPct_ShouldHaveError_WhenOver100()
    {
        // Arrange
        var request = CreateValidRequest() with { DescuentoPct = 101 };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DescuentoPct);
    }

    #endregion

    #region Domicilio Tests

    [Fact]
    public void Domicilio_ShouldHaveError_WhenTooLong()
    {
        // Arrange - El límite es 300 caracteres
        var request = CreateValidRequest() with { Domicilio = new string('A', 301) };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Domicilio);
    }

    #endregion

    #region Helper Methods

    private CreateClienteRequest CreateValidRequest()
    {
        return new CreateClienteRequest
        {
            TipoDocumento = "CUIT",
            NumeroDocumento = "20123456786",  // CUIT válido con dígito verificador correcto
            RazonSocial = "Cliente Test",
            NombreFantasia = null,
            CondicionIva = "RI",
            Domicilio = "Av. Test 123",
            Localidad = "CABA",
            Provincia = "Buenos Aires",
            CodigoPostal = "1425",
            Email = "test@test.com",
            Telefono = "11-1234-5678",
            DescuentoPct = null,
            Notas = null
        };
    }

    #endregion
}
