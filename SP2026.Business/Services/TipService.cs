using Mapster;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Business.Services;

public class TipService : ITipService
{
    private readonly IRepository<TipEntity> _repository;
    private readonly IRepository<CommentEntity> _commentRepository;

    public TipService(IRepository<TipEntity> repository, IRepository<CommentEntity> commentRepository)
    {
        _repository = repository;

        _commentRepository= commentRepository;
    }

    public async Task<IEnumerable<TipModel>> GetAll()
    {

        var models = await _repository.GetAllAsync();
        foreach (var model in models)
        {
            model.Comments = _commentRepository.Find(p => p.IdTip == model.Id).ToList();
       
        }


        return models.Adapt<IEnumerable<TipModel>>();
    }

    public async Task<TipModel> GetById (Guid id)
    {
        var model = await _repository.GetByIdAsync(id);
        
        if (model is null) 
        {
            throw new KeyNotFoundException("Entity not found");
        }
        model.Comments = _commentRepository.Find(p => p.IdTip == model.Id).ToList();
        return model.Adapt<TipModel>();
    }

    public async Task Create(TipModel model)
    {
        var entity = model.Adapt<TipEntity>();
        
        entity.Id = Guid.NewGuid();
        _repository.Add(entity);
        entity.Comments = new List<CommentEntity>();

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
        entity.Comments = _commentRepository.Find(p => p.IdTip == entity.Id).ToList();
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