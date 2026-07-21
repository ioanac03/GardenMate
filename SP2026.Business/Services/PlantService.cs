using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Mvc.Infrastructure;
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

        public async Task Create(PlantCreateModel model)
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
            var entity = new PlantEntity
            {
                Id = Guid.NewGuid(),
                IdUser = model.IdUser,
                Name = model.Name,
                SoilType = model.SoilType,
                PlantingDate = model.PlantingDate,
                TempMax = model.TempMax,
                WaterFrequency = model.WaterFrequency,
                Location = model.Location,
                PlantType = model.PlantType,
                Difficulty = model.Difficulty
            };
            _repository.Add(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task Update(Guid id, PlantCreateModel model)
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
            entity.SoilType = model.SoilType;
            entity.PlantingDate = model.PlantingDate;
            entity.TempMax = model.TempMax;
            entity.WaterFrequency = model.WaterFrequency;
            entity.Location = model.Location;
            entity.Difficulty = model.Difficulty;
            entity.PlantType = model.PlantType;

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

            var imagine = _imageRepository.Find(i => i.Plant.Id == id).FirstOrDefault();
            if (imagine != null)
            {
                await _imageService.Delete(imagine.Id);
            }

            _repository.Remove(entity);
            await _repository.SaveChangesAsync();
        }

    }
}
