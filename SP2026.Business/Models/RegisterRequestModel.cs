using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
namespace SP2026.Business.Models;

public class RegisterRequestModel
{
    public string Email { get; set; } 
    public string Password { get; set; } 
    public string ConfirmPassword { get; set; }
    public string Username { get; set; } 
    public ProfilePictures ProfilePicture { get; set; }
}