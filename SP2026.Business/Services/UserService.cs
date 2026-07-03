using Mapster;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Business.Services;

public class UserService : IUserService
{
    private readonly IRepository<UserEntity> _repository;

    public UserService(IRepository<UserEntity> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<UserModel>> GetAll()
    {
        var models = await _repository.GetAllAsync();

        return models.Adapt<IEnumerable<UserModel>>();
    }

    public async Task<UserModel> GetById(Guid id)
    {
        var model = await _repository.GetByIdAsync(id);

        if (model == null) throw new KeyNotFoundException("Entity not found");

        return model.Adapt<UserModel>();
    }

    public async Task Create(UserModel model)
    {
        var entity = model.Adapt<UserEntity>();
        entity.Id = Guid.NewGuid();
        _repository.Add(entity);
        await _repository.SaveChangesAsync();
    }

    public async Task Update(Guid id, UserModel model)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException("Entity not found");

        entity.Email = model.Email;
        entity.FirstName = model.FirstName;
        entity.LastName = model.LastName;
        entity.ProfilePicture = model.ProfilePicture;
        entity.PasswordHash = model.PasswordHash;

        _repository.Update(entity);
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
