using Microsoft.AspNetCore.Http;
using SP2026.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services.Interfaces
{
    public interface IImageService
    {
        Task<IEnumerable<ImageModel>> GetAll();

        Task<ImageModel> GetById(Guid id);

        Task<ImageModel> Create(IFormFile file, Guid userId, Guid plantId);

        Task Update(Guid id, Guid userId, ImageCreateModel model);

        Task Delete(Guid id, Guid userId);
    }
}
