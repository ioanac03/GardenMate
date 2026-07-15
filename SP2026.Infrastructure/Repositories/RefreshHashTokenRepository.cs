using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Infrastructure.Repositories
{
    public class RefreshHashTokenRepository : Repository<RefreshHashTokenEntity>, IRefreshHashTokenRepository
    {

        private static IList<RefreshHashTokenEntity> _refreshHashTokens = new List<RefreshHashTokenEntity>();

        public RefreshHashTokenRepository(MyDbContext context) : base(context)
        {
        }

        //takes the last created hash token for the user and returns it
        public RefreshHashTokenEntity? GetByHashToken(string hashToken)
        {
            return _refreshHashTokens.FirstOrDefault(t => t.HashToken == hashToken);
        }

        //creates a new hash token for the user and returns it
        public RefreshHashTokenEntity Create(RefreshHashTokenEntity hashToken) {
            hashToken.Id = new Guid();
            _refreshHashTokens.Add(hashToken);

            return hashToken;
        }

        //deletes the hash token for the user and returns true if successful, false if not found
        public bool DeleteByUserId(Guid userId)
        {
            var refreshHashToken = _refreshHashTokens.FirstOrDefault(r => r.IdUser == userId);
            if (refreshHashToken == null)
            {
                return false;
            }
            _refreshHashTokens.Remove(refreshHashToken);

            return true;
        }

    }
}
