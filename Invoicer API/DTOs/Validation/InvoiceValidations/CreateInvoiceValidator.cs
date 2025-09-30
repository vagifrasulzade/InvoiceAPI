using FluentValidation;
using Invoicer_API.DTOs.InvoiceDTOs;

namespace Invoicer_API.DTOs.Validation.InvoiceValidations;

public class CreateInvoiceValidator : AbstractValidator<CreateInvoiceDTO>
{
    public CreateInvoiceValidator()
    {
        RuleFor(x => x.StartDate)
            .NotNull().WithMessage("StartDate cannot be null.")
            .NotEmpty().WithMessage("StartDate cannot be empty.");

        RuleFor(x => x.EndDate)
            .NotNull().WithMessage("EndDate cannot be null.")
            .NotEmpty().WithMessage("EndDate cannot be empty.")
            .GreaterThan(x => x.StartDate).WithMessage("EndDate must be greater than StartDate.");

        RuleFor(i => i.Comment)
            .MaximumLength(300).WithMessage("Comment cannot exceed 300 characters.");

        RuleFor(i => i.CustomerId)
            .NotNull().WithMessage("UserId cannot be null.")
            .NotEmpty().WithMessage("UserId cannot be empty.");
    }
}
