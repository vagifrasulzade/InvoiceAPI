using FluentValidation;
using Invoicer_API.DTOs.InvoiceRowDTOs;

namespace Invoicer_API.DTOs.Validation.InvoiceRowValidations;

public class CreateInvoiceRowValidator : AbstractValidator<CreateInvoiceRowDTO>
{
    public CreateInvoiceRowValidator()
    {
        RuleFor(x => x.Service)
             .NotNull().WithMessage("Service cannot be null.")
             .NotEmpty().WithMessage("Service cannot be empty.")
             .MaximumLength(150).WithMessage("Service cannot exceed 150 characters.");

        RuleFor(x => x.Quantity)
            .NotNull().WithMessage("Quantity cannot be null.")
            .GreaterThan(0).WithMessage("Quantity must be greater than 0.");

        RuleFor(x => x.Amount)
            .NotNull().WithMessage("Amount cannot be null.")
            .GreaterThan(0).WithMessage("Amount must be greater than 0.");


        RuleFor(x => x.InvoiceId)
            .NotNull().WithMessage("InvoiceId cannot be null.")
            .NotEmpty().WithMessage("InvoiceId cannot be empty.");
    }
}
