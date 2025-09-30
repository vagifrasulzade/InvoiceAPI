using FluentValidation;
using Invoicer_API.DTOs.InvoiceRowDTOs;

namespace Invoicer_API.DTOs.Validation.InvoiceRowValidations;

public class UpdateInvoiceRowValidator : AbstractValidator<UpdateInvoiceRowDTO>
{
    public UpdateInvoiceRowValidator()
    {
       RuleFor(x => x.Service)
			.MaximumLength(80).WithMessage("Service cannot exceed 80 characters.");

		RuleFor(x => x.Quantity)
			.GreaterThan(0).WithMessage("Quantity must be greater than 0.");

		RuleFor(x => x.Amount)
			.GreaterThan(0).WithMessage("Amount must be greater than 0.");
    }
}
