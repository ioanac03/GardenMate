using System;
using System.Collections.Generic;
using System.Text;
using SP2026.Business.Models;

namespace SP2026.Business.Services.Interfaces
{
    public interface IImageService
    {
        Task<IEnumerable<ImageModel>> GetAll();

        Task<ImageModel> GetById(Guid id);

        Task Create(ImageModel model);

        Task Update(Guid id, ImageModel model);

        Task Delete(Guid id);
    }
}
