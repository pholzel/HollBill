namespace HolBill.Application.DTOs.Configuracion;

public record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword,
    string ConfirmPassword
);
