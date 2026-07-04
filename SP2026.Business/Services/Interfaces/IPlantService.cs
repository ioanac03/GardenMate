using System;
using System.Collections.Generic;
using System.Text;
using SP2026.Business.Models;

namespace SP2026.Business.Services.Interfaces
{
    public interface IPlantService
    {
        Task<IEnumerable<PlantModel>> GetAll();

        Task<PlantModel> GetById(Guid id);

        Task Create(PlantModel model);

        Task Update(Guid id, PlantModel model);

        Task Delete(Guid id);
    }
}
