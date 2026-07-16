using FluentValidation;
using SP2026.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Validations
{
    public sealed class ImageValidator : AbstractValidator<ImageModel>
    {
        public ImageValidator()
        {
            // Este o clasa noua ImageFileValidator ce verifica MB si formatul imaginii
        }
    }
}
