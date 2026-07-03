using Mapster;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories;
using SP2026.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services
{
    public class CommentService : ICommentService
    {
        private readonly IRepository<CommentEntity> _repository;
        public CommentService(IRepository<CommentEntity> repository)
        {
            _repository = repository;
        }
        public async Task<IEnumerable<CommentModel>> GetAll()
        {
            var models= await _repository.GetAllAsync();
            return models.Adapt<IEnumerable<CommentModel>>();
        }

        public async Task<CommentModel> GetById(Guid id)
        {
            var model= await _repository.GetByIdAsync(id);
            if (model == null) throw new KeyNotFoundException("Entity not found");
            return model.Adapt<CommentModel>();
        }

        public async  Task Create(CommentModel model)
        {
            var entity = model.Adapt<CommentEntity>();
            entity.Id = Guid.NewGuid();
            _repository.Add(entity);
            await _repository.SaveChangesAsync();

        }

        public async Task Update(Guid id, CommentModel model)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) throw new KeyNotFoundException("Entity not found");
            entity.Description = model.Description;
            entity.Date = model.Date;
            await _repository.SaveChangesAsync();
        }

        public async Task Delete(Guid id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) throw new KeyNotFoundException("Entity not found");
            _repository.Remove(entity);
            await _repository.SaveChangesAsync();
        }
    }
}
