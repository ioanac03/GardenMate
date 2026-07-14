using FluentValidation;
using SP2026.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Validations
{
    public sealed class CommentCreateValidator : AbstractValidator<CommentCreateModel>
    {
        public CommentCreateValidator()
        {
            RuleFor(comment => comment.Description)
                .NotEmpty().WithMessage("Description is required.");
        }
    }
}
