// ============================================
// ARCHIVO: HolBill.Api/Middleware/DatabaseErrorHandlingMiddleware.cs
// Middleware para capturar y detallar errores de base de datos
// ============================================

using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HolBill.Api.Middleware;

public class DatabaseErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<DatabaseErrorHandlingMiddleware> _logger;

    public DatabaseErrorHandlingMiddleware(
        RequestDelegate next,
        ILogger<DatabaseErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DbUpdateException ex)
        {
            await HandleDatabaseExceptionAsync(context, ex);
        }
    }

    private async Task HandleDatabaseExceptionAsync(HttpContext context, DbUpdateException exception)
    {
        _logger.LogError(exception, "Error de base de datos detectado");

        var errorDetails = ExtractErrorDetails(exception);
        
        _logger.LogError("Detalles del error: {Details}", JsonSerializer.Serialize(errorDetails));

        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/json";

        var response = new
        {
            error = new
            {
                code = "DATABASE_ERROR",
                message = GetUserFriendlyMessage(exception),
                details = errorDetails
            }
        };

        await context.Response.WriteAsJsonAsync(response);
    }

    private Dictionary<string, object> ExtractErrorDetails(DbUpdateException exception)
    {
        var details = new Dictionary<string, object>();

        // Información de la excepción interna
        if (exception.InnerException != null)
        {
            details["innerExceptionMessage"] = exception.InnerException.Message;
            details["innerExceptionType"] = exception.InnerException.GetType().Name;
        }

        // Información de las entidades afectadas
        if (exception.Entries != null && exception.Entries.Any())
        {
            var entityDetails = new List<object>();
            
            foreach (var entry in exception.Entries)
            {
                var entityInfo = new Dictionary<string, object>
                {
                    ["entityType"] = entry.Entity.GetType().Name,
                    ["state"] = entry.State.ToString()
                };

                // Extraer valores de propiedades
                var properties = new Dictionary<string, object>();
                foreach (var property in entry.CurrentValues.Properties)
                {
                    var value = entry.CurrentValues[property];
                    var maxLength = property.GetMaxLength();
                    var actualLength = value?.ToString()?.Length ?? 0;

                    properties[property.Name] = new
                    {
                        value = value?.ToString() ?? "NULL",
                        actualLength,
                        maxLength,
                        exceedsLimit = maxLength.HasValue && actualLength > maxLength.Value
                    };
                }
                
                entityInfo["properties"] = properties;
                entityDetails.Add(entityInfo);
            }

            details["entities"] = entityDetails;
        }

        // Buscar información específica de longitud de string
        var innerMessage = exception.InnerException?.Message ?? exception.Message;
        if (innerMessage.Contains("String or binary data would be truncated"))
        {
            details["errorType"] = "STRING_TRUNCATION";
            details["hint"] = "Uno o más campos exceden la longitud máxima permitida. Revisa los campos marcados con 'exceedsLimit': true";
        }
        else if (innerMessage.Contains("duplicate key"))
        {
            details["errorType"] = "DUPLICATE_KEY";
            details["hint"] = "Ya existe un registro con estos valores únicos";
        }
        else if (innerMessage.Contains("foreign key constraint"))
        {
            details["errorType"] = "FOREIGN_KEY_VIOLATION";
            details["hint"] = "Referencia a un registro que no existe";
        }

        return details;
    }

    private string GetUserFriendlyMessage(DbUpdateException exception)
    {
        var innerMessage = exception.InnerException?.Message ?? exception.Message;

        if (innerMessage.Contains("String or binary data would be truncated"))
        {
            return "Uno o más campos exceden la longitud máxima permitida. Verifica que los datos no sean demasiado largos.";
        }
        else if (innerMessage.Contains("duplicate key"))
        {
            return "Ya existe un registro con estos valores. Por favor usa valores únicos.";
        }
        else if (innerMessage.Contains("foreign key constraint"))
        {
            return "No se puede completar la operación porque referencia a un registro que no existe.";
        }
        else if (innerMessage.Contains("Cannot insert the value NULL"))
        {
            return "Falta información requerida. Asegúrate de completar todos los campos obligatorios.";
        }

        return "Error al guardar en la base de datos. Por favor revisa los datos ingresados.";
    }
}


// ============================================
// ARCHIVO: HolBill.Api/Extensions/MiddlewareExtensions.cs
// Extension para registrar el middleware
// ============================================

namespace HolBill.Api.Extensions;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseDatabaseErrorHandling(this IApplicationBuilder app)
    {
        return app.UseMiddleware<DatabaseErrorHandlingMiddleware>();
    }
}


// ============================================
// AGREGAR EN Program.cs
// ============================================
/*
// Después de app.UseRouting() y antes de app.UseEndpoints()
app.UseDatabaseErrorHandling();
*/
