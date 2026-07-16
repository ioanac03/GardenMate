using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories;
using SP2026.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services
{
    public class ImageService : IImageService
    {
        public readonly IRepository<ImageEntity> _imageRepository;
        public readonly IRepository<UserEntity> _userRepository;
        private readonly IWebHostEnvironment _webHostEnvironment; // WebHostEnviroment este folosit pentru a detecta unde sunt puse pozele si a le da delete
        private readonly IRepository<PlantEntity> _plantRepository;
        private readonly IFileService _fileService;
        private readonly IValidator<IFormFile> _fileValidator;

        public ImageService(IRepository<ImageEntity> imageRepository, IRepository<UserEntity> userRepository, IWebHostEnvironment webHostEnvironment, IRepository<PlantEntity> plantRepository, IFileService fileService, IRepository<TipEntity> tipRepository, IValidator<IFormFile> fileValidator)
        {
            _imageRepository = imageRepository;
            _userRepository = userRepository;
            _webHostEnvironment = webHostEnvironment;
            _plantRepository = plantRepository;
            _fileService = fileService;
            _fileValidator = fileValidator;
        }

        //GET
        public async Task<IEnumerable<ImageModel>> GetAll()
        {
            var entities = await _imageRepository.GetAllAsync();
            return entities.Adapt<IEnumerable<ImageModel>>();
        }

        public async Task<ImageModel> GetById(Guid id)
        {
            var entity = await _imageRepository.GetByIdAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException("Entity not found");
            }
            return entity.Adapt<ImageModel>();
        }

        //POST
        public async Task<ImageCreateModel> Create(IFormFile file, Guid userId, Guid plantId)
        {
            var validationResult = await _fileValidator.ValidateAsync(file);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }

            var plant = await _plantRepository.GetByIdAsync(plantId);
            if (plant == null)
            {
                throw new KeyNotFoundException("Plant not found");
            }

            //var existingImage = _imageRepository.Find(i => i.IdPlant == plantId).FirstOrDefault();
            //if (existingImage != null)
            //    throw new InvalidOperationException("This plant already has an image attached.");

            var fileName = await _fileService.UploadAsync(file);

            var entity = new ImageEntity
            {
                IdUser = userId,
                IdPlant = plantId,
                FileName = fileName,
                FilePath = $"/uploads/images/{fileName}",
                ContentType = file.ContentType,
                UploadedAt = DateTime.UtcNow
            };

            entity.Id = Guid.NewGuid();
            _imageRepository.Add(entity);
            await _imageRepository.SaveChangesAsync();

            return entity.Adapt<ImageCreateModel>();
        }

        //UPDATE
        public async Task Update(Guid id, Guid userId, ImageCreateModel model)
        {
            var entity = await _imageRepository.GetByIdAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException("Entity not found");
            }
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }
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
            if (entity == null)
            {
                throw new KeyNotFoundException("Entity was not found");
            }

            string wwwRootPath = _webHostEnvironment.WebRootPath;
            string filePath = Path.Combine(wwwRootPath, entity.FilePath.TrimStart('/', '\\'));

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            _imageRepository.Remove(entity);
            await _imageRepository.SaveChangesAsync();
        }


    }
}
