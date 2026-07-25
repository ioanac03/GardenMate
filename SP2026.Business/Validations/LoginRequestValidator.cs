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
                .NotEmpty().WithMessage("Password is required.");
        }
    }
}
