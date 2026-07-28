using SP2026.Infrastructure.Enums;

namespace SP2026.Business.Models
{
    public class UserCreateModel
    {
        // Modelul acesta este pentru a nu afisa in JSON lista cu plante si ID-ul
        // Aceste caracteristici sunt automat create/adaugate/modificate de catre sistem
        // Si nu ar trebui sa le vada utilizatorul

        // Tot ce am facut este sa schimb la functii pe partea de parametrii modelul, 
        // Practic modelul ne spune ce se va afisa in JSON.
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }

        public required ProfilePictures ProfilePicture { get; set; }

        public required string Username { get; set; }
    }
}
