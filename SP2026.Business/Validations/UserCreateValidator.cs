using FluentValidation;
using SP2026.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Validations
{
    public sealed class UserCreateValidator : AbstractValidator<UserCreateModel>
    {
        public UserCreateValidator()
        {
            RuleFor(user => user.LastName)
                .NotEmpty().WithMessage("Last Name is required.")
                .MaximumLength(30).WithMessage("Name cannot exceed 30 characters.");
            RuleFor(user => user.FirstName)
                .NotEmpty().WithMessage("First Name is required.")
                .MaximumLength(30).WithMessage("Name cannot exceed 30 characters.");
            RuleFor(user => user.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
        }
    }
}
