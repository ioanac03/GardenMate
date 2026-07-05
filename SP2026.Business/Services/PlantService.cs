using Mapster;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services
{
    public class PlantService : IPlantService
    {
        private readonly IRepository<PlantEntity> _repository;

        public PlantService(IRepository<PlantEntity> repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<PlantModel>> GetAll()
        {
            var models = await _repository.GetAllAsync();
            return models.Adapt<IEnumerable<PlantModel>>();
        }

        public async Task<PlantModel> GetById(Guid id)
        {
            var model = await _repository.GetByIdAsync(id);
            if (model == null) throw new KeyNotFoundException("Entity not found");
            return model.Adapt<PlantModel>();
        }

        public async Task Create(PlantModel model)
        {
            var entity = new PlantEntity
            {
                Id = Guid.NewGuid(),
                IdUser = model.IdUser,
                Name = model.Name,
                SoilType = model.SoilType,
                PlantingDate = model.PlantingDate,
                TempMax = model.TempMax,
                WaterQuantity = model.WaterQuantity,
                Location = model.Location
            };
            _repository.Add(entity);             
            await _repository.SaveChangesAsync();
        }

        public async Task Update(Guid id, PlantModel model)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) throw new KeyNotFoundException("Entity not found");
            entity.Name = model.Name;
            entity.SoilType = model.SoilType;
            entity.PlantingDate = model.PlantingDate;
            entity.TempMax = model.TempMax;
            entity.WaterQuantity = model.WaterQuantity;
            entity.Location = model.Location;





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
}
