using FluentValidation;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using Moq;
using SP2026.Business.Services;

namespace SP2026.UnitTests.UnitTests.Services
{
    public class ImageServiceTests
    {
        private readonly Mock<IImageRepository> _repositoryMock = new();
        private readonly Mock<IRepository<UserEntity>> _userRepositoryMock = new();
        private readonly Mock<IWebHostEnvironment> _webHostEnvironmentMock = new();
        private readonly Mock<IRepository<PlantEntity>> _plantRepositoryMock = new();
        private readonly Mock<IFileService> _fileServiceMock = new();
        private readonly Mock<IValidator<IFormFile>> _fileValidatorMock = new();
        private readonly ImageService _sut;

        public ImageServiceTests()
        {
            _sut = new ImageService(_repositoryMock.Object, _userRepositoryMock.Object, _webHostEnvironmentMock.Object, _plantRepositoryMock.Object, _fileServiceMock.Object, _fileValidatorMock.Object);
        }
    }
}
