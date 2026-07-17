using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories;
using SP2026.Infrastructure.Repositories.Interfaces;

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
            var comments = await _repository.GetAllAsync();

            var results = new List<CommentModel>();

            foreach (var comment in comments)
            {
                var entity = await _userRepository.GetByIdAsync(comment.IdUser);

                //when i want to see the user owner of a comment i do not need to see his plants, images and tips
                var model = new UserModel
                {
                    Id = entity.Id,
                    Email = entity.Email,
                    PasswordHash = null,
                    ProfilePicture = entity.ProfilePicture,
                    Username = entity.Username,
                    Plants = null,
                    Images = null,
                    Tips = null
                };
                results.Add(new CommentModel
                {
                    Id = comment.Id,
                    IdUser = comment.IdUser,
                    IdTip = comment.IdTip,
                    Description = comment.Description,
                    Date = comment.Date,
                    User = model
                });
            }
            return results;
        }

        public async Task<CommentModel> GetById(Guid id)
        {
            var comment = await _repository.GetByIdAsync(id);
            if (comment == null)
            {
                throw new KeyNotFoundException("Entity not found");
            }

            var entity = await _userRepository.GetByIdAsync(comment.IdUser);

            var model = new UserModel
            {
                Id = entity.Id,
                Email = entity.Email,
                PasswordHash = null,
                ProfilePicture = entity.ProfilePicture,
                Username = entity.Username,
                Plants = null,
                Images = null,
                Tips = null
            };

            return new CommentModel
            {
                Id = comment.Id,
                IdUser = comment.IdUser,
                IdTip = comment.IdTip,
                Description = comment.Description,
                Date = comment.Date,
                User = model
            };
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
