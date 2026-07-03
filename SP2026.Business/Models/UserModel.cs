using static SP2026.Infrastructure.Entities.UserEntity;

namespace SP2026.Business.Models
{
    public class UserModel
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        public PrPictures ProfilePicture = PrPictures.Poza1;

        public string FirstName { get; set; }

        public string LastName { get; set; }
    }
}
