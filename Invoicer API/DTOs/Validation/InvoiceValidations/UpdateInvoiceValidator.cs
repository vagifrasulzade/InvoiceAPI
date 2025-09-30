using FluentValidation;
using Invoicer_API.DTOs.InvoiceDTOs;

namespace Invoicer_API.DTOs.Validation.InvoiceValidations
{
    public class UpdateInvoiceValidator : AbstractValidator<UpdateInvoiceDTO>
    {
        public UpdateInvoiceValidator()
        {
            RuleFor(i => i.EndDate)
            .GreaterThan(x => x.StartDate)
            .WithMessage("EndDate must be greater than StartDate.");

            RuleFor(i => i.Comment)
                .MaximumLength(300).WithMessage("Comment cannot exceed 300 characters.");


        }
    }
}
