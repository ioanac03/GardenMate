using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Infrastructure.Repositories.Interfaces
{
    public interface IUserRepository : IRepository<UserEntity>
    {
        Task<IEnumerable<UserEntity>> GetAllWithDetailsAsync();
        Task<UserEntity?> GetByIdWithDetailsAsync(Guid id);
    }

}