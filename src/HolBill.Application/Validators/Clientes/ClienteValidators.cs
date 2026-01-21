using FluentValidation;
using HolBill.Application.DTOs.Clientes;

namespace HolBill.Application.Validators.Clientes;

/// <summary>
/// Validador para crear cliente
/// </summary>
public class CreateClienteRequestValidator : AbstractValidator<CreateClienteRequest>
{
    public CreateClienteRequestValidator()
    {
        RuleFor(x => x.TipoDocumento)
            .NotEmpty().WithMessage("El tipo de documento es requerido")
            .Must(BeValidTipoDocumento).WithMessage("Tipo de documento inválido (CUIT, CUIL o DNI)");

        RuleFor(x => x.NumeroDocumento)
            .NotEmpty().WithMessage("El número de documento es requerido")
            .Must((req, num) => BeValidDocumento(req.TipoDocumento, num))
            .WithMessage("Número de documento inválido");

        RuleFor(x => x.RazonSocial)
            .NotEmpty().WithMessage("La razón social es requerida")
            .MaximumLength(150).WithMessage("La razón social no puede exceder 150 caracteres");

        // NombreFantasia (opcional)
        RuleFor(x => x.NombreFantasia)
            .MaximumLength(200).WithMessage("El nombre fantasía no puede exceder 200 caracteres")
            .When(x => !string.IsNullOrEmpty(x.NombreFantasia));

        RuleFor(x => x.CondicionIva)
            .NotEmpty().WithMessage("La condición IVA es requerida")
            .Must(BeValidCondicionIva).WithMessage("Condición IVA inválida");

        RuleFor(x => x.Domicilio)
            .MaximumLength(300).WithMessage("El domicilio no puede exceder 200 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Domicilio));

        RuleFor(x => x.Localidad)
            .MaximumLength(100).WithMessage("La localidad no puede exceder 100 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Localidad));

        RuleFor(x => x.Provincia)
            .MaximumLength(100).WithMessage("La provincia no puede exceder 50 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Provincia));

        RuleFor(x => x.CodigoPostal)
            .MaximumLength(20).WithMessage("El código postal no puede exceder 10 caracteres")
            .When(x => !string.IsNullOrEmpty(x.CodigoPostal));

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("El formato del email es inválido")
            .MaximumLength(150).WithMessage("El email no puede exceder 150 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.Telefono)
            .MaximumLength(50).WithMessage("El teléfono no puede exceder 30 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Telefono));

        RuleFor(x => x.DescuentoPct)
            .InclusiveBetween(0, 100).WithMessage("El descuento debe estar entre 0 y 100")
            .When(x => x.DescuentoPct.HasValue);

        RuleFor(x => x.Notas)
            .MaximumLength(1000).WithMessage("Las notas no pueden exceder 1000 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Notas));
    }

    private static bool BeValidTipoDocumento(string tipo)
    {
        var valid = new[] { "CUIT", "CUIL", "DNI", "PASAPORTE", "OTRO" };
        return valid.Contains(tipo?.ToUpperInvariant());
    }

    private static bool BeValidCondicionIva(string condicion)
    {
        var valid = new[] { "RI", "MO", "CF", "EX", "NR" };
        return valid.Contains(condicion?.ToUpperInvariant());
    }

    private static bool BeValidDocumento(string tipo, string numero)
    {
        if (string.IsNullOrEmpty(numero)) return false;

        return tipo switch
        {
            "CUIT" or "CUIL" => ValidarCuit(numero),
            "DNI" => numero.Length >= 7 && numero.Length <= 8 && numero.All(char.IsDigit),
            _ => false
        };
    }

    private static bool ValidarCuit(string cuit)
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
}

/// <summary>
/// Validador para actualizar cliente
/// </summary>
public class UpdateClienteRequestValidator : AbstractValidator<UpdateClienteRequest>
{
    public UpdateClienteRequestValidator()
    {
        RuleFor(x => x.TipoDocumento)
            .NotEmpty().WithMessage("El tipo de documento es requerido")
            .Must(BeValidTipoDocumento).WithMessage("Tipo de documento inválido (CUIT, CUIL o DNI)");

        RuleFor(x => x.NumeroDocumento)
            .NotEmpty().WithMessage("El número de documento es requerido")
            .Must((req, num) => BeValidDocumento(req.TipoDocumento, num))
            .WithMessage("Número de documento inválido");

        RuleFor(x => x.RazonSocial)
            .NotEmpty().WithMessage("La razón social es requerida")
            .MaximumLength(150).WithMessage("La razón social no puede exceder 150 caracteres");

        RuleFor(x => x.NombreFantasia)
            .MaximumLength(200).WithMessage("El nombre fantasía no puede exceder 200 caracteres")
            .When(x => !string.IsNullOrEmpty(x.NombreFantasia));

        RuleFor(x => x.CondicionIva)
            .NotEmpty().WithMessage("La condición IVA es requerida")
            .Must(BeValidCondicionIva).WithMessage("Condición IVA inválida");

        RuleFor(x => x.Domicilio)
            .MaximumLength(300).WithMessage("El domicilio no puede exceder 200 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Domicilio));

        RuleFor(x => x.Localidad)
            .MaximumLength(100).WithMessage("La localidad no puede exceder 100 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Localidad));

        RuleFor(x => x.Provincia)
            .MaximumLength(100).WithMessage("La provincia no puede exceder 50 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Provincia));

        RuleFor(x => x.CodigoPostal)
            .MaximumLength(20).WithMessage("El código postal no puede exceder 10 caracteres")
            .When(x => !string.IsNullOrEmpty(x.CodigoPostal));

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("El formato del email es inválido")
            .MaximumLength(150).WithMessage("El email no puede exceder 150 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.Telefono)
            .MaximumLength(30).WithMessage("El teléfono no puede exceder 30 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Telefono));

        RuleFor(x => x.DescuentoPct)
            .InclusiveBetween(0, 100).WithMessage("El descuento debe estar entre 0 y 100")
            .When(x => x.DescuentoPct.HasValue);

        RuleFor(x => x.Notas)
            .MaximumLength(1000).WithMessage("Las notas no pueden exceder 1000 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Notas));
    }

    private static bool BeValidTipoDocumento(string tipo)
    {
        var validTypes = new[] { "CUIT", "CUIL", "DNI", "PASAPORTE", "OTRO" };
        return validTypes.Contains(tipo?.ToUpperInvariant());
    }

    private static bool BeValidCondicionIva(string condicion)
    {
        var valid = new[] { "RI", "MO", "CF", "EX", "NR" };
        return valid.Contains(condicion);
    }

    private static bool BeValidDocumento(string tipo, string numero)
    {
        if (string.IsNullOrEmpty(numero)) return false;

        return tipo switch
        {
            "CUIT" or "CUIL" => ValidarCuit(numero),
            "DNI" => numero.Length >= 7 && numero.Length <= 8 && numero.All(char.IsDigit),
            _ => false
        };
    }

    private static bool ValidarCuit(string cuit)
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
}

/// <summary>
/// Validador para filtros de cliente
/// </summary>
public class ClienteFilterRequestValidator : AbstractValidator<ClienteFilterRequest>
{
    public ClienteFilterRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0).WithMessage("La página debe ser mayor a 0");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("El tamaño de página debe estar entre 1 y 100");

        RuleFor(x => x.CondicionIva)
            .Must(BeValidCondicionIva).WithMessage("Condición IVA inválida")
            .When(x => !string.IsNullOrEmpty(x.CondicionIva));
    }

    private static bool BeValidCondicionIva(string? condicion)
    {
        if (string.IsNullOrEmpty(condicion)) return true;
        var valid = new[] { "RI", "MO", "CF", "EX", "NR" };
        return valid.Contains(condicion);
    }
}
