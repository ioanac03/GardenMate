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

        public required ProfilePictures ProfilePicture { get; set; }

        public required string Username { get; set; }

        public List<PlantModel>? Plants { get; set; }

        public List<ImageModel>? Images { get; set; }

        public List<TipModel>? Tips { get; set; }
    }
}
