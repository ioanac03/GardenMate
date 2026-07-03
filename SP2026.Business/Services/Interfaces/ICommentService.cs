using SP2026.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services.Interfaces
{
    public interface ICommentService
    {
        Task<IEnumerable<CommentModel>> GetAll();

        Task<CommentModel> GetById(Guid id);

        Task Create(CommentModel model);

        Task Update(Guid id, CommentModel model);

        Task Delete(Guid id);

    }
}
