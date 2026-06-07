using FluentValidation.TestHelper;
using HolBill.Application.DTOs.Productos;
using HolBill.Application.Validators.Productos;
using Xunit;

namespace HolBill.UnitTests.Validators;

public class ProductoValidatorTests
{
    private readonly CreateProductoRequestValidator _createValidator;
    private readonly UpdateProductoRequestValidator _updateValidator;
    private readonly CreateDescuentoCantidadRequestValidator _descuentoValidator;

    public ProductoValidatorTests()
    {
        _createValidator = new CreateProductoRequestValidator();
        _updateValidator = new UpdateProductoRequestValidator();
        _descuentoValidator = new CreateDescuentoCantidadRequestValidator();
    }

    #region CreateProductoRequestValidator Tests

    [Fact]
    public void CreateValidator_ValidRequest_ShouldNotHaveErrors()
    {
        // Arrange
        var request = CreateValidCreateRequest();

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void CreateValidator_EmptyDescripcion_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidCreateRequest() with { Descripcion = "" };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Descripcion);
    }

    [Fact]
    public void CreateValidator_DescripcionTooLong_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidCreateRequest() with { Descripcion = new string('A', 201) };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Descripcion);
    }

    [Fact]
    public void CreateValidator_DescripcionMaxLength_ShouldNotHaveError()
    {
        // Arrange
        var request = CreateValidCreateRequest() with { Descripcion = new string('A', 200) };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Descripcion);
    }

    [Theory]
    [InlineData("P")]
    [InlineData("S")]
    public void CreateValidator_ValidTipo_ShouldNotHaveError(string tipo)
    {
        // Arrange
        var request = CreateValidCreateRequest() with { Tipo = tipo };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Tipo);
    }

    [Theory]
    [InlineData("")]
    [InlineData("X")]
    [InlineData("PRODUCTO")]
    public void CreateValidator_InvalidTipo_ShouldHaveError(string tipo)
    {
        // Arrange
        var request = CreateValidCreateRequest() with { Tipo = tipo };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Tipo);
    }

    [Fact]
    public void CreateValidator_ZeroPrecioUnitario_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidCreateRequest() with { PrecioUnitario = 0 };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PrecioUnitario);
    }

    [Fact]
    public void CreateValidator_NegativePrecioUnitario_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidCreateRequest() with { PrecioUnitario = -100 };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PrecioUnitario);
    }

    [Fact]
    public void CreateValidator_PositivePrecioUnitario_ShouldNotHaveError()
    {
        // Arrange
        var request = CreateValidCreateRequest() with { PrecioUnitario = 1500.50m };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.PrecioUnitario);
    }

    [Theory]
    [InlineData("UN")]
    [InlineData("HS")]
    [InlineData("MES")]
    [InlineData("KG")]
    [InlineData("LT")]
    [InlineData("MT")]
    [InlineData("M2")]
    [InlineData("SRV")]
    public void CreateValidator_ValidUnidadMedida_ShouldNotHaveError(string unidad)
    {
        // Arrange
        var request = CreateValidCreateRequest() with { UnidadMedida = unidad };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.UnidadMedida);
    }

    [Theory]
    [InlineData("")]
    [InlineData("INVALID")]
    [InlineData("XYZ")]
    public void CreateValidator_InvalidUnidadMedida_ShouldHaveError(string unidad)
    {
        // Arrange
        var request = CreateValidCreateRequest() with { UnidadMedida = unidad };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.UnidadMedida);
    }

    [Theory]
    [InlineData(21)]
    [InlineData(10.5)]
    [InlineData(27)]
    [InlineData(0)]
    public void CreateValidator_ValidAlicuotaIva_ShouldNotHaveError(decimal alicuota)
    {
        // Arrange
        var request = CreateValidCreateRequest() with { AlicuotaIva = alicuota };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.AlicuotaIva);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(15)]
    [InlineData(100)]
    public void CreateValidator_InvalidAlicuotaIva_ShouldHaveError(decimal alicuota)
    {
        // Arrange
        var request = CreateValidCreateRequest() with { AlicuotaIva = alicuota };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.AlicuotaIva);
    }

    [Fact]
    public void CreateValidator_CodigoTooLong_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidCreateRequest() with { Codigo = new string('A', 31) };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Codigo);
    }

    [Fact]
    public void CreateValidator_CodigoMaxLength_ShouldNotHaveError()
    {
        // Arrange
        var request = CreateValidCreateRequest() with { Codigo = new string('A', 30) };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Codigo);
    }

    [Fact]
    public void CreateValidator_NullCodigo_ShouldNotHaveError()
    {
        // Arrange
        var request = CreateValidCreateRequest() with { Codigo = null };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Codigo);
    }

    [Fact]
    public void CreateValidator_DescuentoPctNegative_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidCreateRequest() with { DescuentoPct = -5 };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DescuentoPct);
    }

    [Fact]
    public void CreateValidator_DescuentoPctOver100_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidCreateRequest() with { DescuentoPct = 101 };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DescuentoPct);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    [InlineData(100)]
    public void CreateValidator_ValidDescuentoPct_ShouldNotHaveError(decimal descuento)
    {
        // Arrange
        var request = CreateValidCreateRequest() with { DescuentoPct = descuento };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.DescuentoPct);
    }

    [Fact]
    public void CreateValidator_NullDescuentoPct_ShouldNotHaveError()
    {
        // Arrange
        var request = CreateValidCreateRequest() with { DescuentoPct = null };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.DescuentoPct);
    }

    #endregion

    #region UpdateProductoRequestValidator Tests

    [Fact]
    public void UpdateValidator_ValidRequest_ShouldNotHaveErrors()
    {
        // Arrange
        var request = CreateValidUpdateRequest();

        // Act
        var result = _updateValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void UpdateValidator_EmptyDescripcion_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidUpdateRequest() with { Descripcion = "" };

        // Act
        var result = _updateValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Descripcion);
    }

    [Fact]
    public void UpdateValidator_InvalidTipo_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidUpdateRequest() with { Tipo = "X" };

        // Act
        var result = _updateValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Tipo);
    }

    #endregion

    #region CreateDescuentoCantidadRequestValidator Tests

    [Fact]
    public void DescuentoValidator_ValidRequest_ShouldNotHaveErrors()
    {
        // Arrange
        var request = new CreateDescuentoCantidadRequest(10, 15);

        // Act
        var result = _descuentoValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DescuentoValidator_ZeroCantidadMinima_ShouldHaveError()
    {
        // Arrange
        var request = new CreateDescuentoCantidadRequest(0, 15);

        // Act
        var result = _descuentoValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.CantidadMinima);
    }

    [Fact]
    public void DescuentoValidator_NegativeCantidadMinima_ShouldHaveError()
    {
        // Arrange
        var request = new CreateDescuentoCantidadRequest(-5, 15);

        // Act
        var result = _descuentoValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.CantidadMinima);
    }

    [Fact]
    public void DescuentoValidator_ZeroDescuentoPct_ShouldHaveError()
    {
        // Arrange
        var request = new CreateDescuentoCantidadRequest(10, 0);

        // Act
        var result = _descuentoValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DescuentoPct);
    }

    [Fact]
    public void DescuentoValidator_NegativeDescuentoPct_ShouldHaveError()
    {
        // Arrange
        var request = new CreateDescuentoCantidadRequest(10, -5);

        // Act
        var result = _descuentoValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DescuentoPct);
    }

    [Fact]
    public void DescuentoValidator_DescuentoPctOver100_ShouldHaveError()
    {
        // Arrange
        var request = new CreateDescuentoCantidadRequest(10, 101);

        // Act
        var result = _descuentoValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DescuentoPct);
    }

    [Theory]
    [InlineData(0.01)]
    [InlineData(50)]
    [InlineData(100)]
    public void DescuentoValidator_ValidDescuentoPct_ShouldNotHaveError(decimal descuento)
    {
        // Arrange
        var request = new CreateDescuentoCantidadRequest(10, descuento);

        // Act
        var result = _descuentoValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.DescuentoPct);
    }

    #endregion

    #region Helper Methods

    private static CreateProductoRequest CreateValidCreateRequest()
    {
        return new CreateProductoRequest
        {
            Codigo = "PROD-001",
            Descripcion = "Producto de prueba",
            Tipo = "P",
            PrecioUnitario = 1000.00m,
            MonedaId = null,
            UnidadMedida = "UN",
            AlicuotaIva = 21,
            DescuentoPct = null
        };
    }

    private static UpdateProductoRequest CreateValidUpdateRequest()
    {
        return new UpdateProductoRequest
        {
            Codigo = "PROD-001",
            Descripcion = "Producto actualizado",
            Tipo = "P",
            PrecioUnitario = 1500.00m,
            MonedaId = null,
            UnidadMedida = "UN",
            AlicuotaIva = 21,
            DescuentoPct = 10
        };
    }

    #endregion
}
