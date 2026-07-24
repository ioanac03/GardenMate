using FluentValidation;
using SP2026.Business.Models;

namespace SP2026.Business.Validations
{
    public sealed class LoginRequestValidator : AbstractValidator<LoginRequestModel>
    {
        public LoginRequestValidator()
        {
            RuleFor(login => login.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
            RuleFor(login => login.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(8).WithMessage("Password must have at least 8 characters")
                .Matches(@"^[a-zA-Z0-9_ -]+$");
        }
    }
}
