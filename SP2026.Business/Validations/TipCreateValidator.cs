using FluentValidation;
using SP2026.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Validations
{
    public sealed class TipCreateValidator : AbstractValidator<TipCreateModel>
    {
        public TipCreateValidator()
        {
            RuleFor(tip => tip.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");
            RuleFor(tip => tip.Instructions)
                .NotEmpty().WithMessage("Instructions are required.");
            RuleFor(tip => tip.Tools)
                .MaximumLength(200).WithMessage("Tools cannot exceed 200 characters.");
            RuleFor(tip => tip.BestTiming)
                .MaximumLength(100).WithMessage("Best Timing cannot exceed 100 characters.");
            RuleFor(tip => tip.CommonMistakes)
                .MaximumLength(200).WithMessage("Common Mistakes cannot exceed 200 characters.");
        }
    }
}
