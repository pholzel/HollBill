using FluentValidation.TestHelper;
using HolBill.Application.DTOs.Comprobantes;
using HolBill.Application.Validators.Comprobantes;
using Xunit;

namespace HolBill.UnitTests.Validators;

public class ComprobanteValidatorTests
{
    private readonly EmitirComprobanteRequestValidator _createValidator;
    private readonly EmitirDetalleRequestValidator _detalleValidator;
    private readonly ClienteOcasionalRequestValidator _clienteOcasionalValidator;

    public ComprobanteValidatorTests()
    {
        _createValidator = new EmitirComprobanteRequestValidator();
        _detalleValidator = new EmitirDetalleRequestValidator();
        _clienteOcasionalValidator = new ClienteOcasionalRequestValidator();
    }

    #region EmitirComprobanteRequestValidator Tests

    [Fact]
    public void CreateValidator_ValidRequest_ShouldNotHaveErrors()
    {
        // Arrange
        var request = CreateValidComprobanteRequest();

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void CreateValidator_EmptyPuntoVentaId_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidComprobanteRequest() with { PuntoVentaId = Guid.Empty };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PuntoVentaId);
    }

    [Fact]
    public void CreateValidator_FutureFecha_ShouldHaveError()
    {
        // Arrange - Fecha más de 10 días en el futuro debe fallar
        var request = CreateValidComprobanteRequest() with { Fecha = DateTime.Today.AddDays(15) };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Fecha);
    }

    [Fact]
    public void CreateValidator_TodayFecha_ShouldNotHaveError()
    {
        // Arrange
        var request = CreateValidComprobanteRequest() with { Fecha = DateTime.Today };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Fecha);
    }

    [Fact]
    public void CreateValidator_PastFecha_ShouldNotHaveError()
    {
        // Arrange
        var request = CreateValidComprobanteRequest() with { Fecha = DateTime.Today.AddDays(-5) };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Fecha);
    }

    [Fact]
    public void CreateValidator_EmptyDetalles_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidComprobanteRequest() with { Detalles = new List<EmitirDetalleRequest>() };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Detalles);
    }

    [Fact]
    public void CreateValidator_NullDetalles_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidComprobanteRequest() with { Detalles = null! };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Detalles);
    }

    [Fact]
    public void CreateValidator_ZeroTipoCambio_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidComprobanteRequest() with { TipoCambio = 0 };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.TipoCambio);
    }

    [Fact]
    public void CreateValidator_NegativeTipoCambio_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidComprobanteRequest() with { TipoCambio = -1 };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.TipoCambio);
    }

    [Fact]
    public void CreateValidator_PositiveTipoCambio_ShouldNotHaveError()
    {
        // Arrange
        var request = CreateValidComprobanteRequest() with { TipoCambio = 1050.50m };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.TipoCambio);
    }

    [Fact]
    public void CreateValidator_NoClienteIdAndNoClienteOcasional_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidComprobanteRequest() with 
        { 
            ClienteId = null, 
            ClienteOcasional = null 
        };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveAnyValidationError();
    }

    [Fact]
    public void CreateValidator_WithClienteId_ShouldNotHaveError()
    {
        // Arrange
        var request = CreateValidComprobanteRequest() with 
        { 
            ClienteId = Guid.NewGuid(), 
            ClienteOcasional = null 
        };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.ClienteId);
    }

    [Fact]
    public void CreateValidator_WithClienteOcasional_ShouldNotHaveError()
    {
        // Arrange
        var clienteOcasional = new ClienteOcasionalRequest
        {
            TipoDocumento = "DNI",
            NumeroDocumento = "12345678",
            RazonSocial = "Consumidor Final",
            CondicionIva = "CF",
            Domicilio = null,
            GuardarCliente = false
        };
        var request = CreateValidComprobanteRequest() with
        {
            ClienteId = null,
            ClienteOcasional = clienteOcasional
        };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void CreateValidator_ObservacionesTooLong_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidComprobanteRequest() with { Observaciones = new string('A', 1001) };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Observaciones);
    }

    [Fact]
    public void CreateValidator_ObservacionesMaxLength_ShouldNotHaveError()
    {
        // Arrange - Máximo 500 caracteres
        var request = CreateValidComprobanteRequest() with { Observaciones = new string('A', 500) };

        // Act
        var result = _createValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Observaciones);
    }

    #endregion

    #region EmitirDetalleRequestValidator Tests

    [Fact]
    public void DetalleValidator_ValidRequest_ShouldNotHaveErrors()
    {
        // Arrange
        var request = CreateValidDetalleRequest();

        // Act
        var result = _detalleValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DetalleValidator_ZeroCantidad_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidDetalleRequest() with { Cantidad = 0 };

        // Act
        var result = _detalleValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Cantidad);
    }

    [Fact]
    public void DetalleValidator_NegativeCantidad_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidDetalleRequest() with { Cantidad = -5 };

        // Act
        var result = _detalleValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Cantidad);
    }

    [Fact]
    public void DetalleValidator_PositiveCantidad_ShouldNotHaveError()
    {
        // Arrange
        var request = CreateValidDetalleRequest() with { Cantidad = 10.5m };

        // Act
        var result = _detalleValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Cantidad);
    }

    [Fact]
    public void DetalleValidator_NegativePrecioUnitario_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidDetalleRequest() with { PrecioUnitario = -100 };

        // Act
        var result = _detalleValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PrecioUnitario);
    }

    [Fact]
    public void DetalleValidator_ZeroPrecioUnitario_ShouldHaveError()
    {
        // Arrange - El precio debe ser mayor a 0
        var request = CreateValidDetalleRequest() with { PrecioUnitario = 0 };

        // Act
        var result = _detalleValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PrecioUnitario);
    }

    [Fact]
    public void DetalleValidator_NegativeDescuentoPct_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidDetalleRequest() with { DescuentoPct = -10 };

        // Act
        var result = _detalleValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DescuentoPct);
    }

    [Fact]
    public void DetalleValidator_DescuentoPctOver100_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidDetalleRequest() with { DescuentoPct = 101 };

        // Act
        var result = _detalleValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DescuentoPct);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    [InlineData(100)]
    public void DetalleValidator_ValidDescuentoPct_ShouldNotHaveError(decimal descuento)
    {
        // Arrange
        var request = CreateValidDetalleRequest() with { DescuentoPct = descuento };

        // Act
        var result = _detalleValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.DescuentoPct);
    }

    [Fact]
    public void DetalleValidator_NoProductoIdAndNoDescripcion_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidDetalleRequest() with 
        { 
            ProductoId = null, 
            Descripcion = null 
        };

        // Act
        var result = _detalleValidator.TestValidate(request);

        // Assert
        result.ShouldHaveAnyValidationError();
    }

    [Fact]
    public void DetalleValidator_WithProductoId_ShouldNotHaveError()
    {
        // Arrange
        var request = CreateValidDetalleRequest() with 
        { 
            ProductoId = Guid.NewGuid(), 
            Descripcion = null 
        };

        // Act
        var result = _detalleValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DetalleValidator_WithDescripcion_ShouldNotHaveError()
    {
        // Arrange
        var request = new EmitirDetalleRequest
        {
            ProductoId = null,
            Descripcion = "Servicio ocasional",
            Cantidad = 1,
            PrecioUnitario = 1000,
            UnidadMedida = "SRV",
            AlicuotaIva = 21,
            DescuentoPct = 0
        };

        // Act
        var result = _detalleValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DetalleValidator_DescripcionTooLong_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidDetalleRequest() with { Descripcion = new string('A', 201) };

        // Act
        var result = _detalleValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Descripcion);
    }

    [Theory]
    [InlineData(21)]
    [InlineData(10.5)]
    [InlineData(27)]
    [InlineData(0)]
    public void DetalleValidator_ValidAlicuotaIva_ShouldNotHaveError(decimal alicuota)
    {
        // Arrange
        var request = new EmitirDetalleRequest
        {
            ProductoId = null,
            Descripcion = "Servicio",
            Cantidad = 1,
            PrecioUnitario = 1000,
            UnidadMedida = "SRV",
            AlicuotaIva = alicuota,
            DescuentoPct = 0
        };

        // Act
        var result = _detalleValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.AlicuotaIva);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(15)]
    [InlineData(100)]
    public void DetalleValidator_InvalidAlicuotaIva_ShouldHaveError(decimal alicuota)
    {
        // Arrange
        var request = new EmitirDetalleRequest
        {
            ProductoId = null,
            Descripcion = "Servicio",
            Cantidad = 1,
            PrecioUnitario = 1000,
            UnidadMedida = "SRV",
            AlicuotaIva = alicuota,
            DescuentoPct = 0
        };

        // Act
        var result = _detalleValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.AlicuotaIva);
    }

    #endregion

    #region ClienteOcasionalRequestValidator Tests

    [Fact]
    public void ClienteOcasionalValidator_ValidRequest_ShouldNotHaveErrors()
    {
        // Arrange
        var request = CreateValidClienteOcasionalRequest();

        // Act
        var result = _clienteOcasionalValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("CUIT")]
    [InlineData("CUIL")]
    [InlineData("DNI")]
    public void ClienteOcasionalValidator_ValidTipoDocumento_ShouldNotHaveError(string tipo)
    {
        // Arrange
        var request = CreateValidClienteOcasionalRequest() with { TipoDocumento = tipo };

        // Act
        var result = _clienteOcasionalValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.TipoDocumento);
    }

    [Theory]
    [InlineData("")]
    [InlineData("INVALID")]
    [InlineData("PASSPORT")]
    public void ClienteOcasionalValidator_InvalidTipoDocumento_ShouldHaveError(string tipo)
    {
        // Arrange
        var request = CreateValidClienteOcasionalRequest() with { TipoDocumento = tipo };

        // Act
        var result = _clienteOcasionalValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.TipoDocumento);
    }

    [Fact]
    public void ClienteOcasionalValidator_EmptyNumeroDocumento_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidClienteOcasionalRequest() with { NumeroDocumento = "" };

        // Act
        var result = _clienteOcasionalValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.NumeroDocumento);
    }

    [Fact]
    public void ClienteOcasionalValidator_ValidCuit_ShouldNotHaveError()
    {
        // Arrange - Valid CUIT with correct check digit
        var request = CreateValidClienteOcasionalRequest() with 
        {
            TipoDocumento = "CUIT",
            NumeroDocumento = "20123456786"  // CUIT válido
        };

        // Act
        var result = _clienteOcasionalValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.NumeroDocumento);
    }

    [Fact]
    public void ClienteOcasionalValidator_InvalidCuitCheckDigit_ShouldHaveError()
    {
        // Arrange - Invalid CUIT with wrong check digit
        var request = CreateValidClienteOcasionalRequest() with 
        { 
            TipoDocumento = "CUIT",
            NumeroDocumento = "20123456789" 
        };

        // Act
        var result = _clienteOcasionalValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.NumeroDocumento);
    }

    [Fact]
    public void ClienteOcasionalValidator_EmptyRazonSocial_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidClienteOcasionalRequest() with { RazonSocial = "" };

        // Act
        var result = _clienteOcasionalValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.RazonSocial);
    }

    [Fact]
    public void ClienteOcasionalValidator_RazonSocialTooLong_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidClienteOcasionalRequest() with { RazonSocial = new string('A', 151) };

        // Act
        var result = _clienteOcasionalValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.RazonSocial);
    }

    [Theory]
    [InlineData("RI")]
    [InlineData("MO")]
    [InlineData("CF")]
    [InlineData("EX")]
    [InlineData("NR")]
    public void ClienteOcasionalValidator_ValidCondicionIva_ShouldNotHaveError(string condicion)
    {
        // Arrange
        var request = CreateValidClienteOcasionalRequest() with { CondicionIva = condicion };

        // Act
        var result = _clienteOcasionalValidator.TestValidate(request);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.CondicionIva);
    }

    [Theory]
    [InlineData("")]
    [InlineData("INVALID")]
    [InlineData("XX")]
    public void ClienteOcasionalValidator_InvalidCondicionIva_ShouldHaveError(string condicion)
    {
        // Arrange
        var request = CreateValidClienteOcasionalRequest() with { CondicionIva = condicion };

        // Act
        var result = _clienteOcasionalValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.CondicionIva);
    }

    [Fact]
    public void ClienteOcasionalValidator_DomicilioTooLong_ShouldHaveError()
    {
        // Arrange
        var request = CreateValidClienteOcasionalRequest() with { Domicilio = new string('A', 201) };

        // Act
        var result = _clienteOcasionalValidator.TestValidate(request);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Domicilio);
    }

    #endregion

    #region Helper Methods

    private static EmitirComprobanteRequest CreateValidComprobanteRequest()
    {
        return new EmitirComprobanteRequest
        {
            PuntoVentaId = Guid.NewGuid(),
            ClienteId = Guid.NewGuid(),
            ClienteOcasional = null,
            Fecha = DateTime.Today,
            MonedaId = null,
            TipoCambio = 1,
            Observaciones = null,
            ComprobanteRelId = null,
            Detalles = new List<EmitirDetalleRequest>
            {
                CreateValidDetalleRequest()
            }
        };
    }

    private static EmitirDetalleRequest CreateValidDetalleRequest()
    {
        return new EmitirDetalleRequest
        {
            ProductoId = Guid.NewGuid(),
            Descripcion = null,
            Cantidad = 5,
            PrecioUnitario = 1000,
            UnidadMedida = null,
            AlicuotaIva = null,
            DescuentoPct = 0
        };
    }

    private static ClienteOcasionalRequest CreateValidClienteOcasionalRequest()
    {
        return new ClienteOcasionalRequest
        {
            TipoDocumento = "DNI",
            NumeroDocumento = "12345678",
            RazonSocial = "Consumidor Final",
            CondicionIva = "CF",
            Domicilio = null,
            GuardarCliente = false
        };
    }

    #endregion
}
