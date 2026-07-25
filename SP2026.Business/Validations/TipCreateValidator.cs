using FluentValidation;
using SP2026.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Validations
{
    public sealed class TipCreateValidator : AbstractValidator<TipCreateModel>
    {
        private const string AllowedCharactersRegex = @"^[a-zA-Z0-9\s.,!?'""()\-]+$";
        public TipCreateValidator()
        {
            RuleFor(tip => tip.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.")
                .Matches(AllowedCharactersRegex).WithMessage("Title contains forbidden characters.");
            RuleFor(x => x.Category)
                .NotEmpty().WithMessage("Category is required.");
            RuleFor(x => x.Season)
                .NotEmpty().WithMessage("Season is required.");
            RuleFor(x => x.Instructions)
                .NotEmpty().WithMessage("Instructions are required.")
                .MaximumLength(1000).WithMessage("Instructions cannot exceed 1000 characters.")
                .Matches(AllowedCharactersRegex).WithMessage("Instructions contain forbidden characters.");
            When(x => !string.IsNullOrEmpty(x.Tools), () =>
            {
                RuleFor(x => x.Tools)
                    .MaximumLength(500).WithMessage("Tools Needed cannot exceed 500 characters.")
                    .Matches(AllowedCharactersRegex).WithMessage("Tools Needed contains forbidden characters.");
            });

            When(x => !string.IsNullOrEmpty(x.CommonMistakes), () =>
            {
                RuleFor(x => x.CommonMistakes)
                    .MaximumLength(1000).WithMessage("Common Mistakes cannot exceed 1000 characters.")
                    .Matches(AllowedCharactersRegex).WithMessage("Common Mistakes contain forbidden characters.");
            });
        }
    }
}
