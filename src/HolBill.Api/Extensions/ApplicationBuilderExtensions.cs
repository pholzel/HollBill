using HolBill.Api.Middlewares;

namespace HolBill.Api.Extensions;

/// <summary>
/// Extensiones para configuración del pipeline de la aplicación
/// </summary>
public static class ApplicationBuilderExtensions
{
    /// <summary>
    /// Configura los middlewares personalizados de HolBill
    /// </summary>
    public static IApplicationBuilder UseHolBillMiddlewares(this IApplicationBuilder app)
    {
        // Orden importante: ExceptionHandling debe ser primero para capturar todas las excepciones
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        app.UseMiddleware<SecurityHeadersMiddleware>();
        app.UseMiddleware<RequestLoggingMiddleware>();
        app.UseMiddleware<DatabaseErrorHandlingMiddleware>();

        return app;
    }

    /// <summary>
    /// Configura Swagger en ambiente de desarrollo
    /// </summary>
    public static IApplicationBuilder UseSwaggerInDevelopment(this IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "HolBill API v1");
                options.RoutePrefix = "swagger";
                options.DocumentTitle = "HolBill API - Swagger UI";
                options.DefaultModelsExpandDepth(-1); // Ocultar modelos por defecto
            });
        }

        return app;
    }

    /// <summary>
    /// Configura el pipeline completo de seguridad
    /// </summary>
    public static IApplicationBuilder UseSecurityPipeline(this IApplicationBuilder app)
    {
        // HTTPS redirection
        app.UseHttpsRedirection();

        // HSTS (solo en producción)
        app.UseHsts();

        // CORS
        app.UseCors("HolBillCors");

        // Rate limiting
        app.UseRateLimiter();

        // Authentication & Authorization
        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }
}
