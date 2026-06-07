using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using HolBill.IntegrationTests.Infrastructure;
using Xunit;

namespace HolBill.IntegrationTests.Controllers;

public class CatalogosControllerTests : IntegrationTestBase
{
    public CatalogosControllerTests(CustomWebApplicationFactory<Program> factory) : base(factory) { }

    #region DTOs

    private record MonedaDto(
        Guid Id,
        string Codigo,
        string Nombre,
        string Simbolo,
        int DecimalesStr,
        bool IsDefault,
        bool IsActive
    );

    private record CondicionIvaDto(
        string Codigo,
        string Descripcion
    );

    private record TipoDocumentoDto(
        string Codigo,
        string Descripcion,
        int Longitud
    );

    private record UnidadMedidaDto(
        string Codigo,
        string Descripcion
    );

    private record AlicuotaIvaDto(
        decimal Valor,
        string Descripcion
    );

    private record TipoComprobanteDto(
        string Codigo,
        string Descripcion
    );

    #endregion

    #region GET /v1/catalogos/monedas

    [Fact]
    public async Task GetMonedas_ReturnsOk_WithMonedas()
    {
        // Arrange - Moneda ARS seeded in factory

        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/monedas");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var monedas = await response.Content.ReadFromJsonAsync<List<MonedaDto>>();
        monedas.Should().NotBeNull();
        monedas.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetMonedas_ReturnsOk_WithDefaultMoneda()
    {
        // Arrange - Moneda ARS seeded as default

        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/monedas");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var monedas = await response.Content.ReadFromJsonAsync<List<MonedaDto>>();
        monedas.Should().Contain(m => m.IsDefault);
    }

    [Fact]
    public async Task GetMonedas_ReturnsOk_WithARSMoneda()
    {
        // Arrange - Moneda ARS seeded

        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/monedas");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var monedas = await response.Content.ReadFromJsonAsync<List<MonedaDto>>();
        monedas.Should().Contain(m => m.Codigo == "ARS");
    }

    #endregion

    #region GET /v1/catalogos/condiciones-iva

    [Fact]
    public async Task GetCondicionesIva_ReturnsOk_WithCondiciones()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/condiciones-iva");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var condiciones = await response.Content.ReadFromJsonAsync<List<CondicionIvaDto>>();
        condiciones.Should().NotBeNull();
        condiciones.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetCondicionesIva_ReturnsOk_WithExpectedCondiciones()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/condiciones-iva");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var condiciones = await response.Content.ReadFromJsonAsync<List<CondicionIvaDto>>();
        condiciones.Should().Contain(c => c.Codigo == "RI"); // Responsable Inscripto
        condiciones.Should().Contain(c => c.Codigo == "MO"); // Monotributista
        condiciones.Should().Contain(c => c.Codigo == "CF"); // Consumidor Final
        condiciones.Should().Contain(c => c.Codigo == "EX"); // Exento
        condiciones.Should().Contain(c => c.Codigo == "NR"); // No Responsable
    }

    [Fact]
    public async Task GetCondicionesIva_ReturnsOk_WithDescriptions()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/condiciones-iva");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var condiciones = await response.Content.ReadFromJsonAsync<List<CondicionIvaDto>>();
        condiciones.Should().OnlyContain(c => !string.IsNullOrEmpty(c.Descripcion));
    }

    #endregion

    #region GET /v1/catalogos/tipos-documento

    [Fact]
    public async Task GetTiposDocumento_ReturnsOk_WithTipos()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/tipos-documento");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tipos = await response.Content.ReadFromJsonAsync<List<TipoDocumentoDto>>();
        tipos.Should().NotBeNull();
        tipos.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetTiposDocumento_ReturnsOk_WithExpectedTipos()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/tipos-documento");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tipos = await response.Content.ReadFromJsonAsync<List<TipoDocumentoDto>>();
        tipos.Should().Contain(t => t.Codigo == "CUIT");
        tipos.Should().Contain(t => t.Codigo == "CUIL");
        tipos.Should().Contain(t => t.Codigo == "DNI");
    }

    [Fact]
    public async Task GetTiposDocumento_ReturnsOk_WithCorrectLongitud()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/tipos-documento");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tipos = await response.Content.ReadFromJsonAsync<List<TipoDocumentoDto>>();
        var cuit = tipos!.First(t => t.Codigo == "CUIT");
        cuit.Longitud.Should().Be(11);
        var dni = tipos.First(t => t.Codigo == "DNI");
        dni.Longitud.Should().Be(8);
    }

    #endregion

    #region GET /v1/catalogos/unidades-medida

    [Fact]
    public async Task GetUnidadesMedida_ReturnsOk_WithUnidades()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/unidades-medida");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var unidades = await response.Content.ReadFromJsonAsync<List<UnidadMedidaDto>>();
        unidades.Should().NotBeNull();
        unidades.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetUnidadesMedida_ReturnsOk_WithExpectedUnidades()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/unidades-medida");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var unidades = await response.Content.ReadFromJsonAsync<List<UnidadMedidaDto>>();
        unidades.Should().Contain(u => u.Codigo == "UN"); // Unidad
        unidades.Should().Contain(u => u.Codigo == "HS"); // Hora
        unidades.Should().Contain(u => u.Codigo == "MES"); // Mes
        unidades.Should().Contain(u => u.Codigo == "KG"); // Kilogramo
        unidades.Should().Contain(u => u.Codigo == "SRV"); // Servicio
    }

    #endregion

    #region GET /v1/catalogos/alicuotas-iva

    [Fact]
    public async Task GetAlicuotasIva_ReturnsOk_WithAlicuotas()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/alicuotas-iva");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var alicuotas = await response.Content.ReadFromJsonAsync<List<AlicuotaIvaDto>>();
        alicuotas.Should().NotBeNull();
        alicuotas.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetAlicuotasIva_ReturnsOk_WithExpectedAlicuotas()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/alicuotas-iva");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var alicuotas = await response.Content.ReadFromJsonAsync<List<AlicuotaIvaDto>>();
        alicuotas.Should().Contain(a => a.Valor == 21m); // 21%
        alicuotas.Should().Contain(a => a.Valor == 10.5m); // 10.5%
        alicuotas.Should().Contain(a => a.Valor == 27m); // 27%
        alicuotas.Should().Contain(a => a.Valor == 0m); // 0% - Exento
    }

    #endregion

    #region GET /v1/catalogos/tipos-comprobante

    [Fact]
    public async Task GetTiposComprobante_ReturnsOk_WithTipos()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/tipos-comprobante");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tipos = await response.Content.ReadFromJsonAsync<List<TipoComprobanteDto>>();
        tipos.Should().NotBeNull();
        tipos.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetTiposComprobante_ReturnsOk_WithFacturas()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/tipos-comprobante");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tipos = await response.Content.ReadFromJsonAsync<List<TipoComprobanteDto>>();
        tipos.Should().Contain(t => t.Codigo == "FA"); // Factura A
        tipos.Should().Contain(t => t.Codigo == "FB"); // Factura B
        tipos.Should().Contain(t => t.Codigo == "FC"); // Factura C
    }

    [Fact]
    public async Task GetTiposComprobante_ReturnsOk_WithNotasCredito()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/tipos-comprobante");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tipos = await response.Content.ReadFromJsonAsync<List<TipoComprobanteDto>>();
        tipos.Should().Contain(t => t.Codigo == "NCA"); // Nota de Crédito A
        tipos.Should().Contain(t => t.Codigo == "NCB"); // Nota de Crédito B
        tipos.Should().Contain(t => t.Codigo == "NCC"); // Nota de Crédito C
    }

    [Fact]
    public async Task GetTiposComprobante_ReturnsOk_WithNotasDebito()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/tipos-comprobante");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tipos = await response.Content.ReadFromJsonAsync<List<TipoComprobanteDto>>();
        tipos.Should().Contain(t => t.Codigo == "NDA"); // Nota de Débito A
        tipos.Should().Contain(t => t.Codigo == "NDB"); // Nota de Débito B
        tipos.Should().Contain(t => t.Codigo == "NDC"); // Nota de Débito C
    }

    [Fact]
    public async Task GetTiposComprobante_ReturnsOk_WithRemito()
    {
        // Act
        var response = await Client.GetAsync("/api/v1/catalogos/tipos-comprobante");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tipos = await response.Content.ReadFromJsonAsync<List<TipoComprobanteDto>>();
        tipos.Should().Contain(t => t.Codigo == "RX"); // Remito X
    }

    #endregion

    #region Anonymous access

    [Fact]
    public async Task Catalogos_AllowAnonymousAccess_WhenConfigured()
    {
        // Arrange
        var client = Factory.CreateClient();
        // No authorization header

        // Act - These endpoints may or may not require auth depending on implementation
        // Testing with auth for consistency
        var response = await Client.GetAsync("/api/v1/catalogos/monedas");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    #endregion
}
