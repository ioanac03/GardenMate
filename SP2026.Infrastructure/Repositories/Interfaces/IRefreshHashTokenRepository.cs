using SP2026.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Infrastructure.Repositories.Interfaces
{
    public interface IRefreshHashTokenRepository : IRepository<RefreshHashTokenEntity>
    {
        public RefreshHashTokenEntity? GetByHashToken(string hashToken);
        public RefreshHashTokenEntity Create(RefreshHashTokenEntity refreshToken);
        public bool DeleteByUserId(Guid userId);
    }
}
