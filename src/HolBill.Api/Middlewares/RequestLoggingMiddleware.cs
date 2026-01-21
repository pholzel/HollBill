using System.Diagnostics;
using System.Security.Claims;

namespace HolBill.Api.Middlewares;

/// <summary>
/// Middleware para logging de requests HTTP
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = Guid.NewGuid().ToString("N")[..8];
        
        // Agregar request ID al contexto para correlación
        context.Items["RequestId"] = requestId;

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            
            var userId = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var tenantId = context.User?.FindFirst("tenantId")?.Value;
            
            // Enmascarar información sensible del path
            var path = MaskSensitivePath(context.Request.Path.Value ?? "");
            
            _logger.LogInformation(
                "HTTP {Method} {Path} responded {StatusCode} in {ElapsedMs}ms [RequestId: {RequestId}] [User: {UserId}] [Tenant: {TenantId}]",
                context.Request.Method,
                path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds,
                requestId,
                userId ?? "anonymous",
                tenantId ?? "none"
            );
        }
    }

    private static string MaskSensitivePath(string path)
    {
        // No enmascarar paths ya que no contienen datos sensibles
        // Los datos sensibles van en el body, no en la URL
        return path;
    }
}
