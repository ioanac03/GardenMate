using FluentValidation;
using Mapster;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace SP2026.Business.Services
{
    public class PlantService : IPlantService
    {
        private readonly IRepository<PlantEntity> _repository;
        private readonly IRepository<UserEntity> _userRepository;
        private readonly IRepository<ImageEntity> _imageRepository;
        private readonly IImageService _imageService;
        private readonly IValidator<PlantCreateModel> _validator;

        public PlantService(IRepository<PlantEntity> repository, IRepository<UserEntity> userRepository, IRepository<ImageEntity> imageRepository, IImageService imageService, IValidator<PlantCreateModel> validator)
        {
            _repository = repository;
            _userRepository = userRepository;
            _imageRepository = imageRepository;
            _imageService = imageService;
            _validator = validator;
        }

        public async Task<IEnumerable<PlantModel>> GetAll()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Adapt<IEnumerable<PlantModel>>();
        }

        public async Task<PlantModel> GetById(Guid id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException("Entity not found");
            }
                return entity.Adapt<PlantModel>();
        }

        public async Task Create(PlantCreateModel model, Guid userId, SoilType soil, Water waterFreq, PlantLocation location, PlantType type, Difficulty difficulty)
        {

            var validationResult = await _validator.ValidateAsync(model);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }
            var entity = new PlantEntity
            {
                Id = Guid.NewGuid(),
                IdUser = userId,
                Name = model.Name,
                SoilType = soil,
                PlantingDate = model.PlantingDate,
                TempMax = model.TempMax,
                WaterFrequency = waterFreq,
                Location = location,
                PlantType = type,
                Difficulty = difficulty
            };
            _repository.Add(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task Update(Guid id, PlantCreateModel model, SoilType soil, Water waterFreq, PlantLocation location, PlantType type, Difficulty difficulty)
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

            entity.Name = model.Name;
            entity.SoilType = soil;
            entity.PlantingDate = model.PlantingDate;
            entity.TempMax = model.TempMax;
            entity.WaterFrequency = waterFreq;
            entity.Location = location;
            entity.Difficulty = difficulty;
            entity.PlantType = type;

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

            var imagine = _imageRepository.Find(i => i.IdPlant == id).FirstOrDefault();
            if (imagine != null)
            {
                await _imageService.Delete(imagine.Id);
            }

            _repository.Remove(entity);
            await _repository.SaveChangesAsync();
        }

    }
}
