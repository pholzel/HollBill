namespace HolBill.Application.DTOs.Auth;

/// <summary>
/// Request para refresh de token
/// </summary>
public record RefreshTokenRequest
{
    public string RefreshToken { get; init; } = string.Empty;
}

/// <summary>
/// Response del refresh token
/// </summary>
public record RefreshTokenResponse
{
    public string AccessToken { get; init; } = string.Empty;
    public string RefreshToken { get; init; } = string.Empty;
    public int ExpiresIn { get; init; }
}

/// <summary>
/// Request para verificar email
/// </summary>
public record VerifyEmailRequest
{
    public string Token { get; init; } = string.Empty;
}

/// <summary>
/// Request para solicitar recuperación de contraseña
/// </summary>
public record ForgotPasswordRequest
{
    public string Email { get; init; } = string.Empty;
}

/// <summary>
/// Request para restablecer contraseña
/// </summary>
public record ResetPasswordRequest
{
    public string Token { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string ConfirmPassword { get; init; } = string.Empty;
}

/// <summary>
/// Request para cambiar contraseña (usuario autenticado)
/// </summary>
public record ChangePasswordRequest
{
    public string CurrentPassword { get; init; } = string.Empty;
    public string NewPassword { get; init; } = string.Empty;
    public string ConfirmPassword { get; init; } = string.Empty;
}

/// <summary>
/// Response genérica con mensaje
/// </summary>
public record MessageResponse
{
    public string Message { get; init; } = string.Empty;
    
    public static MessageResponse Create(string message) => new() { Message = message };
}

/// <summary>
/// Response para verificación de email
/// </summary>
public record VerifyEmailResponse(string Message);

/// <summary>
/// Response para solicitud de recuperación de contraseña
/// </summary>
public record ForgotPasswordResponse(string Message);

/// <summary>
/// Response para restablecimiento de contraseña
/// </summary>
public record ResetPasswordResponse(string Message);
