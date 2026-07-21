using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Infrastructure.Repositories;

public class UserRepository : Repository<UserEntity>, IUserRepository
{
    private readonly MyDbContext _context;

    public UserRepository(MyDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<UserEntity>> GetAllWithDetailsAsync()
    {
        return await _context.Users
            .Include(u => u.Plants)
            .Include(u => u.Images)
            .Include(u => u.Tips)
            .ToListAsync();
    }

    public async Task<UserEntity?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _context.Users
            .Include(u => u.Plants)
            .Include(u => u.Images)
            .Include(u => u.Tips)
            .FirstOrDefaultAsync(u => u.Id == id);
    }
}