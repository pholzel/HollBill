using FluentValidation;
using HolBill.Application.DTOs.Comprobantes;

namespace HolBill.Application.Validators.Comprobantes;

/// <summary>
/// Validador para emitir comprobante
/// </summary>
public class EmitirComprobanteRequestValidator : AbstractValidator<EmitirComprobanteRequest>
{
    public EmitirComprobanteRequestValidator()
    {
        RuleFor(x => x.PuntoVentaId)
            .NotEmpty().WithMessage("El punto de venta es requerido");

        RuleFor(x => x.Fecha)
            .NotEmpty().WithMessage("La fecha es requerida")
            .LessThanOrEqualTo(DateTime.Today.AddDays(10))
            .WithMessage("La fecha no puede ser posterior a 10 días desde hoy");

        // Cliente: o tiene ClienteId o tiene ClienteOcasional
        RuleFor(x => x)
            .Must(x => x.ClienteId.HasValue || x.ClienteOcasional != null)
            .WithMessage("Debe especificar un cliente del catálogo o un cliente ocasional");

        RuleFor(x => x.ClienteOcasional)
            .SetValidator(new ClienteOcasionalRequestValidator()!)
            .When(x => x.ClienteOcasional != null);

        RuleFor(x => x.TipoCambio)
            .GreaterThan(0).WithMessage("El tipo de cambio debe ser mayor a 0");

        RuleFor(x => x.Detalles)
            .NotEmpty().WithMessage("Debe incluir al menos un detalle")
            .Must(d => d != null && d.Count() <= 100).WithMessage("No puede exceder 100 líneas");

        RuleForEach(x => x.Detalles)
            .SetValidator(new EmitirDetalleRequestValidator());

        RuleFor(x => x.Observaciones)
            .MaximumLength(500).WithMessage("Las observaciones no pueden exceder 500 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Observaciones));
    }
}

/// <summary>
/// Validador para cliente ocasional
/// </summary>
public class ClienteOcasionalRequestValidator : AbstractValidator<ClienteOcasionalRequest>
{
    public ClienteOcasionalRequestValidator()
    {
        RuleFor(x => x.TipoDocumento)
            .NotEmpty().WithMessage("El tipo de documento es requerido")
            .Must(BeValidTipoDocumento).WithMessage("Tipo de documento inválido");

        RuleFor(x => x.NumeroDocumento)
            .NotEmpty().WithMessage("El número de documento es requerido")
            .Must((req, num) => BeValidDocumento(req.TipoDocumento, num))
            .WithMessage("Número de documento inválido");

        RuleFor(x => x.RazonSocial)
            .NotEmpty().WithMessage("La razón social es requerida")
            .MaximumLength(150).WithMessage("La razón social no puede exceder 150 caracteres");

        RuleFor(x => x.CondicionIva)
            .NotEmpty().WithMessage("La condición IVA es requerida")
            .Must(BeValidCondicionIva).WithMessage("Condición IVA inválida");

        RuleFor(x => x.Domicilio)
            .MaximumLength(200).WithMessage("El domicilio no puede exceder 200 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Domicilio));
    }

    private static bool BeValidTipoDocumento(string tipo)
    {
        var valid = new[] { "CUIT", "CUIL", "DNI" };
        return valid.Contains(tipo);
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
/// Validador para detalle de comprobante
/// </summary>
public class EmitirDetalleRequestValidator : AbstractValidator<EmitirDetalleRequest>
{
    public EmitirDetalleRequestValidator()
    {
        // Si no tiene ProductoId, debe tener descripción completa
        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La descripción es requerida para productos ocasionales")
            .When(x => !x.ProductoId.HasValue);

        RuleFor(x => x.Descripcion)
            .MaximumLength(200).WithMessage("La descripción no puede exceder 200 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Descripcion));

        RuleFor(x => x.Cantidad)
            .GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0")
            .PrecisionScale(15, 4, true).WithMessage("La cantidad tiene demasiados decimales (máximo 4)");

        RuleFor(x => x.PrecioUnitario)
            .GreaterThan(0).WithMessage("El precio debe ser mayor a 0")
            .PrecisionScale(15, 4, true).WithMessage("El precio tiene demasiados decimales (máximo 4)");

        RuleFor(x => x.UnidadMedida)
            .NotEmpty().WithMessage("La unidad de medida es requerida para productos ocasionales")
            .Must(BeValidUnidadMedida).WithMessage("Unidad de medida inválida")
            .When(x => !x.ProductoId.HasValue);

        RuleFor(x => x.AlicuotaIva)
            .Must(BeValidAlicuotaIva).WithMessage("Alícuota IVA inválida")
            .When(x => !x.ProductoId.HasValue && x.AlicuotaIva.HasValue);

        RuleFor(x => x.DescuentoPct)
            .InclusiveBetween(0, 100).WithMessage("El descuento debe estar entre 0 y 100")
            .When(x => x.DescuentoPct.HasValue);
    }

    private static bool BeValidUnidadMedida(string? unidad)
    {
        if (string.IsNullOrEmpty(unidad)) return false;
        var valid = new[] { "UN", "HS", "MES", "KG", "LT", "MT", "M2", "SRV" };
        return valid.Contains(unidad);
    }

    private static bool BeValidAlicuotaIva(decimal? alicuota)
    {
        if (!alicuota.HasValue) return true;
        var valid = new[] { 0m, 2.5m, 5m, 10.5m, 21m, 27m };
        return valid.Contains(alicuota.Value);
    }
}

/// <summary>
/// Validador para filtros de comprobante
/// </summary>
public class ComprobanteFilterRequestValidator : AbstractValidator<ComprobanteFilterRequest>
{
    public ComprobanteFilterRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0).WithMessage("La página debe ser mayor a 0");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("El tamaño de página debe estar entre 1 y 100");

        RuleFor(x => x.Tipo)
            .Must(BeValidTipoComprobante).WithMessage("Tipo de comprobante inválido")
            .When(x => !string.IsNullOrEmpty(x.Tipo));

        RuleFor(x => x.Estado)
            .Must(BeValidEstado).WithMessage("Estado inválido")
            .When(x => !string.IsNullOrEmpty(x.Estado));

        RuleFor(x => x)
            .Must(x => !x.FechaDesde.HasValue || !x.FechaHasta.HasValue || x.FechaDesde <= x.FechaHasta)
            .WithMessage("La fecha desde no puede ser posterior a la fecha hasta");
    }

    private static bool BeValidTipoComprobante(string? tipo)
    {
        if (string.IsNullOrEmpty(tipo)) return true;
        var valid = new[] { "FA", "FB", "FC", "NCA", "NCB", "NCC", "NDA", "NDB", "NDC", "RX" };
        return valid.Contains(tipo);
    }

    private static bool BeValidEstado(string? estado)
    {
        if (string.IsNullOrEmpty(estado)) return true;
        var valid = new[] { "BORRADOR", "ERROR", "EMITIDA", "ENVIADA" };
        return valid.Contains(estado);
    }
}

/// <summary>
/// Validador para enviar comprobante por email
/// </summary>
public class EnviarEmailRequestValidator : AbstractValidator<EnviarEmailRequest>
{
    public EnviarEmailRequestValidator()
    {
        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("El formato del email es inválido")
            .MaximumLength(150).WithMessage("El email no puede exceder 150 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.Mensaje)
            .MaximumLength(500).WithMessage("El mensaje no puede exceder 500 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Mensaje));
    }
}
