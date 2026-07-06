using Mapster;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Business.Services;

public class TipService : ITipService
{
    private readonly IRepository<TipEntity> _repository;
    private readonly IRepository<PlantEntity> _plantRepository;

    public TipService(IRepository<TipEntity> repository, IRepository<PlantEntity> plantRepository)
    {
        _repository = repository;
        _plantRepository = plantRepository;
    }

    public async Task<IEnumerable<TipModel>> GetAll()
    {
        var entities = await _repository.GetAllAsync();
        var models = entities.Select(e =>
        {
            var model = e.Adapt<TipModel>();
            model.IdsPlant = e.Plants?.Select(p => p.Id).ToList() ?? new List<Guid>();
            return model;
        });
        return models;
    }

    public async Task<TipModel> GetById(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null)
        {
            throw new KeyNotFoundException("Entity not found");
        }
        var model = entity.Adapt<TipModel>();
        model.IdsPlant = entity.Plants?.Select(p => p.Id).ToList() ?? new List<Guid>();
        return model;
    }

    public async Task Create(TipModel model)
    {
        var entity = model.Adapt<TipEntity>();
        entity.Id = Guid.NewGuid();

        entity.Plants = new List<PlantEntity>();
        foreach (var plantId in model.IdsPlant)
        {
            var plant = await _plantRepository.GetByIdAsync(plantId);
            if (plant != null)
            {
                entity.Plants.Add(plant);
            }
        }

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

        entity.Plants.Clear();
        foreach (var plantId in model.IdsPlant)
        {
            var plant = await _plantRepository.GetByIdAsync(plantId);
            if (plant != null)
            {
                entity.Plants.Add(plant);
            }
        }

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