using FluentValidation;
using Invoicer_API.DTOs.UserDTOs;


namespace Invoicer_API.DTOs.Validation;

public class UpdateUserValidator: AbstractValidator<UpdateUserDTO>
{
    public UpdateUserValidator()
    {

        RuleFor(x => x.FirstName).FirstName();
        RuleFor(x => x.LastName).LastName();
        RuleFor(x => x.Email).EmailAddress();
        RuleFor(x => x.Address).Address();
        RuleFor(x => x.Password).Password();
        RuleFor(x => x.PhoneNumber).PhoneNumber();
    }
}

