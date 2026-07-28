using FluentValidation.TestHelper;
using SP2026.Business.Models;
using SP2026.Business.Validations;
namespace SP2026.UnitTests.UnitTests.Validators
{
    public class CommentValidatorTests
    {
        private readonly CommentCreateValidator _validator = new();

        [Fact]
        public void Validate_WhenAllFieldsValid_ShouldNotHaveErrors()
        {
            var model = new CommentCreateModel
            {
                IdUser = Guid.NewGuid(),
                IdTip = Guid.NewGuid(),
                Description = "Bun sfat",
                Date = new DateOnly(2026, 1, 3)
            };

            var result = _validator.TestValidate(model);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
