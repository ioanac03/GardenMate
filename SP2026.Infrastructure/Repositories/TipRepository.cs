using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using static SP2026.Infrastructure.Entities.TipEntity;
using SP2026.Infrastructure.Enums;

namespace SP2026.Infrastructure.Repositories
{
    public class TipRepository : Repository<TipEntity>, ITipRepository
    {
        private readonly MyDbContext _context;

        public TipRepository(MyDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<TipEntity>> GetByCategoryAsync(CategoryType categoryType)
        {
            return await _context.Tips.Where(tip => tip.Category == categoryType).ToListAsync();
        }

        public async Task<List<TipEntity>> GetBySeasonAsync(SeasonType seasonType)
        {
            return await _context.Tips.Where(tip => tip.Season == seasonType).ToListAsync();
        }

        public async Task<List<TipEntity>> GetByTypeAsync(PlantType plantType)
        {
            return await _context.Tips
                 .Include(t => t.Plant)
                 .Where(t => t.Plant != null && t.Plant.PlantType == plantType)
                 .ToListAsync();
        }

        public async Task<List<TipEntity>> GetByDifficultyAsync(Difficulty difficulty)
        {
            return await _context.Tips
                 .Include(t => t.Plant)
                 .Where(t => t.Plant != null && t.Plant.Difficulty == difficulty)
                 .ToListAsync();
        }

        public async Task<List<TipEntity>> GetByPlantIdAsync(Guid plantId)
        {
            return await _context.Tips
                .Where(tip => tip.IdPlant == plantId)
                .ToListAsync();
        }

        public async Task<List<TipEntity>> SearchByKeywordAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return await _context.Tips.ToListAsync();
            }

            keyword = keyword.Trim();

            return await _context.Tips
                .Where(tip =>
                    tip.Title.Contains(keyword) ||
                    tip.Instructions.Contains(keyword) ||
                    tip.Tools != null && tip.Tools.Contains(keyword) ||
                    tip.BestTiming != null && tip.BestTiming.Contains(keyword) ||
                    tip.CommonMistakes != null && tip.CommonMistakes.Contains(keyword)
                )
                .ToListAsync();
        }
        public async Task<List<TipEntity>> GetAllThePlantAsync()
        {
            return await _context.Tips
                .Include(tip => tip.Plant)
                .ToListAsync();
        }

        public async Task<TipEntity?> GetByIdAllThePlantAsync(Guid id)
        {
            return await _context.Tips
                .Include(tip => tip.Plant)
                .FirstOrDefaultAsync(tip => tip.Id == id);
        }

    }
}
