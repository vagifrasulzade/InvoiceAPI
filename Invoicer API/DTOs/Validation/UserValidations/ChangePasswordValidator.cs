using FluentValidation;
using Invoicer_API.DTOs.UserDTOs;

namespace Invoicer_API.DTOs.Validation.UserValidations;

public class ChangePasswordValidator: AbstractValidator<ChangePasswordDTO>
{
    public ChangePasswordValidator()
    {
        RuleFor(x=> x.CurrentPassword).CurrentPassword();
        RuleFor(x => x.NewPassword).Password();
    }
}
