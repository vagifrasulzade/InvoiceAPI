using FluentValidation;
using Invoicer_API.DTOs.CustomerDTOs;

namespace Invoicer_API.DTOs.Validation.CustomerValidations;

public class CreateCustomerValidator: AbstractValidator<CreateCustomerDTO>
{
    public CreateCustomerValidator()
    {
        RuleFor(u => u.Name)
             .NotEmpty().WithMessage("First Name is Required !!")
             .NotNull().WithMessage("First Name is Required !!")
             .MinimumLength(2).WithMessage("First Name should not be Less Than 2 !!")
             .MaximumLength(60).WithMessage("First Name should not be More Than 60 !!");


        RuleFor(u => u.Email)
            .NotEmpty().WithMessage("Email is Required !!")
            .NotNull().WithMessage("Email is Required !!")
            .MinimumLength(12).WithMessage("Email should not be Less Than 12 !!  =>	 ...@gmail.com")
            .MaximumLength(60).WithMessage("Email should not be More Than 60 !!  =>  ...@gmail.com")
            .Matches(@"^[A-Za-z0-9._%+-]{1,64}@[A-Za-z0-9.-]{4,7}\.[A-Za-z]{2,3}$").WithMessage("Invalid Email !!");


        RuleFor(u => u.PhoneNumber)
            .Matches(@"^(\+994\d{9}|0\d{9})$").WithMessage("Phone Number must  +994 xxx xx xx (13 chars) or 0xx xxx xx xx (10 chars)")
            .MaximumLength(60).WithMessage("First Name should not be More Than 60 !!");
    }
}
