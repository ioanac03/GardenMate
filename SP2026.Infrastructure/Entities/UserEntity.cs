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
    public required string Email { get; set; }

    public required string PasswordHash { get; set; }

    public PrPictures ProfilePicture = PrPictures.Poza1;

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public List<PlantEntity>? Plants { get; set; }

    public List<ImageEntity>? Images { get; set; }

    public List<TipEntity>? Tips { get; set; }



}
