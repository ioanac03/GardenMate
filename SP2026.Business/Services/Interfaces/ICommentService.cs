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

        Task<CommentModel> Create(CommentCreateModel model);

        Task Update(Guid commentId, CommentCreateModel model, Guid userId);

        Task Delete(Guid id, Guid userId);

    }
}
