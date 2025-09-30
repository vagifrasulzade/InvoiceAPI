using FluentValidation;
using Invoicer_API.DTOs.UserDTOs;

namespace Invoicer_API.DTOs.Validation.UserValidations;

public class CreateUserValidator: AbstractValidator<CreateUserDTO>
{
    public CreateUserValidator()
    {

        RuleFor(x => x.FirstName).FirstName();
        RuleFor(x => x.LastName).LastName();
        RuleFor(x => x.Email).Email();
        RuleFor(x => x.Address).Address();
        RuleFor(x => x.Password).Password();
        RuleFor(x => x.PhoneNumber).PhoneNumber();
    }

    
}

