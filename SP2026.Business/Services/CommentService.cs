using FluentValidation;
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
        private readonly IValidator<CommentCreateModel> _validator;
        public CommentService(IRepository<CommentEntity> repository, IRepository<UserEntity> userRepository, IRepository<TipEntity> tipRepository, IValidator<CommentCreateModel> validator)
        {
            _repository = repository;
            _userRepository = userRepository;
            _tipRepository = tipRepository;
            _validator = validator;
        }
        public async Task<IEnumerable<CommentModel>> GetAll()
        {
            var entites = await _repository.GetAllAsync();
            return entites.Adapt<IEnumerable<CommentModel>>();
        }

        public async Task<CommentModel> GetById(Guid id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException("Entity not found");
            }
            return entity.Adapt<CommentModel>();
        }

        public async Task Create(CommentCreateModel model)
        {
            var validationResult = await _validator.ValidateAsync(model);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var user = await _userRepository.GetByIdAsync(model.IdUser);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }

            var tip = await _tipRepository.GetByIdAsync(model.IdTip);
            if (tip == null)
            {
                throw new KeyNotFoundException("Tip not found");
            }

            var entity = model.Adapt<CommentEntity>();
            entity.Id = Guid.NewGuid();
            entity.IdTip = model.IdTip;
            entity.IdUser = model.IdUser;
            entity.Description = model.Description;
            entity.Date = DateOnly.FromDateTime(DateTime.Now);
            _repository.Add(entity);
            await _repository.SaveChangesAsync();

        }

        public async Task Update(Guid commentId, CommentCreateModel model)
        {
            var validationResult = await _validator.ValidateAsync(model);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetByIdAsync(commentId);
            if (entity == null)
            {
                throw new KeyNotFoundException("Entity not found");
            }
            entity.Description = model.Description;
            entity.Date = DateOnly.FromDateTime(DateTime.Now);
            await _repository.SaveChangesAsync();
        }

        public async Task Delete(Guid id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException("Entity not found");
            }
            _repository.Remove(entity);
            await _repository.SaveChangesAsync();
        }
    }
}
