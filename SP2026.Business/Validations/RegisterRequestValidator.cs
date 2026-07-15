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
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
            RuleFor(register => register.Username)
                .NotEmpty().WithMessage("Username is required.")
                .MaximumLength(30).WithMessage("Username cannot exceed 30 characters.");
            RuleFor(register => register.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(5).WithMessage("Password must have at least 5 characters");
            RuleFor(register => register.ConfirmPassword)
                .NotEmpty().WithMessage("Confirm password is required.")
                .Equal(register => register.Password).WithMessage("Passwords do not match.")
                .When(register => !string.IsNullOrEmpty(register.Password));
        }
    }
}
