using HolBill.Application.DTOs.Auth;

using HolBill.Application.Services.Auth;
namespace HolBill.Application.Services.Auth;

/// <summary>
/// Interfaz para el servicio de autenticación.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Registra un nuevo usuario y tenant.
    /// </summary>
    Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);

    /// <summary>
    /// Autentica un usuario.
    /// </summary>
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);

    /// <summary>
    /// Renueva el token de acceso.
    /// </summary>
    Task<LoginResponse> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken ct = default);

    /// <summary>
    /// Verifica el email del usuario.
    /// </summary>
    Task<MessageResponse> VerifyEmailAsync(VerifyEmailRequest request, CancellationToken ct = default);

    /// <summary>
    /// Solicita recuperación de contraseña.
    /// </summary>
    Task<MessageResponse> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken ct = default);

    /// <summary>
    /// Restablece la contraseña.
    /// </summary>
    Task<MessageResponse> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct = default);

    /// <summary>
    /// Cambia la contraseña del usuario autenticado.
    /// </summary>
    Task<MessageResponse> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default);
}
