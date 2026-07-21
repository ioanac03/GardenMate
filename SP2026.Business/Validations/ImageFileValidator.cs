using FluentValidation;
using Microsoft.AspNetCore.Http;
using SP2026.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Validations
{
    public sealed class ImageFileValidator : AbstractValidator<IFormFile>
    {
        private const long MaxSize = 5 * 1024 * 1024; // 5MB 
        private static readonly string[] AllowedContentTypes = { "image/jpeg", "image/png", "image/jpg" };

        public ImageFileValidator()
        {
            // Asta este dimensiunea in bytes a imaginii
            RuleFor(file => file.Length)
                .LessThanOrEqualTo(MaxSize).WithMessage("File cannot be bigger than 5MB");

            RuleFor(file => file.ContentType)
                .Must(contentType => AllowedContentTypes.Contains(contentType.ToLower()))
                .WithMessage("Only JPEG and PNG images are allowed.");
        }
    }
}
