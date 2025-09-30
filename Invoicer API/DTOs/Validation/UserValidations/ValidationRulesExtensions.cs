using FluentValidation;
using System.Text.RegularExpressions;

namespace Invoicer_API.DTOs.Validation.UserValidations;

public static class ValidationRulesExtensions
{
    
    // FirstName
    public static IRuleBuilderOptions<T,string> FirstName<T>(
        this IRuleBuilder<T, string> ruleBuilder
    )
    {
        return ruleBuilder
            .NotEmpty().WithMessage("FirstName is required.")
            .Must(f => f.Length <= 50).WithMessage("FirstName must be 50 characters or less.");
            
    }

    // LastName 
    public static IRuleBuilderOptions<T, string> LastName<T>(
        this IRuleBuilder<T, string> ruleBuilder
    )
    {
        return ruleBuilder
            .NotEmpty().WithMessage("LastName is required.")
            .Must(l => l.Length <= 100).WithMessage("LastName must be 100 characters or less.");
    }

    // Address
    public static IRuleBuilderOptions<T, string?> Address<T>(
        this IRuleBuilder<T, string?> ruleBuilder
    )
    {
        return ruleBuilder
            .Must(a => string.IsNullOrEmpty(a) || a.Length <= 100)
            .WithMessage("Address must be 100 characters or less.");
            
    }

    // Password 
    public static IRuleBuilderOptions<T, string> Password<T>(
        this IRuleBuilder<T, string> ruleBuilder
    )
    {
        return ruleBuilder
            .NotEmpty().WithMessage("Password is required.")
            .Must(p => p.Length >= 8).WithMessage("Password must be at least 8 characters.")
            .Must(p => new Regex(@"[A-Z]").IsMatch(p)).WithMessage("Password must contain at least one uppercase letter.")
            .Must(p => new Regex(@"\d").IsMatch(p)).WithMessage("Password must contain at least one digit.");
    }

    //CurrentPassword
    public static IRuleBuilderOptions<T, string> CurrentPassword<T>(
    this IRuleBuilder<T, string> ruleBuilder
)
    {
        return ruleBuilder
            .NotEmpty().WithMessage("Current password is required.")
            .Must(p => p.Length >= 8).WithMessage("Current password must be at least 8 characters.")
            .Must(p => new Regex(@"^[A-Z]").IsMatch(p)).WithMessage("Current password must start with an uppercase letter.")
            .Must(p => new Regex(@"\d").IsMatch(p)).WithMessage("Current password must contain at least one digit.");
     
    }
    //Email 
    public static IRuleBuilderOptions<T, string> Email<T>(
        this IRuleBuilder<T, string> ruleBuilder
    )
    {
        return ruleBuilder
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email must be a valid email address.")
            .MinimumLength(12).WithMessage("Email should not be Less Than 12 !!  =>  ...@gmail.com")
            .MaximumLength(60).WithMessage("Email should not be More Than 60 !!  =>  ...@gmail.com")
            .Matches(@"^[A-Za-z0-9._%+-]{1,64}@[A-Za-z0-9.-]{4,7}\.[A-Za-z]{2,3}$").WithMessage("Invalid Email !!");
    }
    public static IRuleBuilderOptions<T, string?> PhoneNumber<T>(
    this IRuleBuilder<T, string?> ruleBuilder
)
    {
        return ruleBuilder
            .Must(p => string.IsNullOrEmpty(p) || new Regex(@"^(\+994\d{9}|0\d{9})$").IsMatch(p))
            .WithMessage("Phone number must be in +994XXXXXXXXX or 0XXXXXXXXX format.")
            .MaximumLength(60).WithMessage("First Name should not be More Than 60 !!");
    }

}
