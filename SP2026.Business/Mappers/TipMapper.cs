using SP2026.Business.Models;
using SP2026.Infrastructure.Entities;

namespace SP2026.Business.Mappers;

public static class TipMapper
{
    public static TipModel ToModel(TipEntity entity) => new()
    {
        Id = entity.Id,
        IdUser = entity.User.Id,
        IdPlant = entity.Plant.Id,
        IdImage = entity.Image?.Id,
        Title = entity.Title,
        Category = entity.Category,
        Date = entity.Date,
        Season = entity.Season,
        Instructions = entity.Instructions,
        Tools = entity.Tools,
        BestTiming = entity.BestTiming,
        CommonMistakes = entity.CommonMistakes,
        User = new UserModel
        {
            Id = entity.User.Id,
            PasswordHash = entity.User.PasswordHash,
            Email = entity.User.Email,
            Username = entity.User.Username,
            ProfilePicture = entity.User.ProfilePicture
        }
    };
}