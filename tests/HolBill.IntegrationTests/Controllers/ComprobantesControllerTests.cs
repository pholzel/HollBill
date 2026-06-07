using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using HolBill.IntegrationTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using HolBill.Infrastructure.Data.Context;
using HolBill.Domain.Entities;
using HolBill.Domain.Enums;
using Xunit;

namespace HolBill.IntegrationTests.Controllers;

public class ComprobantesControllerTests : IntegrationTestBase
{
    public ComprobantesControllerTests(CustomWebApplicationFactory<Program> factory) 
        : base(factory) { }

    #region GET /comprobantes

    [Fact]
    public async Task GetAll_ReturnsEmptyList_WhenNoComprobantes()
    {
        // Act
        var response = await GetAsync<PaginatedResponse<ComprobanteListDto>>("/api/v1/comprobantes");

        // Assert
        response.Should().NotBeNull();
        response!.Data.Should().BeEmpty();
        response.Pagination.TotalCount.Should().Be(0);
    }

    [Fact]
    public async Task GetAll_ReturnsPaginatedList_WhenComprobantesExist()
    {
        // Arrange
        await SeedComprobante("FC", 1, EstadoComprobante.EMITIDA);
        await SeedComprobante("FC", 2, EstadoComprobante.EMITIDA);

        // Act
        var response = await GetAsync<PaginatedResponse<ComprobanteListDto>>("/api/v1/comprobantes");

        // Assert
        response.Should().NotBeNull();
        response!.Data.Should().HaveCount(2);
        response.Pagination.TotalCount.Should().Be(2);
    }

    [Fact]
    public async Task GetAll_FiltersbyEstado_WhenEstadoProvided()
    {
        // Arrange
        await SeedComprobante("FC", 1, EstadoComprobante.EMITIDA);
        await SeedComprobante("FC", 2, EstadoComprobante.ENVIADA);

        // Act
        var response = await GetAsync<PaginatedResponse<ComprobanteListDto>>("/api/v1/comprobantes?estado=EMITIDA");

        // Assert
        response.Should().NotBeNull();
        response!.Data.Should().HaveCount(1);
        response.Data.First().Estado.Should().Be("EMITIDA");
    }

    [Fact]
    public async Task GetAll_FiltersByTipo_WhenTipoProvided()
    {
        // Arrange
        await SeedComprobante("FC", 1, EstadoComprobante.EMITIDA);
        await SeedComprobante("FB", 2, EstadoComprobante.EMITIDA);

        // Act
        var response = await GetAsync<PaginatedResponse<ComprobanteListDto>>("/api/v1/comprobantes?tipo=FC");

        // Assert
        response.Should().NotBeNull();
        response!.Data.Should().HaveCount(1);
        response.Data.First().TipoComprobante.Should().Be("FC");
    }

    [Fact]
    public async Task GetAll_FiltersByFechaDesde_WhenFechaDesdeProvided()
    {
        // Arrange
        await SeedComprobante("FC", 1, EstadoComprobante.EMITIDA, DateTime.Today.AddDays(-10));
        await SeedComprobante("FC", 2, EstadoComprobante.EMITIDA, DateTime.Today);

        // Act
        var fechaDesde = DateTime.Today.AddDays(-5).ToString("yyyy-MM-dd");
        var response = await GetAsync<PaginatedResponse<ComprobanteListDto>>($"/api/v1/comprobantes?fechaDesde={fechaDesde}");

        // Assert
        response.Should().NotBeNull();
        response!.Data.Should().HaveCount(1);
    }

    #endregion

    #region GET /comprobantes/{id}

    [Fact]
    public async Task GetById_ReturnsComprobante_WhenExists()
    {
        // Arrange
        var comprobante = await SeedComprobante("FC", 1, EstadoComprobante.EMITIDA);

        // Act
        var response = await GetAsync<ComprobanteDetailDto>($"/api/v1/comprobantes/{comprobante.Id}");

        // Assert
        response.Should().NotBeNull();
        response!.Id.Should().Be(comprobante.Id);
        response.TipoComprobante.Should().Be("FC");
        response.NumeroComprobante.Should().Be(1);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenNotExists()
    {
        // Act
        var response = await GetResponseAsync($"/api/v1/comprobantes/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region POST /comprobantes

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenNoDetalles()
    {
        // Arrange
        var cliente = await SeedCliente();
        var request = new CreateComprobanteRequest(
            PuntoVentaId: TestConstants.PuntoVentaId,
            ClienteId: cliente.Id,
            ClienteOcasional: null,
            Fecha: DateTime.Today,
            MonedaId: TestConstants.MonedaArsId,
            TipoCambio: 1,
            Observaciones: null,
            TipoComprobante: null,
            ComprobanteRelId: null,
            Detalles: new List<CreateComprobanteDetalleRequest>()
        );

        // Act
        var response = await PostResponseAsync("/api/v1/comprobantes", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenNoClienteAndNoClienteOcasional()
    {
        // Arrange
        var producto = await SeedProducto();
        var request = new CreateComprobanteRequest(
            PuntoVentaId: TestConstants.PuntoVentaId,
            ClienteId: null,
            ClienteOcasional: null,
            Fecha: DateTime.Today,
            MonedaId: TestConstants.MonedaArsId,
            TipoCambio: 1,
            Observaciones: null,
            TipoComprobante: null,
            ComprobanteRelId: null,
            Detalles: new List<CreateComprobanteDetalleRequest>
            {
                new(producto.Id, null, 1, producto.PrecioUnitario, 0)
            }
        );

        // Act
        var response = await PostResponseAsync("/api/v1/comprobantes", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenPuntoVentaNotFound()
    {
        // Arrange
        var cliente = await SeedCliente();
        var producto = await SeedProducto();
        var request = new CreateComprobanteRequest(
            PuntoVentaId: Guid.NewGuid(),
            ClienteId: cliente.Id,
            ClienteOcasional: null,
            Fecha: DateTime.Today,
            MonedaId: TestConstants.MonedaArsId,
            TipoCambio: 1,
            Observaciones: null,
            TipoComprobante: null,
            ComprobanteRelId: null,
            Detalles: new List<CreateComprobanteDetalleRequest>
            {
                new(producto.Id, null, 1, producto.PrecioUnitario, 0)
            }
        );

        // Act
        var response = await PostResponseAsync("/api/v1/comprobantes", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region GET /comprobantes/{id}/pdf

    [Fact]
    public async Task GetPdf_ReturnsNotFound_WhenComprobanteNotExists()
    {
        // Act
        var response = await GetResponseAsync($"/api/v1/comprobantes/{Guid.NewGuid()}/pdf");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetPdf_ReturnsPdf_WhenComprobanteExists()
    {
        // Arrange
        var comprobante = await SeedComprobante("FC", 1, EstadoComprobante.EMITIDA);

        // Act
        var response = await GetResponseAsync($"/api/v1/comprobantes/{comprobante.Id}/pdf");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/pdf");
    }

    #endregion

    #region POST /comprobantes/{id}/enviar-email

    [Fact]
    public async Task EnviarEmail_ReturnsNotFound_WhenComprobanteNotExists()
    {
        // Arrange
        var request = new EnviarEmailRequest(null, null);

        // Act
        var response = await PostResponseAsync($"/api/v1/comprobantes/{Guid.NewGuid()}/enviar-email", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task EnviarEmail_ReturnsOk_WhenComprobanteExists()
    {
        // Arrange
        var comprobante = await SeedComprobante("FC", 1, EstadoComprobante.EMITIDA, clienteEmail: "test@example.com");
        var request = new EnviarEmailRequest(null, null);

        // Act
        var response = await PostResponseAsync($"/api/v1/comprobantes/{comprobante.Id}/enviar-email", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    #endregion

    #region DELETE /comprobantes/{id}

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenBorrador()
    {
        // Arrange
        var comprobante = await SeedComprobante("FC", null, EstadoComprobante.BORRADOR);

        // Act
        var response = await DeleteResponseAsync($"/api/v1/comprobantes/{comprobante.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Delete_ReturnsBadRequest_WhenEmitida()
    {
        // Arrange
        var comprobante = await SeedComprobante("FC", 1, EstadoComprobante.EMITIDA);

        // Act
        var response = await DeleteResponseAsync($"/api/v1/comprobantes/{comprobante.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenNotExists()
    {
        // Act
        var response = await DeleteResponseAsync($"/api/v1/comprobantes/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region Helpers

    private async Task<Comprobante> SeedComprobante(
        string tipo, 
        long? numero, 
        EstadoComprobante estado,
        DateTime? fecha = null,
        string? clienteEmail = null)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HolBillDbContext>();

        var comprobante = new Comprobante
        {
            Id = Guid.NewGuid(),
            TenantId = TestConstants.TenantId,
            PuntoVentaId = TestConstants.PuntoVentaId,
            ClienteId = null,
            TipoComprobante = Enum.Parse<TipoComprobante>(tipo),
            NumeroComprobante = numero,
            Fecha = fecha ?? DateTime.Today,
            ClienteTipoDoc = TipoDocumento.DNI,
            ClienteNumeroDoc = "12345678",
            ClienteRazonSocial = "Consumidor Final",
            ClienteCondicionIva = CondicionIva.CF,
            ClienteDomicilio = "Domicilio Test",
            MonedaId = TestConstants.MonedaArsId,
            TipoCambio = 1,
            Subtotal = 10000,
            TotalIva = 0,
            Total = 10000,
            CAE = numero.HasValue ? "12345678901234" : null,
            CAEVencimiento = numero.HasValue ? DateOnly.FromDateTime(DateTime.Today.AddDays(10)) : null,
            Estado = estado,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = TestConstants.UserId
        };

        context.Comprobantes.Add(comprobante);
        await context.SaveChangesAsync();

        return comprobante;
    }

    private async Task<Cliente> SeedCliente()
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HolBillDbContext>();

        var cliente = new Cliente
        {
            Id = Guid.NewGuid(),
            TenantId = TestConstants.TenantId,
            TipoDocumento = TipoDocumento.CUIT,
            NumeroDocumento = GenerateValidCuit(),
            RazonSocial = "Cliente Test",
            CondicionIva = CondicionIva.CF,
            Email = "cliente@test.com",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = TestConstants.UserId
        };

        context.Clientes.Add(cliente);
        await context.SaveChangesAsync();

        return cliente;
    }

    private async Task<Producto> SeedProducto()
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HolBillDbContext>();

        var codigo = $"PROD-{Guid.NewGuid():N}";
        var producto = new Producto
        {
            Id = Guid.NewGuid(),
            TenantId = TestConstants.TenantId,
            Codigo = codigo.Length > 20 ? codigo.Substring(0, 20) : codigo,
            Descripcion = "Producto Test",
            Tipo = TipoProducto.P,
            PrecioUnitario = 10000,
            MonedaId = TestConstants.MonedaArsId,
            UnidadMedida = UnidadMedida.UN,
            AlicuotaIva = 21,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = TestConstants.UserId
        };

        context.Productos.Add(producto);
        await context.SaveChangesAsync();

        return producto;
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

    private record ComprobanteListDto(
        Guid Id,
        string TipoComprobante,
        long? NumeroComprobante,
        string NumeroFormateado,
        DateTime Fecha,
        string ClienteRazonSocial,
        decimal Total,
        string Estado,
        string? CAE
    );

    private record ComprobanteDetailDto(
        Guid Id,
        string TipoComprobante,
        long? NumeroComprobante,
        string NumeroFormateado,
        DateTime Fecha,
        decimal Subtotal,
        decimal TotalIva,
        decimal Total,
        string Estado,
        string? CAE,
        DateTime? CAEVencimiento,
        string? PdfUrl,
        string? Observaciones,
        DateTime CreatedAt
    );

    private record CreateComprobanteRequest(
        Guid PuntoVentaId,
        Guid? ClienteId,
        ClienteOcasionalRequest? ClienteOcasional,
        DateTime Fecha,
        Guid MonedaId,
        decimal TipoCambio,
        string? Observaciones,
        string? TipoComprobante,
        Guid? ComprobanteRelId,
        List<CreateComprobanteDetalleRequest> Detalles
    );

    private record ClienteOcasionalRequest(
        string TipoDocumento,
        string NumeroDocumento,
        string RazonSocial,
        string CondicionIva,
        string? Domicilio,
        bool GuardarCliente
    );

    private record CreateComprobanteDetalleRequest(
        Guid? ProductoId,
        ProductoOcasionalRequest? ProductoOcasional,
        decimal Cantidad,
        decimal PrecioUnitario,
        decimal DescuentoPct
    );

    private record ProductoOcasionalRequest(
        string Descripcion,
        string UnidadMedida,
        decimal AlicuotaIva,
        bool GuardarProducto
    );

    private record EnviarEmailRequest(string? Email, string? Mensaje);

    #endregion
}
