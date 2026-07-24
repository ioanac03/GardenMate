using FluentValidation;
using SP2026.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Validations
{
    public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequestModel>
    {
        public RegisterRequestValidator()
        {
            RuleFor(register => register.Email)
            .Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")
            .WithMessage("Invalid email format or contains forbidden characters.");
            RuleFor(register => register.Username)
                .NotEmpty().WithMessage("Username is required.")
                .MaximumLength(30).WithMessage("Username cannot exceed 30 characters.")
                .Matches(@"^[a-zA-Z0-9_ -]+$")
                .WithMessage("Username can only contain letters, numbers, spaces, underscore and dash.");
            RuleFor(register => register.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(8).WithMessage("Password must have at least 8 characters")
                .Matches(@"^[a-zA-Z0-9_ -]+$")
                .WithMessage("Password can only contain letters, numbers, spaces, underscore and dash.");
            RuleFor(register => register.ConfirmPassword)
                .NotEmpty().WithMessage("Confirm password is required.")
                .Equal(register => register.Password).WithMessage("Passwords do not match.")
                .Matches(@"^[a-zA-Z0-9_ -]+$")
                .WithMessage("Confirm password can only contain letters, numbers, spaces, underscore and dash.")
                .When(register => !string.IsNullOrEmpty(register.Password));
        }
    }
}
