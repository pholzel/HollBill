using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HolBill.Api.Filters;

/// <summary>
/// Filtro para validación automática de modelos
/// </summary>
public class ValidationFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            var errors = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors.Select(e => new FieldError(
                    ToCamelCase(x.Key),
                    e.ErrorMessage
                )))
                .ToList();

            var errorResponse = new ErrorResponse(
                new ErrorDetail(
                    "VALIDATION_ERROR",
                    "Uno o más campos contienen errores de validación",
                    errors
                )
            );

            context.Result = new BadRequestObjectResult(errorResponse);
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        // No se requiere acción post-ejecución
    }

    private static string ToCamelCase(string str)
    {
        if (string.IsNullOrEmpty(str)) return str;
        
        // Manejar paths con puntos (ej: "tenant.cuit" -> "tenant.cuit")
        if (str.Contains('.'))
        {
            var parts = str.Split('.');
            return string.Join(".", parts.Select(ToCamelCase));
        }
        
        // Manejar índices de arrays (ej: "items[0].name")
        if (str.Contains('['))
        {
            var bracketIndex = str.IndexOf('[');
            var prefix = str[..bracketIndex];
            var suffix = str[bracketIndex..];
            return char.ToLowerInvariant(prefix[0]) + prefix[1..] + suffix;
        }
        
        return char.ToLowerInvariant(str[0]) + str[1..];
    }
}

/// <summary>
/// Respuesta de error para validación
/// </summary>
public record ErrorResponse(ErrorDetail Error);

/// <summary>
/// Detalle del error
/// </summary>
public record ErrorDetail(
    string Code,
    string Message,
    IEnumerable<FieldError>? Details = null
);

/// <summary>
/// Error de campo específico
/// </summary>
public record FieldError(string Field, string Message);
