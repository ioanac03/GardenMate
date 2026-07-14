using SP2026.Business.Models;
using SP2026.Infrastructure.Entities;
using static SP2026.Infrastructure.Entities.TipEntity;

namespace SP2026.Business.Services.Interfaces
{
    public interface ITipService
    {
        Task<IQueryable<TipModel>> GetAll();

        Task<TipModel> GetById(Guid id);

        Task<List<TipModel>> GetByCategory(CategoryType category);

        Task<List<TipModel>> GetBySeason(SeasonType category);

        Task<List<TipWithPlantModel>> GetByType(PlantType plantType);

        Task<List<TipWithPlantModel>> GetByDifficulty(Difficulty difficulty);

        Task<List<TipModel>> GetByPlantId(Guid plantId);

        Task<List<TipModel>> SearchByKeyword(string keyword);

        //Task<List<TipWithPlantModel>> FilterTips(TipEntity.CategoryType? category, TipEntity.SeasonType? season, Difficulty? difficulty, PlantType? plantType, string? keyword);

        Task Create(TipCreateModel model,Guid userId, Guid plantId, Guid imageId, CategoryType category, SeasonType season);

        Task Update(Guid id, TipCreateModel model, CategoryType category, SeasonType season);

        Task Delete(Guid id);

    }
}
