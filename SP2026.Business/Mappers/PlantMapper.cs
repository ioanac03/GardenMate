using SP2026.Business.Models;
using SP2026.Infrastructure.Entities;

public static class PlantMapper
{
    public static PlantModel ToModel(PlantEntity entity) => new()
    {
        Id = entity.Id,
        IdUser = entity.User.Id,
        Name = entity.Name,
        SoilType = entity.SoilType,
        PlantingDate = entity.PlantingDate,
        TempMax = entity.TempMax,
        WaterFrequency = entity.WaterFrequency,
        Location = entity.Location,
        PlantType = entity.PlantType,
        Difficulty = entity.Difficulty
    };
}