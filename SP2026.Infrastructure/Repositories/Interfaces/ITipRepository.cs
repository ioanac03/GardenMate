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
        Task<List<TipEntity>> GetByPlantIdAsync(Guid plantId);
        Task<List<TipEntity>> GetAllThePlantAsync();

        Task<TipEntity> GetByIdAllThePlantAsync(Guid id);

        Task<List<TipEntity>?> GetByPlantNameAsync(string plantName);

        Task<List<TipEntity>> SearchByKeywordAsync(string keyword);
    }
}