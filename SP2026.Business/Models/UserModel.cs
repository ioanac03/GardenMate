using SP2026.Infrastructure.Entities;
using static SP2026.Infrastructure.Entities.UserEntity;
using SP2026.Infrastructure.Enums;
namespace SP2026.Business.Models
{
    public class UserModel
    {
        public Guid Id { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }

        public ProfilePictures ProfilePicture = ProfilePictures.Poza1;

        public required string Username { get; set; }

        public List<PlantEntity>? Plants { get; set; }

        public List<ImageEntity>? Images { get; set; }

        public List<TipEntity>? Tips { get; set; }
    }
}
