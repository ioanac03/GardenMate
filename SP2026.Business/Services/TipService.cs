using FluentValidation;
using Mapster;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories;
using SP2026.Infrastructure.Repositories.Interfaces;
using static SP2026.Infrastructure.Entities.TipEntity;
using SP2026.Infrastructure.Enums;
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

        //i have multiple tips for multiple users

        var result = new List<TipWithPlantModel>();

        foreach (var tip in tips)
        {
            var entity = await _userRepository.GetByIdAsync(tip.IdUser);

            var model = new UserModel
            {
                Id = entity.Id,
                Email = entity.Email,
                PasswordHash = entity.PasswordHash,
                ProfilePicture = entity.ProfilePicture,
                Username = entity.Username,
                Plants = entity.Plants,
                Images = entity.Images,
                Tips = null
            };
            result.Add(new TipWithPlantModel
            {
                Id = tip.Id,
                IdUser = tip.IdUser,
                IdImage = tip.IdImage,
                IdPlant = tip.IdPlant,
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
                    IdUser = tip.Plant.IdUser,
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
                .Find(comment => comment.IdTip == tip.Id)
                .Adapt<List<CommentModel>>(),
                User = model
            });
        }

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

        var entity = await _userRepository.GetByIdAsync(tip.IdUser);

        var model = new UserModel
        {
            Id = entity.Id,
            Email = entity.Email,
            PasswordHash = entity.PasswordHash,
            ProfilePicture = entity.ProfilePicture,
            Username = entity.Username,
            Plants = entity.Plants,
            Images = entity.Images,
            Tips = null
        };

        return new TipWithPlantModel
        {
            Id = tip.Id,
            IdUser = tip.IdUser,
            IdImage = tip.IdImage,
            IdPlant = tip.IdPlant,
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
                IdUser = tip.Plant.IdUser,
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
                .Find(comment => comment.IdTip == tip.Id)
                .Adapt<List<CommentModel>>(),
            User = model
        };
    }

    public async Task<List<TipModel>> GetByCategory(CategoryType category)
    {
        var entity = await _tipRepository.GetByCategoryAsync(category);

        if (entity is null)
        {
            throw new KeyNotFoundException("Entity not found");
        }
        var result = new List<TipModel>();
        foreach (var tip in entity)
        {
            var userEntity = await _userRepository.GetByIdAsync(tip.IdUser);
            var userModel = userEntity is null ? null : new UserModel
            {
                Id = userEntity.Id,
                Email = userEntity.Email,
                PasswordHash = userEntity.PasswordHash,
                ProfilePicture = userEntity.ProfilePicture,
                Username = userEntity.Username,
                Plants = userEntity.Plants,
                Images = userEntity.Images,
                Tips = null
            };

            result.Add(new TipModel
            {
                Id = tip.Id,
                IdUser = tip.IdUser,
                IdImage = tip.IdImage,
                IdPlant = tip.IdPlant,
                Title = tip.Title,
                Category = tip.Category,
                Date = tip.Date,
                Season = tip.Season,
                Instructions = tip.Instructions,
                Tools = tip.Tools,
                BestTiming = tip.BestTiming,
                CommonMistakes = tip.CommonMistakes,
                User = userModel
            });
        }

        return result;
    }

    public async Task<List<TipModel>> GetBySeason(SeasonType season)
    {
        var entity = await _tipRepository.GetBySeasonAsync(season);

        if (entity is null)
        {
            throw new KeyNotFoundException("Entity not found");
        }
        var result = new List<TipModel>();
        foreach (var tip in entity)
        {
            var userEntity = await _userRepository.GetByIdAsync(tip.IdUser);
            var userModel = userEntity is null ? null : new UserModel
            {
                Id = userEntity.Id,
                Email = userEntity.Email,
                PasswordHash = userEntity.PasswordHash,
                ProfilePicture = userEntity.ProfilePicture,
                Username = userEntity.Username,
                Plants = userEntity.Plants,
                Images = userEntity.Images,
                Tips = null
            };

            result.Add(new TipModel
            {
                Id = tip.Id,
                IdUser = tip.IdUser,
                IdImage = tip.IdImage,
                IdPlant = tip.IdPlant,
                Title = tip.Title,
                Category = tip.Category,
                Date = tip.Date,
                Season = tip.Season,
                Instructions = tip.Instructions,
                Tools = tip.Tools,
                BestTiming = tip.BestTiming,
                CommonMistakes = tip.CommonMistakes,
                User = userModel
            });
        }

        return result;
    }

    public async Task<List<TipWithPlantModel>> GetByType(PlantType plantType)
    {
        var tips = await _tipRepository.GetByTypeAsync(plantType);

        var result = new List<TipWithPlantModel>();
        foreach (var tip in tips)
        {
            var userEntity = await _userRepository.GetByIdAsync(tip.IdUser);
            var userModel = userEntity is null ? null : new UserModel
            {
                Id = userEntity.Id,
                Email = userEntity.Email,
                PasswordHash = userEntity.PasswordHash,
                ProfilePicture = userEntity.ProfilePicture,
                Username = userEntity.Username,
                Plants = userEntity.Plants,
                Images = userEntity.Images,
                Tips = null
            };

            result.Add(new TipWithPlantModel
            {
                Id = tip.Id,
                IdUser = tip.IdUser,
                IdImage = tip.IdImage,
                IdPlant = tip.IdPlant,
                Title = tip.Title,
                Category = tip.Category,
                Date = tip.Date,
                Season = tip.Season,
                Instructions = tip.Instructions,
                Tools = tip.Tools,
                BestTiming = tip.BestTiming,
                CommonMistakes = tip.CommonMistakes,

                Plant = tip.Plant is null ? null! : new PlantModel
                {
                    Id = tip.Plant.Id,
                    IdUser = tip.Plant.IdUser,
                    Name = tip.Plant.Name,
                    SoilType = tip.Plant.SoilType,
                    PlantingDate = tip.Plant.PlantingDate,
                    TempMax = tip.Plant.TempMax,
                    WaterFrequency = tip.Plant.WaterFrequency,
                    Location = tip.Plant.Location,
                    PlantType = tip.Plant.PlantType,
                    Difficulty = tip.Plant.Difficulty
                },
                User = userModel
            });
        }

        return result;
    }
    public async Task<List<TipWithPlantModel>> GetByDifficulty(Difficulty difficulty)
    {
        var tips = await _tipRepository.GetByDifficultyAsync(difficulty);

        var result = new List<TipWithPlantModel>();
        foreach (var tip in tips)
        {
            var userEntity = await _userRepository.GetByIdAsync(tip.IdUser);
            var userModel = userEntity is null ? null : new UserModel
            {
                Id = userEntity.Id,
                Email = userEntity.Email,
                PasswordHash = userEntity.PasswordHash,
                ProfilePicture = userEntity.ProfilePicture,
                Username = userEntity.Username,
                Plants = userEntity.Plants,
                Images = userEntity.Images,
                Tips = null
            };

            result.Add(new TipWithPlantModel
            {
                Id = tip.Id,
                IdUser = tip.IdUser,
                IdImage = tip.IdImage,
                IdPlant = tip.IdPlant,
                Title = tip.Title,
                Category = tip.Category,
                Date = tip.Date,
                Season = tip.Season,
                Instructions = tip.Instructions,
                Tools = tip.Tools,
                BestTiming = tip.BestTiming,
                CommonMistakes = tip.CommonMistakes,

                Plant = tip.Plant is null ? null! : new PlantModel
                {
                    Id = tip.Plant.Id,
                    IdUser = tip.Plant.IdUser,
                    Name = tip.Plant.Name,
                    SoilType = tip.Plant.SoilType,
                    PlantingDate = tip.Plant.PlantingDate,
                    TempMax = tip.Plant.TempMax,
                    WaterFrequency = tip.Plant.WaterFrequency,
                    Location = tip.Plant.Location,
                    PlantType = tip.Plant.PlantType,
                    Difficulty = tip.Plant.Difficulty
                },
                User = userModel
            });
        }

        return result;
    }

    public async Task<List<TipModel>> GetByPlantId(Guid plantId)
    {
        var entity = await _tipRepository.GetByPlantIdAsync(plantId);
        if (entity is null)
        {
            throw new KeyNotFoundException("Entity not found");
        }

        var result = new List<TipModel>();
        foreach (var tip in entity)
        {
            var userEntity = await _userRepository.GetByIdAsync(tip.IdUser);
            var userModel = userEntity is null ? null : new UserModel
            {
                Id = userEntity.Id,
                Email = userEntity.Email,
                PasswordHash = userEntity.PasswordHash,
                ProfilePicture = userEntity.ProfilePicture,
                Username = userEntity.Username,
                Plants = userEntity.Plants,
                Images = userEntity.Images,
                Tips = null
            };

            result.Add(new TipModel
            {
                Id = tip.Id,
                IdUser = tip.IdUser,
                IdImage = tip.IdImage,
                IdPlant = tip.IdPlant,
                Title = tip.Title,
                Category = tip.Category,
                Date = tip.Date,
                Season = tip.Season,
                Instructions = tip.Instructions,
                Tools = tip.Tools,
                BestTiming = tip.BestTiming,
                CommonMistakes = tip.CommonMistakes,
                User = userModel
            });
        }

        return result;
    }

    public async Task<List<TipModel>> SearchByKeyword(string keyword)
    {
        var entity = await _tipRepository.SearchByKeywordAsync(keyword);
        if (entity is null)
        {
            throw new KeyNotFoundException("Entity not found");
        }

        var result = new List<TipModel>();
        foreach (var tip in entity)
        {
            var userEntity = await _userRepository.GetByIdAsync(tip.IdUser);
            var userModel = userEntity is null ? null : new UserModel
            {
                Id = userEntity.Id,
                Email = userEntity.Email,
                PasswordHash = userEntity.PasswordHash,
                ProfilePicture = userEntity.ProfilePicture,
                Username = userEntity.Username,
                Plants = userEntity.Plants,
                Images = userEntity.Images,
                Tips = null
            };

            result.Add(new TipModel
            {
                Id = tip.Id,
                IdUser = tip.IdUser,
                IdImage = tip.IdImage,
                IdPlant = tip.IdPlant,
                Title = tip.Title,
                Category = tip.Category,
                Date = tip.Date,
                Season = tip.Season,
                Instructions = tip.Instructions,
                Tools = tip.Tools,
                BestTiming = tip.BestTiming,
                CommonMistakes = tip.CommonMistakes,
                User = userModel
            });
        }

        return result;
    }

    public async Task Create(TipCreateModel model)
    {
        var validationResult = await _validator.ValidateAsync(model);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var entity = model.Adapt<TipEntity>();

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

        var image = await _imageRepository.GetByIdAsync(model.IdImage);
        if (image == null)
        {
            throw new KeyNotFoundException("Image not found");
        }

        entity.Id = Guid.NewGuid();
        entity.IdUser = model.IdUser;
        entity.IdImage = model.IdImage;
        entity.Title = model.Title;
        entity.Category = model.Category;
        entity.Date = DateOnly.FromDateTime(DateTime.Now);
        entity.Season = model.Season;
        entity.Instructions = model.Instructions;
        entity.Tools = model.Tools;
        entity.BestTiming = model.BestTiming;
        entity.CommonMistakes = model.CommonMistakes;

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

        var comments = _commentRepository.Find(c => c.IdTip == id).ToList();
        foreach (var comment in comments)
        {
            _commentRepository.Remove(comment);
        }

        _tipRepository.Remove(entity);
        await _tipRepository.SaveChangesAsync();
    }
}