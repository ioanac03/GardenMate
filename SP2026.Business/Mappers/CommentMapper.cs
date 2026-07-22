using SP2026.Business.Models;
using SP2026.Infrastructure.Entities;

namespace SP2026.Business.Mappers;

public static class CommentMapper
{
    public static CommentModel ToModel(CommentEntity entity) => new()
    {
        Id = entity.Id,
        IdUser = entity.User.Id,
        IdTip = entity.Tip.Id,
        Description = entity.Description,
        Date = entity.Date,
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