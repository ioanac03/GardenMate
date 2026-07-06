using System;
using System.Collections.Generic;
using System.Text;
using Mapster;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Business.Services
{
    public class ImageService : IImageService
    {
        public readonly IRepository<ImageEntity> _imageRepository;

        public ImageService(IRepository<ImageEntity> imageRepository)
        {
            _imageRepository = imageRepository;
        }

        //GET
        public async Task<IEnumerable<ImageModel>> GetAll()
        {
            var models = await _imageRepository.GetAllAsync();
            return models.Adapt<IEnumerable<ImageModel>>();
        }

        public async Task<ImageModel> GetById(Guid id)
        {
            var model = await _imageRepository.GetByIdAsync(id);
            if (model == null) throw new KeyNotFoundException("Entity not found");
            return model.Adapt<ImageModel>();
        }

        //POST
        public async Task Create(ImageModel model)
        {
            var entity = model.Adapt<ImageEntity>();
            entity.Id = Guid.NewGuid();
            _imageRepository.Add(entity);
            await _imageRepository.SaveChangesAsync();
        }

        //UPDATE
        public async Task Update(Guid id, ImageModel model)
        {
            var entity = await _imageRepository.GetByIdAsync(id);
            if (entity == null) throw new KeyNotFoundException("Entity not found");
            entity.FilePath = model.FilePath;
            entity.ContentType = model.ContentType;
            entity.FileName = model.FileName;
            _imageRepository.Update(entity);
            await _imageRepository.SaveChangesAsync();
        }

        //DELETE
        public async Task Delete(Guid id)
        {
            var entity = await _imageRepository.GetByIdAsync(id);
            if (entity == null) throw new KeyNotFoundException("Entity not found");
            _imageRepository.Remove(entity);
            await _imageRepository.SaveChangesAsync();
        }


    }
}
