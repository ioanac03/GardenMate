using SP2026.Business.Models;
using SP2026.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services.Interfaces
{
    public interface IPlantService
    {
        Task<IEnumerable<PlantModel>> GetAll();

        Task<PlantModel> GetById(Guid id);

        Task Create(PlantCreateModel model);

        Task Update(Guid id, PlantCreateModel model, Guid userId);

        Task Delete(Guid id, Guid userId);
    }
}
