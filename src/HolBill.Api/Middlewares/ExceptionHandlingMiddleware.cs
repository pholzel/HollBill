using System.Text.Json;
using HolBill.Domain.Exceptions;

namespace HolBill.Api.Middlewares;

/// <summary>
/// Middleware para manejo centralizado de excepciones
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, response) = exception switch
        {
            NotFoundException ex => (
                StatusCodes.Status404NotFound,
                new ErrorResponse(new ErrorDetail(ex.Code, ex.Message))
            ),
            ValidationException ex => (
                StatusCodes.Status400BadRequest,
                new ErrorResponse(new ErrorDetail(ex.Code, ex.Message, ex.Details?.Select(d => new FieldError(d.Field, d.Message))))
            ),
            PlanLimitException ex => (
                StatusCodes.Status422UnprocessableEntity,
                new ErrorResponse(new ErrorDetail(ex.Code, ex.Message))
            ),
            UnauthorizedException ex => (
                StatusCodes.Status401Unauthorized,
                new ErrorResponse(new ErrorDetail(ex.Code, ex.Message))
            ),
            ForbiddenException ex => (
                StatusCodes.Status403Forbidden,
                new ErrorResponse(new ErrorDetail(ex.Code, ex.Message))
            ),
            ConflictException ex => (
                StatusCodes.Status409Conflict,
                new ErrorResponse(new ErrorDetail(ex.Code, ex.Message))
            ),
            ArcaException ex => (
                StatusCodes.Status422UnprocessableEntity,
                new ErrorResponse(new ErrorDetail(ex.Code, ex.Message))
            ),
            DomainException ex => (
                StatusCodes.Status400BadRequest,
                new ErrorResponse(new ErrorDetail(ex.Code, ex.Message))
            ),
            _ => (
                StatusCodes.Status500InternalServerError,
                new ErrorResponse(new ErrorDetail("INTERNAL_ERROR", "Error interno del servidor"))
            )
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Error no controlado: {Message}", exception.Message);
        }
        else
        {
            _logger.LogWarning("Error de dominio: {ExceptionType} - {Message}", 
                exception.GetType().Name, exception.Message);
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
    }
}

/// <summary>
/// Respuesta de error estándar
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
