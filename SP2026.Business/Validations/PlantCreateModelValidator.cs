using FluentValidation;
using SP2026.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Validations
{
    public sealed class PlantCreateModelValidator : AbstractValidator<PlantCreateModel>
    {
        public PlantCreateModelValidator()
        {
            RuleFor(plant => plant.Name)
                .NotEmpty().WithMessage("Name is required.")
                .Matches(@"^[a-zA-Z0-9_ -]+$")
                .WithMessage("Plants can only contain letters, numbers, spaces, underscore and dash.")
                .MaximumLength(50).WithMessage("Name cannot exceed 50 characters.");
            RuleFor(plant => plant.TempMax)
                .LessThan(50).WithMessage("Temp Max must be less than 50.");
            RuleFor(plant => plant.PlantingDate)
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now)).WithMessage("Planting date cannot be in the future.");
        }
    }

}
