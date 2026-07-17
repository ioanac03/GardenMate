using System;
using System.Collections.Generic;
using System.Text;
using SP2026.Infrastructure.Entities;
using static SP2026.Infrastructure.Entities.TipEntity;
using SP2026.Infrastructure.Enums;
namespace SP2026.Infrastructure.Repositories.Interfaces
{
    public interface ITipRepository : IRepository<TipEntity>
    {
        Task<List<TipEntity>> GetByCategoryAsync(CategoryType categoryType);

        Task<List<TipEntity>> GetBySeasonAsync(SeasonType seasonType);

        Task<List<TipEntity>> GetByTypeAsync(PlantType plantType);

        Task<List<TipEntity>> GetByDifficultyAsync(Difficulty difficulty);

        Task<List<TipEntity>> GetByPlantIdAsync(Guid plantId);
        Task<List<TipEntity>> GetAllThePlantAsync();

        Task<TipEntity> GetByIdAllThePlantAsync(Guid id);

        //Task<List<TipEntity>> GetByIdAllPlantAsync();
        Task<List<TipEntity>> SearchByKeywordAsync(string keyword);

        //Task<List<TipEntity>> FilterTipsAsync(TipEntity.CategoryType? category, TipEntity.SeasonType? season, Difficulty? difficulty, PlantType? plantType, string? keyword = null);
    }
}