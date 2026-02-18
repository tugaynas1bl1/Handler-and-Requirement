using Handler_and_Requirement_for_TaskStatus.DTOs.Auth_DTOs;
using FluentValidation;

namespace Handler_and_Requirement_for_TaskStatus.Validators;

public class RegisterValidator : AbstractValidator<RegisterRequestDto>
{
    public RegisterValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Firstname is required")
            .MinimumLength(2).WithMessage("Firstname must be at least 2 characters");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Lastname is required")
            .MinimumLength(2).WithMessage("Lastname must contain at least 2 characters");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email is not valid");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .EmailAddress().WithMessage("Email is not valid")
            .MinimumLength(8).WithMessage("Password must contain at least 2 characters")
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)").WithMessage("Password must have at least one decimal, one lowercase('a'-'z'), and also one uppercase ('A'-'Z')");
        
        RuleFor(x => x.ConfirmedPassword)
            .NotEmpty().WithMessage("Confirmed password is required")
            .Equal(x => x.Password).WithMessage("Passwords do not match");
    }
}

public class LoginValidator : AbstractValidator<LoginRequestDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email is not valid");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .EmailAddress().WithMessage("Email is not valid")
            .MinimumLength(8).WithMessage("Password must contain at least 2 characters")
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)").WithMessage("Password must have at least one decimal, one lowercase('a'-'z'), and also one uppercase ('A'-'Z')");

    }
}

public class RefreshValidator : AbstractValidator<RefreshTokenRequest>
{
    public RefreshValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("Refresh Token is required")
            .EmailAddress().WithMessage("Email is not valid");
    }
}