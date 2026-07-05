using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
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
        private readonly IRepository<UserEntity> _userRepository;
        private readonly IRepository<TipEntity> _tipRepository;
        public CommentService(IRepository<CommentEntity> repository, IRepository<UserEntity> userRepository, IRepository<TipEntity> tipRepository)
        {
            _repository = repository;
            _userRepository = userRepository;
            _tipRepository = tipRepository;
        }
        public async Task<IEnumerable<CommentModel>> GetAll()
        {
            var models= await _repository.GetAllAsync();
            return models.Adapt<IEnumerable<CommentModel>>();
        }

        public async Task<CommentModel> GetById(Guid id)
        {
            var model= await _repository.GetByIdAsync(id);
            if (model == null) throw new KeyNotFoundException("Comment not found");
            return model.Adapt<CommentModel>();
        }

        public async  Task Create(CommentModel model)
        {
            var entity = model.Adapt<CommentEntity>();
            entity.Id = Guid.NewGuid();
            var user = await _userRepository.GetByIdAsync(entity.IdUser);
            var tip = await  _tipRepository.GetByIdAsync(entity.IdTip);
            if (user == null) throw new KeyNotFoundException("User not found");
            if (tip == null) throw new KeyNotFoundException("Tip not found");
            _repository.Add(entity);
            await _repository.SaveChangesAsync();

        }

        public async Task Update(Guid id, CommentModel model)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) throw new KeyNotFoundException("Comment not found");
            entity.Description = model.Description;
            entity.Date = model.Date;
            await _repository.SaveChangesAsync();
        }

        public async Task Delete(Guid id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) throw new KeyNotFoundException("Comment not found");
            _repository.Remove(entity);
            await _repository.SaveChangesAsync();
        }
    }
}
