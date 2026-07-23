using FluentValidation;
using Mapster;
using SP2026.Business.Mappers;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using SP2026.Infrastructure.Repositories;
using SP2026.Infrastructure.Repositories.Interfaces;
using static SP2026.Infrastructure.Entities.TipEntity;
namespace SP2026.Business.Services;

public class TipService : ITipService
{
    private readonly ITipRepository _tipRepository;
    private readonly IRepository<CommentEntity> _commentRepository;
    private readonly IRepository<UserEntity> _userRepository;
    private readonly IRepository<ImageEntity> _imageRepository;
    private readonly IRepository<PlantEntity> _plantRepository;
    private readonly IImageService _imageService;
    private readonly IValidator<TipCreateModel> _validator;

    public TipService(ITipRepository tipRepository, IRepository<CommentEntity> commentRepository, IImageService imageService,
        IRepository<UserEntity> userRepository, IRepository<ImageEntity> imageRepository, IRepository<PlantEntity> plantRepository,
        IValidator<TipCreateModel> validator)
    {
        _tipRepository = tipRepository;
        _commentRepository = commentRepository;
        _imageService = imageService;
        _userRepository = userRepository;
        _imageRepository = imageRepository;
        _plantRepository = plantRepository;
        _validator = validator;
    }

    public async Task<IQueryable<TipWithPlantModel>> GetAll()
    {
        var tips = await _tipRepository.GetAllThePlantAsync();

        var result = tips.Select(tip => new TipWithPlantModel
        {
            Id = tip.Id,
            IdUser = tip.User.Id,
            IdImage = tip.Image?.Id,
            IdPlant = tip.Plant.Id,
            Title = tip.Title,
            Category = tip.Category,
            Date = tip.Date,
            Season = tip.Season,
            Instructions = tip.Instructions,
            Tools = tip.Tools,
            BestTiming = tip.BestTiming,
            CommonMistakes = tip.CommonMistakes,

            Plant = new PlantModel
            {
                Id = tip.Plant!.Id,
                IdUser = tip.Plant.User.Id,
                Name = tip.Plant.Name,
                SoilType = tip.Plant.SoilType,
                PlantingDate = tip.Plant.PlantingDate,
                TempMax = tip.Plant.TempMax,
                WaterFrequency = tip.Plant.WaterFrequency,
                Location = tip.Plant.Location,
                PlantType = tip.Plant.PlantType,
                Difficulty = tip.Plant.Difficulty
            },
            // Trebuie adaugate acele c => c.Tip, c => c.User pentru a le transmite in functie
            // ca sa afiseze id-urile corect, altfel am avea la id-uri 000000
            Comments = _commentRepository
            .Find(comment => comment.Tip.Id == tip.Id, c => c.Tip, c => c.User)
              .Select(CommentMapper.ToModel)
              .ToList(),
            User = new UserModel
            {
                Id = tip.User.Id,
                Email = tip.User.Email,
                PasswordHash = tip.User.PasswordHash,
                ProfilePicture = tip.User.ProfilePicture,
                Username = tip.User.Username
            }
        }).ToList();

        return result.AsQueryable();
    }

    public async Task<TipWithPlantModel> GetById(Guid id)
    {
        var tip = await _tipRepository.GetByIdAllThePlantAsync(id);

        if (tip is null)
        {
            throw new KeyNotFoundException("Tip not found");
        }

        if (tip.Plant is null)
        {
            throw new InvalidOperationException(
                $"Plant was not loaded for tip {tip.Id}");
        }

        return new TipWithPlantModel
        {
            Id = tip.Id,
            IdUser = tip.User.Id,
            IdImage = tip.Image?.Id,
            IdPlant = tip.Plant.Id,
            Title = tip.Title,
            Category = tip.Category,
            Date = tip.Date,
            Season = tip.Season,
            Instructions = tip.Instructions,
            Tools = tip.Tools,
            BestTiming = tip.BestTiming,
            CommonMistakes = tip.CommonMistakes,

            Plant = new PlantModel
            {
                Id = tip.Plant.Id,
                IdUser = tip.Plant.User.Id,
                Name = tip.Plant.Name,
                SoilType = tip.Plant.SoilType,
                PlantingDate = tip.Plant.PlantingDate,
                TempMax = tip.Plant.TempMax,
                WaterFrequency = tip.Plant.WaterFrequency,
                Location = tip.Plant.Location,
                PlantType = tip.Plant.PlantType,
                Difficulty = tip.Plant.Difficulty
            },

            Comments = _commentRepository
            .Find(comment => comment.Tip.Id == tip.Id, c => c.Tip, c => c.User)
              .Select(CommentMapper.ToModel)
              .ToList(),
            User = new UserModel
            {
                Id = tip.User.Id,
                Email = tip.User.Email,
                PasswordHash = tip.User.PasswordHash,
                ProfilePicture = tip.User.ProfilePicture,
                Username = tip.User.Username
            }
        };
    }

    public async Task<List<TipModel>> GetByCategory(CategoryType category)
    {
        var entity = await _tipRepository.GetByCategoryAsync(category);

        if (entity is null)
        {
            throw new KeyNotFoundException("Entity not found");
        }
        return entity.Select(TipMapper.ToModel).ToList();
    }

    public async Task<List<TipModel>> GetBySeason(SeasonType season)
    {
        var entity = await _tipRepository.GetBySeasonAsync(season);

        if (entity is null)
        {
            throw new KeyNotFoundException("Entity not found");
        }
        return entity.Select(TipMapper.ToModel).ToList();
    }

    public async Task<List<TipWithPlantModel>> GetByType(PlantType plantType)
    {
        var tips = await _tipRepository.GetByTypeAsync(plantType);

        return tips.Select(tip => new TipWithPlantModel
        {
            Id = tip.Id,
            IdUser = tip.User.Id,
            IdImage = tip.Image?.Id,
            IdPlant = tip.Plant.Id,
            Title = tip.Title,
            Category = tip.Category,
            Date = tip.Date,
            Season = tip.Season,
            Instructions = tip.Instructions,
            Tools = tip.Tools,
            BestTiming = tip.BestTiming,
            CommonMistakes = tip.CommonMistakes,

            Plant = new PlantModel
            {
                Id = tip.Plant!.Id,
                IdUser = tip.Plant.User.Id,
                Name = tip.Plant.Name,
                SoilType = tip.Plant.SoilType,
                PlantingDate = tip.Plant.PlantingDate,
                TempMax = tip.Plant.TempMax,
                WaterFrequency = tip.Plant.WaterFrequency,
                Location = tip.Plant.Location,
                PlantType = tip.Plant.PlantType,
                Difficulty = tip.Plant.Difficulty
            }
                ,
                Comments = _commentRepository
                    .Find(comment => comment.Tip.Id == tip.Id, c => c.Tip, c => c.User)
                    .Select(CommentMapper.ToModel)
                    .ToList(),
            User = new UserModel
            {
                Id = tip.User.Id,
                Email = tip.User.Email,
                PasswordHash = tip.User.PasswordHash,
                ProfilePicture = tip.User.ProfilePicture,
                Username = tip.User.Username
            }
        }).ToList();
    }
    public async Task<List<TipWithPlantModel>> GetByDifficulty(Difficulty difficulty)
    {
        var tips = await _tipRepository.GetByDifficultyAsync(difficulty);

        return tips.Select(tip => new TipWithPlantModel
        {
            Id = tip.Id,
            IdUser = tip.User.Id,
            IdImage = tip.Image?.Id,
            IdPlant = tip.Plant.Id,
            Title = tip.Title,
            Category = tip.Category,
            Date = tip.Date,
            Season = tip.Season,
            Instructions = tip.Instructions,
            Tools = tip.Tools,
            BestTiming = tip.BestTiming,
            CommonMistakes = tip.CommonMistakes,

            Plant = new PlantModel
            {
                Id = tip.Plant!.Id,
                IdUser = tip.Plant.User.Id,
                Name = tip.Plant.Name,
                SoilType = tip.Plant.SoilType,
                PlantingDate = tip.Plant.PlantingDate,
                TempMax = tip.Plant.TempMax,
                WaterFrequency = tip.Plant.WaterFrequency,
                Location = tip.Plant.Location,
                PlantType = tip.Plant.PlantType,
                Difficulty = tip.Plant.Difficulty
            }
            ,
            Comments = _commentRepository
                .Find(comment => comment.Tip.Id == tip.Id, c => c.Tip, c => c.User)
                .Select(CommentMapper.ToModel)
                .ToList(),
            //i don't do user = tip.user because it's redundant, i only need the required fields for now
            User = new UserModel
            {
                Id = tip.User.Id,
                Email = tip.User.Email,
                PasswordHash = tip.User.PasswordHash,
                ProfilePicture = tip.User.ProfilePicture,
                Username = tip.User.Username
            }
        }).ToList();
    }

    public async Task<List<TipModel>> GetByPlantId(Guid plantId)
    {
        var entity = await _tipRepository.GetByPlantIdAsync(plantId);
        if (entity is null)
        {
            throw new KeyNotFoundException("Entity not found");
        }
        return entity.Select(TipMapper.ToModel).ToList();
    }

    public async Task<List<TipModel>> SearchByKeyword(string keyword)
    {
        var entity = await _tipRepository.SearchByKeywordAsync(keyword);
        if (entity is null)
        {
            throw new KeyNotFoundException("Entity not found");
        }
        return entity.Select(TipMapper.ToModel).ToList();
    }

    public async Task Create(TipCreateModel model)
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

        var plant = await _plantRepository.GetByIdAsync(model.IdPlant);
        if (plant == null)
        {
            throw new KeyNotFoundException("Plant not found");
        }

        ImageEntity? image = null;
        if (model.IdImage.HasValue)
        {
            image = await _imageRepository.GetByIdAsync(model.IdImage.Value);
            if (image == null) throw new KeyNotFoundException("Image not found");
        }

        var entity = new TipEntity
        {
            Id = Guid.NewGuid(),
            User = user,
            Plant = plant,
            Image = image, 
            Title = model.Title,
            Category = model.Category,
            Date = DateOnly.FromDateTime(DateTime.Now),
            Season = model.Season,
            Instructions = model.Instructions,
            Tools = model.Tools,
            BestTiming = model.BestTiming,
            CommonMistakes = model.CommonMistakes
        };

        _tipRepository.Add(entity);

        await _tipRepository.SaveChangesAsync();
    }

    public async Task Update(Guid id, TipCreateModel model)
    {
        var validationResult = await _validator.ValidateAsync(model);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var entity = await _tipRepository.GetByIdAsync(id);

        if (entity is null)
        {
            throw new KeyNotFoundException("Entity not found");
        }

        entity.Title = model.Title;
        entity.Category = model.Category;
        entity.Date = DateOnly.FromDateTime(DateTime.Now);
        entity.Season = model.Season;
        entity.Instructions = model.Instructions;
        entity.Tools = model.Tools;
        entity.BestTiming = model.BestTiming;
        entity.CommonMistakes = model.CommonMistakes;

        _tipRepository.Update(entity);
        await _tipRepository.SaveChangesAsync();
    }

    public async Task Delete(Guid id)
    {
        var entity = await _tipRepository.GetByIdAsync(id);

        if (entity is null)
        {
            throw new KeyNotFoundException("Entity not found");
        }

        var comments = _commentRepository.Find(c => c.Tip.Id == id).ToList();
        foreach (var comment in comments)
        {
            _commentRepository.Remove(comment);
        }

        _tipRepository.Remove(entity);
        await _tipRepository.SaveChangesAsync();
    }
}