// ============================================
// ARCHIVO: HolBill.Application/Features/Clientes/Validators/CreateClienteValidator.cs
// Validador con longitudes explícitas
// ============================================

using FluentValidation;
using HolBill.Application.Features.Clientes.Commands;

namespace HolBill.Application.Features.Clientes.Validators;

public class CreateClienteValidator : AbstractValidator<CreateClienteCommand>
{
    public CreateClienteValidator()
    {
        // TipoDocumento
        RuleFor(x => x.TipoDocumento)
            .NotEmpty().WithMessage("El tipo de documento es requerido")
            .MaximumLength(20).WithMessage("El tipo de documento no puede exceder 20 caracteres")
            .Must(BeValidTipoDocumento).WithMessage("Tipo de documento inválido");

        // NumeroDocumento
        RuleFor(x => x.NumeroDocumento)
            .NotEmpty().WithMessage("El número de documento es requerido")
            .MaximumLength(20).WithMessage("El número de documento no puede exceder 20 caracteres")
            .Matches(@"^[\d-]+$").WithMessage("El número de documento solo puede contener números y guiones");

        // RazonSocial
        RuleFor(x => x.RazonSocial)
            .NotEmpty().WithMessage("La razón social es requerida")
            .MinimumLength(3).WithMessage("La razón social debe tener al menos 3 caracteres")
            .MaximumLength(200).WithMessage("La razón social no puede exceder 200 caracteres");

        // NombreFantasia (opcional)
        RuleFor(x => x.NombreFantasia)
            .MaximumLength(200).WithMessage("El nombre fantasía no puede exceder 200 caracteres")
            .When(x => !string.IsNullOrEmpty(x.NombreFantasia));

        // CondicionIva
        RuleFor(x => x.CondicionIva)
            .NotEmpty().WithMessage("La condición de IVA es requerida")
            .MaximumLength(20).WithMessage("La condición de IVA no puede exceder 20 caracteres")
            .Must(BeValidCondicionIva).WithMessage("Condición de IVA inválida");

        // Domicilio (opcional)
        RuleFor(x => x.Domicilio)
            .MaximumLength(300).WithMessage("El domicilio no puede exceder 300 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Domicilio));

        // Localidad (opcional)
        RuleFor(x => x.Localidad)
            .MaximumLength(100).WithMessage("La localidad no puede exceder 100 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Localidad));

        // Provincia (opcional)
        RuleFor(x => x.Provincia)
            .MaximumLength(100).WithMessage("La provincia no puede exceder 100 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Provincia));

        // CodigoPostal (opcional)
        RuleFor(x => x.CodigoPostal)
            .MaximumLength(20).WithMessage("El código postal no puede exceder 20 caracteres")
            .When(x => !string.IsNullOrEmpty(x.CodigoPostal));

        // Email (opcional)
        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("El email no es válido")
            .MaximumLength(150).WithMessage("El email no puede exceder 150 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Email));

        // Telefono (opcional)
        RuleFor(x => x.Telefono)
            .MaximumLength(50).WithMessage("El teléfono no puede exceder 50 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Telefono));

        // DescuentoPct (opcional)
        RuleFor(x => x.DescuentoPct)
            .InclusiveBetween(0, 100).WithMessage("El descuento debe estar entre 0 y 100")
            .When(x => x.DescuentoPct.HasValue);

        // Notas (opcional)
        RuleFor(x => x.Notas)
            .MaximumLength(1000).WithMessage("Las notas no pueden exceder 1000 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Notas));
    }

    private bool BeValidTipoDocumento(string tipoDocumento)
    {
        var validTypes = new[] { "CUIT", "CUIL", "DNI", "PASAPORTE", "OTRO" };
        return validTypes.Contains(tipoDocumento?.ToUpperInvariant());
    }

    private bool BeValidCondicionIva(string condicionIva)
    {
        var validConditions = new[] { "RI", "MT", "EX", "CF", "NI" };
        return validConditions.Contains(condicionIva?.ToUpperInvariant());
    }
}


// ============================================
// ARCHIVO: HolBill.Application/Features/Clientes/Validators/UpdateClienteValidator.cs
// Validador para actualización
// ============================================

public class UpdateClienteValidator : AbstractValidator<UpdateClienteCommand>
{
    public UpdateClienteValidator()
    {
        // Mismo contenido que CreateClienteValidator pero con UpdateClienteCommand
        // (copiar todo el contenido de arriba reemplazando CreateClienteCommand por UpdateClienteCommand)

        RuleFor(x => x.TipoDocumento)
            .NotEmpty().WithMessage("El tipo de documento es requerido")
            .MaximumLength(20).WithMessage("El tipo de documento no puede exceder 20 caracteres")
            .Must(BeValidTipoDocumento).WithMessage("Tipo de documento inválido");

        RuleFor(x => x.NumeroDocumento)
            .NotEmpty().WithMessage("El número de documento es requerido")
            .MaximumLength(20).WithMessage("El número de documento no puede exceder 20 caracteres")
            .Matches(@"^[\d-]+$").WithMessage("El número de documento solo puede contener números y guiones");

        RuleFor(x => x.RazonSocial)
            .NotEmpty().WithMessage("La razón social es requerida")
            .MinimumLength(3).WithMessage("La razón social debe tener al menos 3 caracteres")
            .MaximumLength(200).WithMessage("La razón social no puede exceder 200 caracteres");

        RuleFor(x => x.NombreFantasia)
            .MaximumLength(200).WithMessage("El nombre fantasía no puede exceder 200 caracteres")
            .When(x => !string.IsNullOrEmpty(x.NombreFantasia));

        RuleFor(x => x.CondicionIva)
            .NotEmpty().WithMessage("La condición de IVA es requerida")
            .MaximumLength(20).WithMessage("La condición de IVA no puede exceder 20 caracteres")
            .Must(BeValidCondicionIva).WithMessage("Condición de IVA inválida");

        RuleFor(x => x.Domicilio)
            .MaximumLength(300).WithMessage("El domicilio no puede exceder 300 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Domicilio));

        RuleFor(x => x.Localidad)
            .MaximumLength(100).WithMessage("La localidad no puede exceder 100 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Localidad));

        RuleFor(x => x.Provincia)
            .MaximumLength(100).WithMessage("La provincia no puede exceder 100 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Provincia));

        RuleFor(x => x.CodigoPostal)
            .MaximumLength(20).WithMessage("El código postal no puede exceder 20 caracteres")
            .When(x => !string.IsNullOrEmpty(x.CodigoPostal));

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("El email no es válido")
            .MaximumLength(150).WithMessage("El email no puede exceder 150 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.Telefono)
            .MaximumLength(50).WithMessage("El teléfono no puede exceder 50 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Telefono));

        RuleFor(x => x.DescuentoPct)
            .InclusiveBetween(0, 100).WithMessage("El descuento debe estar entre 0 y 100")
            .When(x => x.DescuentoPct.HasValue);

        RuleFor(x => x.Notas)
            .MaximumLength(1000).WithMessage("Las notas no pueden exceder 1000 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Notas));
    }

    private bool BeValidTipoDocumento(string tipoDocumento)
    {
        var validTypes = new[] { "CUIT", "CUIL", "DNI", "PASAPORTE", "OTRO" };
        return validTypes.Contains(tipoDocumento?.ToUpperInvariant());
    }

    private bool BeValidCondicionIva(string condicionIva)
    {
        var validConditions = new[] { "RI", "MT", "EX", "CF", "NI" };
        return validConditions.Contains(condicionIva?.ToUpperInvariant());
    }
}
