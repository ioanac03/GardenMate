using FluentValidation;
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
    private readonly IPlantService _plantService;
    private readonly ITipService _tipService;
    private readonly IValidator<UserCreateModel> _validator;

    // Trebuie adaugate aceste 3 repositorys pentru a accesa tabelele de Plants,Images,Tips
    public UserService(IRepository<UserEntity> repository, IRepository<PlantEntity> plantRepository, IRepository<ImageEntity> imageRepository, 
        IRepository<TipEntity> tipRepository, IPlantService plantService, ITipService tipService,
        IValidator<UserCreateModel> validator)
    {
        _repository = repository;
        _plantRepository = plantRepository;
        _imageRepository = imageRepository;
        _tipRepository = tipRepository;
        _plantService = plantService;
        _tipService = tipService;
        _validator = validator;
    }

    public async Task<IEnumerable<UserModel>> GetAll()
    {
        var entities = await _repository.GetAllAsync();
        foreach (var entity in entities)
        {
            entity.Plants = _plantRepository.Find(p => p.IdUser == entity.Id).ToList();
            entity.Images = _imageRepository.Find(i => i.User.Id == entity.Id).ToList();
            entity.Tips = _tipRepository.Find(t => t.User.Id == entity.Id).ToList();
        }

        return entities.Adapt<IEnumerable<UserModel>>();
    }

    public async Task<UserModel> GetById(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);

        // Aici ar trebui sa verific entity == null nu model, pentru ca altfel nu intra pe if
        // Plus trebuia verificat inainte de popularea modelului
        if (entity == null)
        {
            throw new KeyNotFoundException("Entity not found");
        }

        var model = entity.Adapt<UserModel>();
        model.Plants = _plantRepository.Find(p => p.IdUser == id).ToList();
        model.Images = _imageRepository.Find(i => i.User.Id == id).ToList();
        model.Tips = _tipRepository.Find(t => t.User.Id == id).ToList();

        return model.Adapt<UserModel>();
    }

    public async Task Create(UserCreateModel model)
    {
        var validationResult = await _validator.ValidateAsync(model);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var entity = model.Adapt<UserEntity>();
        entity.Id = Guid.NewGuid();

        entity.Plants = new List<PlantEntity>();
        entity.Images = new List<ImageEntity>();
        entity.Tips = new List<TipEntity>();

        _repository.Add(entity);
        await _repository.SaveChangesAsync();
    }

    // Modificarie pe care le vom scrie in JSON pentru Plants ( din Swagger ) nu se vor face, poti sa le stergi
    // Modificarile pentru plante se fac din CRUD-ul de la Plants
    public async Task Update(Guid id, UserCreateModel model)
    {
        var validationResult = await _validator.ValidateAsync(model);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new KeyNotFoundException("Entity not found");
        }

        entity.Email = model.Email;
        entity.Username = model.Username;
        entity.ProfilePicture = model.Picture;
        entity.PasswordHash = model.PasswordHash;

        entity.Plants = _plantRepository.Find(p => p.IdUser == id).ToList();
        entity.Images = _imageRepository.Find(i => i.User.Id == id).ToList();
        entity.Tips = _tipRepository.Find(t => t.User.Id == id).ToList();

        _repository.Update(entity);
        await _repository.SaveChangesAsync();
    }

    public async Task Delete(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new KeyNotFoundException("Entity not found");
        }

        var tips = _tipRepository.Find(t => t.User.Id == id);
        foreach (var tip in tips)
        {
            await _tipService.Delete(tip.Id);
        }

        var plants = _plantRepository.Find(p => p.IdUser == id);
        foreach (var plant in plants)
        {
            await _plantService.Delete(plant.Id);
        }

        _repository.Remove(entity);
        await _repository.SaveChangesAsync();
    }
}
