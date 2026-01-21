namespace HolBill.Api.Middlewares;

/// <summary>
/// Middleware para agregar headers de seguridad HTTP
/// </summary>
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Prevenir MIME sniffing
        context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
        
        // Prevenir clickjacking
        context.Response.Headers.Append("X-Frame-Options", "DENY");
        
        // Activar filtro XSS del navegador. Deprecado.
//        context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
        
        // Limitar información de referrer
        context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");

        // Permissions Policy (reemplazo de Feature-Policy)
        context.Response.Headers.Append("Permissions-Policy", 
            "geolocation=(), microphone=(), camera=()");

        // Content Security Policy
        if (!context.Request.Path.StartsWithSegments("/swagger"))
        {
             context.Response.Headers.Append("Content-Security-Policy", 
            "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data: https:; font-src 'self';");
        }

        await _next(context);
    }
}
