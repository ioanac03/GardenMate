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

        public async Task<List<TipEntity>> GetByPlantIdAsync(Guid plantId)
        {
            return await _context.Tips
                .Where(tip => tip.Plant.Id == plantId)
                .ToListAsync();
        }

        public async Task<List<TipEntity>?> GetByPlantNameAsync(string plantName)
        {
            return await _context.Tips
                .Include(t => t.Plant)
                .Include(t => t.User)
                .Include(t => t.Image)
                .Where(t => t.Plant.Name.Contains(plantName))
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
                .Include(tip => tip.User)
                .Include(tip => tip.Image)
                .Include(tip => tip.Plant)
                .ThenInclude(p => p.User)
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
                .Include(t => t.User)
                .Include(tip => tip.Plant)
                .Include(t => t.Image)
                .ToListAsync();
        }

        public async Task<TipEntity?> GetByIdAllThePlantAsync(Guid id)
        {
            return await _context.Tips
                .Include(t => t.User)
                .Include(tip => tip.Plant)
                .Include(t => t.Image)
                .FirstOrDefaultAsync(tip => tip.Id == id);
        }
    }
}
