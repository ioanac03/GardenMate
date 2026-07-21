using SP2026.Business.Models;
using SP2026.Infrastructure.Entities;

namespace SP2026.Business.Mappers;

public static class ImageMapper
{
    public static ImageModel ToModel(ImageEntity entity) => new()
    {
        Id = entity.Id,
        IdUser = entity.User.Id,
        IdPlant = entity.Plant.Id,
        FilePath = entity.FilePath,
        ContentType = entity.ContentType,
        FileName = entity.FileName,
        UploadedAt = entity.UploadedAt
    };
}