using SP2026.Business.Models;
using SP2026.Business.Validations;
using SP2026.Infrastructure.Enums;
using FluentValidation.TestHelper;

namespace SP2026.UnitTests.UnitTests.Validators
{
    public class UserValidatorTests
    {
        private readonly UserCreateValidator _validator = new();

        [Fact]
        public void Validate_WhenAllFieldsValid_ShouldNotHaveErrors()
        {
            var model = new UserCreateModel
            {
                Email = "gold@gmail.com",
                Username = "Tywin",
                PasswordHash = "lannister",
                ProfilePicture = ProfilePictures.Poza5
            };

            var result = _validator.TestValidate(model);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
