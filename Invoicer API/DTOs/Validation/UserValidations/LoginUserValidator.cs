using FluentValidation;
using Invoicer_API.DTOs.UserDTOs;

namespace Invoicer_API.DTOs.Validation.UserValidations;

public class LoginUserValidator : AbstractValidator<LoginUserDTO>
{
    public LoginUserValidator()
    {
        RuleFor(x => x.Email).Email();
        RuleFor(x => x.Password).Password();
    }
}
