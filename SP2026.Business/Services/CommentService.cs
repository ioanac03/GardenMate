using FluentValidation;
using SP2026.Business.Mappers;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Business.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _repository;
        private readonly IRepository<UserEntity> _userRepository;
        private readonly IRepository<TipEntity> _tipRepository;
        private readonly IValidator<CommentCreateModel> _validator;
        public CommentService(ICommentRepository repository, IRepository<UserEntity> userRepository, IRepository<TipEntity> tipRepository, IValidator<CommentCreateModel> validator)
        {
            _repository = repository;
            _userRepository = userRepository;
            _tipRepository = tipRepository;
            _validator = validator;
        }

        public async Task<IEnumerable<CommentModel>> GetAll()
        {
            // metoda noua necesara pentru ca nu putem sa folosim GetAll normal
            // deoarece acum avem obiecte si EFCore incearca sa faca IdTip = Tip
            // si nu poate, si de aceea ar afisa 0000 la Id
            var entities = await _repository.GetAllWithDetailsAsync();
            return entities.Select(CommentMapper.ToModel);
        }

        public async Task<CommentModel> GetById(Guid id)
        {
            var entity = await _repository.GetByIdWithDetailsAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException("Entity not found");
            }
            return CommentMapper.ToModel(entity);
        }

        public async Task<CommentModel> Create(CommentCreateModel model)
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

            var entity = new CommentEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Tip = tip,
                Description = model.Description,
                Date = DateOnly.FromDateTime(DateTime.Now)
            };
            _repository.Add(entity);
            await _repository.SaveChangesAsync();

            return new CommentModel
            {
                Id = entity.Id,
                IdUser = user.Id,
                IdTip = tip.Id,
                Description = entity.Description,
                Date = entity.Date
            };

        }

        public async Task Update(Guid commentId, CommentCreateModel model, Guid userId)
        {
            var validationResult = await _validator.ValidateAsync(model);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetByIdWithDetailsAsync(commentId);
            if (entity == null)
            {
                throw new KeyNotFoundException("Entity not found");
            }

            if (entity.User.Id != userId)
            {
                throw new UnauthorizedAccessException("You are not allowed to modify this comment.");
            }

            entity.Description = model.Description;
            entity.Date = DateOnly.FromDateTime(DateTime.Now);
            await _repository.SaveChangesAsync();
        }

        public async Task Delete(Guid id, Guid userId)
        {
            var entity = await _repository.GetByIdWithDetailsAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException("Entity not found");
            }
            var currentUser = await _userRepository.GetByIdAsync(userId);
            var isAdmin = string.Equals(
                    currentUser.Username?.Trim(),
                    "admin",
                    StringComparison.OrdinalIgnoreCase
                );

            var isOwner = entity.User.Id == userId;

            if (!isAdmin && !isOwner)
            {
                throw new UnauthorizedAccessException("You are not allowed to delete this comment.");
            }

            _repository.Remove(entity);
            await _repository.SaveChangesAsync();
        }
    }
}
