using FluentValidation;
using HolBill.Application.DTOs.Import;

namespace HolBill.Application.Validators.Import;

/// <summary>
/// Validador para confirmar importación
/// </summary>
public class ConfirmImportRequestValidator : AbstractValidator<ConfirmImportRequest>
{
    public ConfirmImportRequestValidator()
    {
        RuleFor(x => x.ImportToken)
            .NotEmpty().WithMessage("El token de importación es requerido");
    }
}
