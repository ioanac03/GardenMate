using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Infrastructure.Repositories
{
    public class RefreshHashTokenRepository : Repository<RefreshHashTokenEntity>, IRefreshHashTokenRepository
    {

        private readonly MyDbContext _context;

        public RefreshHashTokenRepository(MyDbContext context) : base(context)
        {
            _context = context;
        }

        //takes the last created hash token for the user and returns it
        public RefreshHashTokenEntity? GetByHashToken(string hashToken)
        {
            return _context .Set<RefreshHashTokenEntity>().FirstOrDefault(token =>token.HashToken == hashToken);
        }

        //creates a new hash token for the user and returns it
        public RefreshHashTokenEntity Create(RefreshHashTokenEntity refreshToken) {
            if (refreshToken.Id == Guid.Empty)
            {
                refreshToken.Id = Guid.NewGuid();
            }

            _context.Set<RefreshHashTokenEntity>().Add(refreshToken);

            return refreshToken;
        }

        //deletes the hash token for the user and returns true if successful, false if not found
        public bool DeleteByUserId(Guid userId)
        {
            var tokens = _context.Set<RefreshHashTokenEntity>().Where(token => token.IdUser == userId).ToList();

            if (tokens.Count == 0)
            {
                return false;
            }

            _context.Set<RefreshHashTokenEntity>().RemoveRange(tokens);

            return true;
        }

    }
}
