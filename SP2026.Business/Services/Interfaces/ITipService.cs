using SP2026.Business.Models;
using SP2026.Infrastructure.Entities;
using static SP2026.Infrastructure.Entities.TipEntity;
using SP2026.Infrastructure.Enums;
namespace SP2026.Business.Services.Interfaces
{
    public interface ITipService
    {
        Task<IQueryable<TipWithPlantModel>> GetAll();

        Task<TipWithPlantModel> GetById(Guid id);

        Task<List<TipWithPlantModel>> GetByPlantId(Guid plantId);

        Task<List<TipWithPlantModel>> GetByPlantName(string plantName);

        Task<List<TipWithPlantModel>> SearchByKeyword(string keyword);

        Task Create(TipCreateModel model);

        Task Update(Guid id, TipCreateModel model, Guid userId);

        Task Delete(Guid id, Guid userId);

    }
}
