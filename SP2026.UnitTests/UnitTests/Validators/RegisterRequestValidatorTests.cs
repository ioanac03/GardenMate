using FluentValidation.TestHelper;
using SP2026.Business.Models;
using SP2026.Business.Validations;
using SP2026.Infrastructure.Enums;

namespace SP2026.UnitTests.UnitTests.Validators
{
    public class RegisterRequestValidatorTests
    {
        private readonly RegisterRequestValidator _validator = new();

        [Fact]
        public void Validate_WhenAllFieldsValid_ShouldNotHaveErrors()
        {
            var model = new RegisterRequestModel
            {
                Username = "Ezio",
                Password = "creed1234",
                ConfirmPassword = "creed1234",
                Email = "assasin@gmail.com",
                ProfilePicture = Infrastructure.Enums.ProfilePictures.Poza1
            };

            var result = _validator.TestValidate(model);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
