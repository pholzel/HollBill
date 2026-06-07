using FluentValidation;
using HolBill.Application.DTOs.Configuracion;

namespace HolBill.Application.Validators.Configuracion;

/// <summary>
/// Validador para actualizar perfil de usuario
/// </summary>
public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileRequestValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres");
    }
}

/// <summary>
/// Validador para actualizar datos del tenant
/// </summary>
public class UpdateTenantRequestValidator : AbstractValidator<UpdateTenantRequest>
{
    public UpdateTenantRequestValidator()
    {
        RuleFor(x => x.RazonSocial)
            .NotEmpty().WithMessage("La razón social es requerida")
            .MaximumLength(150).WithMessage("La razón social no puede exceder 150 caracteres");

        RuleFor(x => x.NombreFantasia)
            .MaximumLength(100).WithMessage("El nombre de fantasía no puede exceder 100 caracteres")
            .When(x => !string.IsNullOrEmpty(x.NombreFantasia));

        RuleFor(x => x.Domicilio)
            .NotEmpty().WithMessage("El domicilio es requerido")
            .MaximumLength(200).WithMessage("El domicilio no puede exceder 200 caracteres");

        RuleFor(x => x.Localidad)
            .MaximumLength(100).WithMessage("La localidad no puede exceder 100 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Localidad));

        RuleFor(x => x.Provincia)
            .MaximumLength(50).WithMessage("La provincia no puede exceder 50 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Provincia));

        RuleFor(x => x.CodigoPostal)
            .MaximumLength(10).WithMessage("El código postal no puede exceder 10 caracteres")
            .When(x => !string.IsNullOrEmpty(x.CodigoPostal));

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("El formato del email es inválido")
            .MaximumLength(150).WithMessage("El email no puede exceder 150 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.Telefono)
            .MaximumLength(30).WithMessage("El teléfono no puede exceder 30 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Telefono));

        RuleFor(x => x.FechaInicioActividades)
                    .NotEmpty().WithMessage("La fecha de inicio de actividades es requerida")
                    .Must(fecha => fecha <= DateOnly.FromDateTime(DateTime.Today))
                    .WithMessage("La fecha no puede ser futura");            

        // ✅ Validar logo (opcional)
        When(x => !string.IsNullOrWhiteSpace(x.Logo), () =>
        {
            RuleFor(x => x.Logo)
                .Must(BeValidLogoFormat)
                .WithMessage("El logo debe ser Base64 válido (data:image/...) o una URL")
                .Must(NotExceedMaxSize)
                .WithMessage("El logo en Base64 no puede superar 3MB aproximadamente (4MB en Base64)");
        });
    }

    private bool BeValidLogoFormat(string? logo)
    {
        if (string.IsNullOrWhiteSpace(logo)) return true;

        // Permitir Base64
        if (logo.StartsWith("data:image/")) return true;

        // Permitir URLs
        if (logo.StartsWith("http://") || logo.StartsWith("https://") || logo.StartsWith("/"))
            return true;

        return false;
    }

    /// <summary>
    /// Valida que el logo Base64 no exceda el tamaño máximo
    /// </summary>
    private bool NotExceedMaxSize(string? logo)
    {
        if (string.IsNullOrWhiteSpace(logo))
            return true;

        // Solo aplicar a Base64
        if (!logo.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase))
            return true;

        try
        {
            var commaIndex = logo.IndexOf(',');
            if (commaIndex == -1) return false;

            var base64Data = logo.Substring(commaIndex + 1);
            var bytes = Convert.FromBase64String(base64Data);

            // Máximo 2MB en bytes (Base64 es ~33% más grande, así que ~2.7MB en Base64)
            const int maxSizeBytes = 2 * 1024 * 1024;
            return bytes.Length <= maxSizeBytes;
        }
        catch
        {
            return false;
        }
    }        
}

/// <summary>
/// Validador para crear punto de venta
/// </summary>
public class CreatePuntoVentaRequestValidator : AbstractValidator<CreatePuntoVentaRequest>
{
    public CreatePuntoVentaRequestValidator()
    {
        RuleFor(x => x.Numero)
            .InclusiveBetween(1, 99999).WithMessage("El número de punto de venta debe estar entre 1 y 99999");

        RuleFor(x => x.Nombre)
            .MaximumLength(50).WithMessage("El nombre no puede exceder 50 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Nombre));

        RuleFor(x => x.Domicilio)
            .MaximumLength(200).WithMessage("El domicilio no puede exceder 200 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Domicilio));
    }
}

/// <summary>
/// Validador para actualizar punto de venta
/// </summary>
public class UpdatePuntoVentaRequestValidator : AbstractValidator<UpdatePuntoVentaRequest>
{
    public UpdatePuntoVentaRequestValidator()
    {
        RuleFor(x => x.Nombre)
            .MaximumLength(50).WithMessage("El nombre no puede exceder 50 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Nombre));

        RuleFor(x => x.Domicilio)
            .MaximumLength(200).WithMessage("El domicilio no puede exceder 200 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Domicilio));
    }
}
