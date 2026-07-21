using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories;

public class PlantRepository : Repository<PlantEntity>, IPlantRepository
{
    private readonly MyDbContext _context;

    public PlantRepository(MyDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PlantEntity>> GetAllWithDetailsAsync()
    {
        return await _context.Plants
            .Include(p => p.User)
            .ToListAsync();
    }


    public async Task<PlantEntity?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _context.Plants
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}