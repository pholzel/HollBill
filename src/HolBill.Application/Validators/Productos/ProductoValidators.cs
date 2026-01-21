using FluentValidation;
using HolBill.Application.DTOs.Productos;

namespace HolBill.Application.Validators.Productos;

/// <summary>
/// Validador para crear producto
/// </summary>
public class CreateProductoRequestValidator : AbstractValidator<CreateProductoRequest>
{
    public CreateProductoRequestValidator()
    {
        RuleFor(x => x.Codigo)
            .MaximumLength(30).WithMessage("El código no puede exceder 30 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Codigo));

        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La descripción es requerida")
            .MaximumLength(200).WithMessage("La descripción no puede exceder 200 caracteres");

        RuleFor(x => x.Tipo)
            .NotEmpty().WithMessage("El tipo es requerido")
            .Must(t => t == "P" || t == "S").WithMessage("El tipo debe ser P (Producto) o S (Servicio)");

        RuleFor(x => x.PrecioUnitario)
            .GreaterThan(0).WithMessage("El precio debe ser mayor a 0")
            .PrecisionScale(15, 4, true).WithMessage("El precio tiene demasiados decimales (máximo 4)");

        RuleFor(x => x.UnidadMedida)
            .NotEmpty().WithMessage("La unidad de medida es requerida")
            .Must(BeValidUnidadMedida).WithMessage("Unidad de medida inválida");

        RuleFor(x => x.AlicuotaIva)
            .Must(BeValidAlicuotaIva).WithMessage("Alícuota IVA inválida (21, 10.5, 27 o 0)");

        RuleFor(x => x.DescuentoPct)
            .InclusiveBetween(0, 100).WithMessage("El descuento debe estar entre 0 y 100")
            .When(x => x.DescuentoPct.HasValue);
    }

    private static bool BeValidUnidadMedida(string unidad)
    {
        var valid = new[] { "UN", "HS", "MES", "KG", "LT", "MT", "M2", "SRV" };
        return valid.Contains(unidad);
    }

    private static bool BeValidAlicuotaIva(decimal alicuota)
    {
        var valid = new[] { 0m, 2.5m, 5m, 10.5m, 21m, 27m };
        return valid.Contains(alicuota);
    }
}

/// <summary>
/// Validador para actualizar producto
/// </summary>
public class UpdateProductoRequestValidator : AbstractValidator<UpdateProductoRequest>
{
    public UpdateProductoRequestValidator()
    {
        RuleFor(x => x.Codigo)
            .MaximumLength(30).WithMessage("El código no puede exceder 30 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Codigo));

        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La descripción es requerida")
            .MaximumLength(200).WithMessage("La descripción no puede exceder 200 caracteres");

        RuleFor(x => x.Tipo)
            .NotEmpty().WithMessage("El tipo es requerido")
            .Must(t => t == "P" || t == "S").WithMessage("El tipo debe ser P (Producto) o S (Servicio)");

        RuleFor(x => x.PrecioUnitario)
            .GreaterThan(0).WithMessage("El precio debe ser mayor a 0")
            .PrecisionScale(15, 4, true).WithMessage("El precio tiene demasiados decimales (máximo 4)");

        RuleFor(x => x.UnidadMedida)
            .NotEmpty().WithMessage("La unidad de medida es requerida")
            .Must(BeValidUnidadMedida).WithMessage("Unidad de medida inválida");

        RuleFor(x => x.AlicuotaIva)
            .Must(BeValidAlicuotaIva).WithMessage("Alícuota IVA inválida (21, 10.5, 27 o 0)");

        RuleFor(x => x.DescuentoPct)
            .InclusiveBetween(0, 100).WithMessage("El descuento debe estar entre 0 y 100")
            .When(x => x.DescuentoPct.HasValue);
    }

    private static bool BeValidUnidadMedida(string unidad)
    {
        var valid = new[] { "UN", "HS", "MES", "KG", "LT", "MT", "M2", "SRV" };
        return valid.Contains(unidad);
    }

    private static bool BeValidAlicuotaIva(decimal alicuota)
    {
        var valid = new[] { 0m, 2.5m, 5m, 10.5m, 21m, 27m };
        return valid.Contains(alicuota);
    }
}

/// <summary>
/// Validador para crear descuento por cantidad
/// </summary>
public class CreateDescuentoCantidadRequestValidator : AbstractValidator<CreateDescuentoCantidadRequest>
{
    public CreateDescuentoCantidadRequestValidator()
    {
        RuleFor(x => x.CantidadMinima)
            .GreaterThan(0).WithMessage("La cantidad mínima debe ser mayor a 0");

        RuleFor(x => x.DescuentoPct)
            .InclusiveBetween(0.01m, 100).WithMessage("El descuento debe estar entre 0.01 y 100");
    }
}

/// <summary>
/// Validador para filtros de producto
/// </summary>
public class ProductoFilterRequestValidator : AbstractValidator<ProductoFilterRequest>
{
    public ProductoFilterRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0).WithMessage("La página debe ser mayor a 0");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("El tamaño de página debe estar entre 1 y 100");

        RuleFor(x => x.Tipo)
            .Must(t => t == "P" || t == "S").WithMessage("El tipo debe ser P (Producto) o S (Servicio)")
            .When(x => !string.IsNullOrEmpty(x.Tipo));
    }
}
