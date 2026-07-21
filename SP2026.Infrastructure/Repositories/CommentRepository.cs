using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Infrastructure.Repositories
{
    public class CommentRepository : Repository<CommentEntity>, ICommentRepository
    {
        private readonly MyDbContext _context;

        public CommentRepository(MyDbContext context) : base(context)
        {
            _context = context;
        }

        // metoda noua necesara pentru ca nu putem sa folosim GetAll normal
        // deoarece acum avem obiecte si EFCore incearca sa faca IdTip = Tip
        // si nu poate, si de aceea ar afisa 0000 la Id
        public async Task<IEnumerable<CommentEntity>> GetAllWithDetailsAsync()
        {
            return await _context.Comments
                .Include(c => c.Tip)
                .Include(c => c.User)
                .ToListAsync();
        }

        // metoda noua necesara pentru ca nu putem sa folosim GetAll normal
        // deoarece acum avem obiecte si EFCore incearca sa faca IdTip = Tip
        // si nu poate, si de aceea ar afisa 0000 la Id
        public async Task<CommentEntity?> GetByIdWithDetailsAsync(Guid id)
        {
            return await _context.Comments
                .Include(c => c.Tip)
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}