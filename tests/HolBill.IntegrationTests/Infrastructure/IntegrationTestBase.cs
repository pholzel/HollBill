using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using HolBill.Infrastructure.Data.Context;

namespace HolBill.IntegrationTests.Infrastructure;

public abstract class IntegrationTestBase : IClassFixture<CustomWebApplicationFactory<Program>>, IDisposable
{
    protected readonly CustomWebApplicationFactory<Program> Factory;
    protected readonly HttpClient Client;
    protected readonly JsonSerializerOptions JsonOptions;

    protected IntegrationTestBase(CustomWebApplicationFactory<Program> factory)
    {
        Factory = factory;
        Client = factory.CreateClient();
        
        JsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };

        // Configurar autenticación por defecto
        SetupAuthentication();
    }

    protected virtual void SetupAuthentication()
    {
        // Simular un token JWT válido para tests
        // En un escenario real, esto obtendría un token del endpoint de login
        var token = GenerateTestToken();
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    protected virtual string GenerateTestToken()
    {
        // Este es un token de prueba - en producción usaríamos el JwtService real
        // Por ahora, la autenticación está manejada por el middleware que acepta el TestCurrentUserService
        return "test-token";
    }

    protected HolBillDbContext GetDbContext()
    {
        var scope = Factory.Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<HolBillDbContext>();
    }

    protected async Task<T?> GetAsync<T>(string url)
    {
        var response = await Client.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(JsonOptions);
    }

    protected async Task<HttpResponseMessage> GetResponseAsync(string url)
    {
        return await Client.GetAsync(url);
    }

    protected async Task<T?> PostAsync<T>(string url, object? content = null)
    {
        var response = await Client.PostAsJsonAsync(url, content, JsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(JsonOptions);
    }

    protected async Task<HttpResponseMessage> PostResponseAsync(string url, object? content = null)
    {
        return await Client.PostAsJsonAsync(url, content, JsonOptions);
    }

    protected async Task<T?> PutAsync<T>(string url, object content)
    {
        var response = await Client.PutAsJsonAsync(url, content, JsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(JsonOptions);
    }

    protected async Task<HttpResponseMessage> PutResponseAsync(string url, object content)
    {
        return await Client.PutAsJsonAsync(url, content, JsonOptions);
    }

    protected async Task<HttpResponseMessage> PatchResponseAsync(string url, object? content = null)
    {
        var json = content != null ? JsonSerializer.Serialize(content, JsonOptions) : "{}";
        var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
        return await Client.PatchAsync(url, httpContent);
    }

    protected async Task<HttpResponseMessage> DeleteResponseAsync(string url)
    {
        return await Client.DeleteAsync(url);
    }

    public void Dispose()
    {
        Client?.Dispose();
        GC.SuppressFinalize(this);
    }
}

// Modelos de respuesta comunes para tests
public class PaginatedResponse<T>
{
    public List<T> Data { get; set; } = new();
    public PaginationInfo Pagination { get; set; } = new();
}

public class PaginationInfo
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
}

public class ErrorResponse
{
    public ErrorDetail Error { get; set; } = new();
}

public class ErrorDetail
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public List<FieldError>? Details { get; set; }
}

public class FieldError
{
    public string Field { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
