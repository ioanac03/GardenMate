using FluentValidation.TestHelper;
using Microsoft.AspNetCore.Http;
using Moq;
using SP2026.Business.Models;
using SP2026.Business.Validations;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.UnitTests.UnitTests.Validators
{
    public class ImageFileValidatorTests
    {
        private readonly ImageFileValidator _validator = new();

        [Fact]
        public void Validate_WhenFileIsValidJpeg_ShouldNotHaveErrors()
        {
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.ContentType).Returns("image/jpeg");
            fileMock.Setup(f => f.Length).Returns(1024 * 1024); // 1MB

            var result = _validator.TestValidate(fileMock.Object);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
