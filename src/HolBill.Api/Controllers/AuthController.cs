// ============================================
// ARCHIVO: src/HolBill.Api/Controllers/AuthController.cs
// ALINEADO CON: Especificación de APIs v1.0 - Sección 3
// ============================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HolBill.Application.DTOs.Auth;
using HolBill.Application.Services.Auth;

namespace HolBill.Api.Controllers;

/// <summary>
/// Controlador de autenticación.
/// Endpoints públicos para registro, login y gestión de contraseñas.
/// </summary>
[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Registra un nuevo usuario y tenant.
    /// </summary>
    /// <remarks>
    /// Crea una nueva cuenta de usuario junto con su tenant asociado.
    /// Envía un email de verificación al correo proporcionado.
    /// </remarks>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegisterResponse>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken ct)
    {
        var result = await _authService.RegisterAsync(request, ct);
        return CreatedAtAction(nameof(Register), result);
    }

    /// <summary>
    /// Autentica un usuario y retorna tokens de acceso.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken ct)
    {
        var result = await _authService.LoginAsync(request, ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene un nuevo access token usando el refresh token.
    /// </summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RefreshTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<RefreshTokenResponse>> Refresh(
        [FromBody] RefreshTokenRequest request,
        CancellationToken ct)
    {
        var result = await _authService.RefreshTokenAsync(request, ct);
        return Ok(result);
    }

    /// <summary>
    /// Verifica el email del usuario usando el token enviado por email.
    /// </summary>
    [HttpPost("verify-email")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MessageResponse>> VerifyEmail(
        [FromBody] VerifyEmailRequest request,
        CancellationToken ct)
    {
        await _authService.VerifyEmailAsync(request, ct);
        return Ok(new MessageResponse("Email verificado correctamente"));
    }

    /// <summary>
    /// Envía un email con enlace para restablecer la contraseña.
    /// </summary>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<MessageResponse>> ForgotPassword(
        [FromBody] ForgotPasswordRequest request,
        CancellationToken ct)
    {
        await _authService.ForgotPasswordAsync(request, ct);
        return Ok(new MessageResponse("Si el email existe, recibirás instrucciones para restablecer tu contraseña"));
    }

    /// <summary>
    /// Restablece la contraseña usando el token de recuperación.
    /// </summary>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MessageResponse>> ResetPassword(
        [FromBody] ResetPasswordRequest request,
        CancellationToken ct)
    {
        await _authService.ResetPasswordAsync(request, ct);
        return Ok(new MessageResponse("Contraseña restablecida correctamente"));
    }
}

/// <summary>
/// Respuesta genérica con mensaje
/// </summary>
public record MessageResponse(string Message);

/// <summary>
/// Respuesta de error estándar
/// </summary>
public record ErrorResponse(ErrorDetail Error);

public record ErrorDetail(string Code, string Message, IEnumerable<FieldError>? Details = null);

public record FieldError(string Field, string Message);