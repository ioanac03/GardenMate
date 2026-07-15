using SP2026.Infrastructure.Entities;
using static SP2026.Infrastructure.Entities.UserEntity;

namespace SP2026.Business.Models
{
    public class UserModel
    {
        public Guid Id { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }

        public PrPictures ProfilePicture = PrPictures.Poza1;

        public required string FirstName { get; set; }

        public required string LastName { get; set; }

        public List<PlantEntity>? Plants { get; set; }

        public List<ImageEntity>? Images { get; set; }

        public List<TipEntity>? Tips { get; set; }
    }
}
