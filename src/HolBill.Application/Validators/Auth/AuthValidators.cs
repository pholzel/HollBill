using FluentValidation;
using HolBill.Application.DTOs.Auth;

namespace HolBill.Application.Validators.Auth;

/// <summary>
/// Validador para registro de usuario
/// </summary>
public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es requerido")
            .EmailAddress().WithMessage("El formato del email es inválido")
            .MaximumLength(150).WithMessage("El email no puede exceder 150 caracteres");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es requerida")
            .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres")
            .Matches(@"[A-Z]").WithMessage("La contraseña debe contener al menos una mayúscula")
            .Matches(@"[0-9]").WithMessage("La contraseña debe contener al menos un número");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres");

        RuleFor(x => x.Tenant)
            .NotNull().WithMessage("Los datos fiscales son requeridos")
            .SetValidator(new TenantRegistroRequestValidator());
    }
}

/// <summary>
/// Validador para datos fiscales en registro
/// </summary>
public class TenantRegistroRequestValidator : AbstractValidator<TenantRegistroRequest>
{
    public TenantRegistroRequestValidator()
    {
        RuleFor(x => x.Cuit)
            .NotEmpty().WithMessage("El CUIT es requerido")
            .Length(11).WithMessage("El CUIT debe tener 11 dígitos")
            .Matches(@"^\d{11}$").WithMessage("El CUIT solo debe contener números")
            .Must(BeValidCuit).WithMessage("El CUIT es inválido (dígito verificador incorrecto)");

        RuleFor(x => x.RazonSocial)
            .NotEmpty().WithMessage("La razón social es requerida")
            .MaximumLength(150).WithMessage("La razón social no puede exceder 150 caracteres");

        RuleFor(x => x.CondicionIva)
            .NotEmpty().WithMessage("La condición IVA es requerida")
            .Must(BeValidCondicionIva).WithMessage("La condición IVA es inválida");

        RuleFor(x => x.Domicilio)
            .NotEmpty().WithMessage("El domicilio es requerido")
            .MaximumLength(200).WithMessage("El domicilio no puede exceder 200 caracteres");

        RuleFor(x => x.FechaInicioActividades)
            .NotEmpty().WithMessage("La fecha de inicio de actividades es requerida")
            .Must(fecha => fecha <= DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("La fecha no puede ser futura");    
    }

    private static bool BeValidCuit(string cuit)
    {
        if (string.IsNullOrEmpty(cuit) || cuit.Length != 11 || !cuit.All(char.IsDigit))
            return false;

        int[] mult = { 5, 4, 3, 2, 7, 6, 5, 4, 3, 2 };
        int sum = 0;
        for (int i = 0; i < 10; i++)
            sum += int.Parse(cuit[i].ToString()) * mult[i];

        int checkDigit = 11 - (sum % 11);
        if (checkDigit == 11) checkDigit = 0;
        if (checkDigit == 10) return false;

        return checkDigit == int.Parse(cuit[10].ToString());
    }

    private static bool BeValidCondicionIva(string condicion)
    {
        var valid = new[] { "RI", "MO", "CF", "EX", "NR" };
        return valid.Contains(condicion);
    }
}

/// <summary>
/// Validador para login
/// </summary>
public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es requerido")
            .EmailAddress().WithMessage("El formato del email es inválido");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es requerida");
    }
}

/// <summary>
/// Validador para refresh token
/// </summary>
public class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
{
    public RefreshTokenRequestValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("El refresh token es requerido");
    }
}

/// <summary>
/// Validador para verificar email
/// </summary>
public class VerifyEmailRequestValidator : AbstractValidator<VerifyEmailRequest>
{
    public VerifyEmailRequestValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("El token es requerido");
    }
}

/// <summary>
/// Validador para solicitar recuperación de contraseña
/// </summary>
public class ForgotPasswordRequestValidator : AbstractValidator<ForgotPasswordRequest>
{
    public ForgotPasswordRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es requerido")
            .EmailAddress().WithMessage("El formato del email es inválido");
    }
}

/// <summary>
/// Validador para restablecer contraseña
/// </summary>
public class ResetPasswordRequestValidator : AbstractValidator<ResetPasswordRequest>
{
    public ResetPasswordRequestValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("El token es requerido");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es requerida")
            .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres")
            .Matches(@"[A-Z]").WithMessage("La contraseña debe contener al menos una mayúscula")
            .Matches(@"[0-9]").WithMessage("La contraseña debe contener al menos un número");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password).WithMessage("Las contraseñas no coinciden");
    }
}

/// <summary>
/// Validador para cambiar contraseña
/// </summary>
public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("La contraseña actual es requerida");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("La nueva contraseña es requerida")
            .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres")
            .Matches(@"[A-Z]").WithMessage("La contraseña debe contener al menos una mayúscula")
            .Matches(@"[0-9]").WithMessage("La contraseña debe contener al menos un número")
            .NotEqual(x => x.CurrentPassword).WithMessage("La nueva contraseña debe ser diferente a la actual");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.NewPassword).WithMessage("Las contraseñas no coinciden");
    }
}
