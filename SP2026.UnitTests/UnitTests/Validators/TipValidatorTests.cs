using FluentValidation.TestHelper;
using SP2026.Business.Models;
using SP2026.Business.Validations;
using SP2026.Infrastructure.Enums;

namespace SP2026.UnitTests.UnitTests.Validators
{
    public class TipValidatorTests
    {
        private readonly TipCreateValidator _validator = new();

        [Fact]
        public void Validate_WhenAllFieldsValid_ShouldNotHaveErrors()
        {
            var model = new TipCreateModel
            {
                IdUser = Guid.NewGuid(),
                IdPlant = Guid.NewGuid(),
                IdImage = Guid.NewGuid(),
                Title = "What to do when raining",
                Category = CategoryType.GeneralCare,
                Date = new DateOnly(2026, 7, 4),
                Season = SeasonType.Autumn,
                Instructions = "Bring the plant indoors",
                Tools = "",
                BestTiming = "Morning",
                CommonMistakes = ""
            };

            var result = _validator.TestValidate(model);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
