using SP2026.Infrastructure.Entities;

namespace SP2026.Infrastructure.Repositories.Interfaces
{
    public interface IImageRepository : IRepository<ImageEntity>
    {
        Task<IEnumerable<ImageEntity>> GetAllWithDetailsAsync();
        Task<ImageEntity?> GetByIdWithDetailsAsync(Guid id);
    }
}