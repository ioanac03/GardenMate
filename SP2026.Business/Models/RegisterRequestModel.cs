using SP2026.Infrastructure.Entities;
using System.ComponentModel.DataAnnotations;
using SP2026.Infrastructure.Enums;
namespace SP2026.Business.Models;

public class RegisterRequestModel
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    //[Required]
    //[Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public ProfilePictures Picture { get; set; }
        = ProfilePictures.Poza1;
}