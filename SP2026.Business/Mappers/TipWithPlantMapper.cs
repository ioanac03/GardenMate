using SP2026.Business.Models;
using SP2026.Infrastructure.Entities;

namespace SP2026.Business.Mappers;

public static class TipWithPlantMapper
{
    public static TipWithPlantModel ToModel(TipEntity entity)
    {
        return new()
        {
            Id = entity.Id,
            IdUser = entity.User.Id,
            IdImage = entity.Image.Id,
            IdPlant = entity.Plant.Id,
            Title = entity.Title,
            Category = entity.Category,
            Date = entity.Date,
            Season = entity.Season,
            Instructions = entity.Instructions,
            Tools = entity.Tools,
            BestTiming = entity.BestTiming,
            CommonMistakes = entity.CommonMistakes,
            Plant = entity.Plant is null ? null : new PlantModel
            {
                Id = entity.Plant.Id,
                IdUser = entity.Plant.User.Id,
                Name = entity.Plant.Name,
                SoilType = entity.Plant.SoilType,
                PlantingDate = entity.Plant.PlantingDate,
                TempMax = entity.Plant.TempMax,
                WaterFrequency = entity.Plant.WaterFrequency,
                Location = entity.Plant.Location,
                PlantType = entity.Plant.PlantType,
                Difficulty = entity.Plant.Difficulty
            },
            User = entity.User is null ? null :  new UserModel
            {
                Id = entity.User.Id,
                PasswordHash = entity.User.PasswordHash,
                Email = entity.User.Email,
                Username = entity.User.Username,
                ProfilePicture = entity.User.ProfilePicture
            }
        };
    }
}