namespace SP2026.Infrastructure.Entities;

public class UserEntity : BaseEntity
{
    public enum PrPictures
    {
        Poza1,
        Poza2,
        Poza3,
        Poza4,
        Poza5
    }
    public string Email { get; set; }

    public string PasswordHash { get; set; }

    public PrPictures ProfilePicture = PrPictures.Poza1;

    public string FirstName { get; set; }

    public string LastName { get; set; }

    //public List<PlantEntity> Plants { get; set; }

    //public List<ImageEntity> Plants { get; set; }

    //public List<TipEntity> Plants { get; set; }



}
