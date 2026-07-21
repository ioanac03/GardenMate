using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

public interface IPlantRepository : IRepository<PlantEntity>
{
    Task<IEnumerable<PlantEntity>> GetAllWithDetailsAsync();
    Task<PlantEntity?> GetByIdWithDetailsAsync(Guid id);
}