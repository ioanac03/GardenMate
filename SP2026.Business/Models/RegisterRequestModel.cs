using SP2026.Infrastructure.Entities;
using System.ComponentModel.DataAnnotations;

namespace SP2026.Business.Models;

public class RegisterRequestModel
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    //[Required]
    //[Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public UserEntity.PrPictures ProfilePicture { get; set; }
        = UserEntity.PrPictures.Poza1;
}