using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Infrastructure.Repositories
{
    public class ImageRepository : Repository<ImageEntity>, IImageRepository
    {
        private readonly MyDbContext _context;

        public ImageRepository(MyDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ImageEntity>> GetAllWithDetailsAsync()
        {
            return await _context.Images
                .Include(i => i.User)
                .Include(i => i.Plant)
                .ToListAsync();
        }

        public async Task<ImageEntity?> GetByIdWithDetailsAsync(Guid id)
        {
            return await _context.Images
                .Include(i => i.User)
                .Include(i => i.Plant)
                .FirstOrDefaultAsync(i => i.Id == id);
        }
    }
}