using SP2026.Infrastructure.Entities;

namespace SP2026.Infrastructure.Repositories.Interfaces
{
    public interface ICommentRepository : IRepository<CommentEntity>
    {
        Task<IEnumerable<CommentEntity>> GetAllWithDetailsAsync();
        Task<CommentEntity?> GetByIdWithDetailsAsync(Guid id);
    }
}