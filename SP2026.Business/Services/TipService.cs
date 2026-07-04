using Mapster;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Business.Services;

public class TipService : ITipService
{
    private readonly IRepository<TipEntity> _repository;

    public TipService(IRepository<TipEntity> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TipModel>> GetAll()
    {
        var models = await _repository.GetAllAsync();
        
        return models.Adapt<IEnumerable<TipModel>>();
    }

    public async Task<TipModel> GetById (Guid id)
    {
        var model = await _repository.GetByIdAsync(id);
        
        if (model is null) 
        {
            throw new KeyNotFoundException("Entity not found");
        }
        return model.Adapt<TipModel>();
    }

    public async Task Create(TipModel model)
    {
        var entity = model.Adapt<TipEntity>();
        
        entity.Id = Guid.NewGuid();
        _repository.Add(entity);
        
        await _repository.SaveChangesAsync();
    }

    public async Task Update(Guid id, TipModel model)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity is null)
        {
            throw new KeyNotFoundException("Entity not found");
        }

        entity.Title = model.Title;
        entity.Description = model.Description;
        entity.Category = model.Category;
        entity.Date = model.Date;

        _repository.Update(entity);
        await _repository.SaveChangesAsync();
    }

    public async Task Delete(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);
        
        if (entity is null)
        {
            throw new KeyNotFoundException("Entity not found");
        }
        
        _repository.Remove(entity);
        await _repository.SaveChangesAsync();
    }
}