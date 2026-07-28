using FluentValidation.TestHelper;
using SP2026.Business.Models;
using SP2026.Business.Validations;
using SP2026.Infrastructure.Enums;

namespace SP2026.UnitTests.UnitTests.Validators;

public class PlantValidatorTests
{
    private readonly PlantCreateModelValidator _validator = new();

    [Fact]
    public void Validate_WhenAllFieldsValid_ShouldNotHaveErrors()
    {
        var model = new PlantCreateModel
        {
            IdUser = Guid.NewGuid(),
            Name = "Trandafir",
            SoilType = SoilType.Loam,
            PlantingDate = DateOnly.FromDateTime(DateTime.Today),
            TempMax = 25,
            WaterFrequency = Water.Daily,
            Location = PlantLocation.Indoor,
            PlantType = PlantType.Succulent,
            Difficulty = Difficulty.Easy
        };

        var result = _validator.TestValidate(model);

        result.ShouldNotHaveAnyValidationErrors();
    }
}