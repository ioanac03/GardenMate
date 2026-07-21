using SP2026.Business.Mappers;
using SP2026.Business.Models;
using SP2026.Infrastructure.Entities;

public static class UserMapper
{
    public static UserModel ToModel(UserEntity entity) => new()
    {
        Id = entity.Id,
        Email = entity.Email,
        PasswordHash = entity.PasswordHash,
        Username = entity.Username,

        Plants = entity.Plants?
            .Select(PlantMapper.ToModel)
            .ToList(),

        ProfilePicture = entity.ProfilePicture,


        Images = entity.Images?
            .Select(ImageMapper.ToModel)
            .ToList(),

        Tips = entity.Tips?
            .Select(TipMapper.ToModel)
            .ToList()
    };
}