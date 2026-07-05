using Mapster;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Business.Services;

public class UserService : IUserService
{
    private readonly IRepository<UserEntity> _repository;
    private readonly IRepository<PlantEntity> _plantRepository;
    private readonly IRepository<ImageEntity> _imageRepository;
    private readonly IRepository<TipEntity> _tipRepository;

    // Trebuie adaugate aceste 3 repositorys pentru a accesa tabelele de Plants,Images,Tips
    public UserService(IRepository<UserEntity> repository, IRepository<PlantEntity> plantRepository,
        IRepository<ImageEntity> imageRepository, IRepository<TipEntity> tipRepository)
    {
        _repository = repository;
        _plantRepository = plantRepository;
        _imageRepository = imageRepository;
        _tipRepository = tipRepository;
    }

    public async Task<IEnumerable<UserModel>> GetAll()
    {
        var models = await _repository.GetAllAsync();
        foreach (var model in models)
        {
            model.Plants = _plantRepository.Find(p => p.IdUser == model.Id).ToList();
            //model.Images = _imageRepository.Find(i => i.UserId == model.Id).ToList();
            //model.Tips = _tipRepository.Find(t => t.IdUser == model.Id).ToList();
        }

        return models.Adapt<IEnumerable<UserModel>>();
    }

    public async Task<UserModel> GetById(Guid id)
    {
        var model = await _repository.GetByIdAsync(id);

        var entity = model.Adapt<UserModel>();
        entity.Plants = _plantRepository.Find(p => p.IdUser == id).ToList();
        //model.Images = _imageRepository.Find(i => i.UserId == id).ToList();
        //model.Tips = _tipRepository.Find(t => t.IdUser == id).ToList();

        if (model == null) throw new KeyNotFoundException("Entity not found");

        return model.Adapt<UserModel>();
    }

    public async Task Create(UserModel model)
    {
        var entity = model.Adapt<UserEntity>();
        entity.Id = Guid.NewGuid();

        entity.Plants = new List<PlantEntity>();
        //entity.Images = new List<ImageEntity>();
        //entity.Tips = new List<TipEntity>();

        _repository.Add(entity);
        await _repository.SaveChangesAsync();
    }

    // Modificarie pe care le vom scrie in JSON pentru Plants ( din Swagger ) nu se vor face, poti sa le stergi
    // Modificarile pentru plante se fac din CRUD-ul de la Plants
    public async Task Update(Guid id, UserModel model)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException("Entity not found");

        entity.Email = model.Email;
        entity.FirstName = model.FirstName;
        entity.LastName = model.LastName;
        entity.ProfilePicture = model.ProfilePicture;
        entity.PasswordHash = model.PasswordHash;

        entity.Plants = _plantRepository.Find(p => p.IdUser == id).ToList();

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
