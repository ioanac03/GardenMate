using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Moq;
using SP2026.Business.Models;
using SP2026.Business.Services;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using SP2026.Infrastructure.Repositories.Interfaces;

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

        [Fact]
        public async Task Create_WhenFileIsValid_ShouldAddImageAndReturnMode()
        {
            var userId = Guid.NewGuid();
            var plantId = Guid.NewGuid();

            var user = new UserEntity
            {
                Id = userId,
                Email = "gold@gmail.com",
                Username = "Tywin",
                PasswordHash = "lannister",
                ProfilePicture = ProfilePictures.Poza5
            };

            var plant = new PlantEntity
            {
                Id = plantId,
                User = user,
                Name = "Wildflower321",
                SoilType = SoilType.Loam,
                PlantingDate = new DateOnly(2022, 2, 4),
                TempMax = 35,
                WaterFrequency = Water.FourTimesAWeek,
                Location = PlantLocation.Outdoor,
                PlantType = PlantType.Flower,
                Difficulty = Difficulty.Easy
            };

            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.ContentType).Returns("image/jpeg");
            fileMock.Setup(f => f.Length).Returns(1024);

            _fileValidatorMock.Setup(v => v.ValidateAsync(fileMock.Object, It.IsAny<CancellationToken>())).ReturnsAsync(new ValidationResult());
            _userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
            _plantRepositoryMock.Setup(r => r.GetByIdAsync(plantId)).ReturnsAsync(plant);
            _fileServiceMock.Setup(f => f.UploadAsync(fileMock.Object)).ReturnsAsync("cactus1.jpg");

            var result = await _sut.Create(fileMock.Object, userId, plantId);

            result.Should().NotBeNull();
            _repositoryMock.Verify(r => r.Add(It.IsAny<ImageEntity>()), Times.Once);
            _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task GetById_WhenImageDoesNotExist_ShouldThrowKeyNotFoundException()
        {
            var id = Guid.NewGuid();
            _repositoryMock.Setup(r => r.GetByIdWithDetailsAsync(id)).ReturnsAsync((ImageEntity?)null);

            var result = async () => await _sut.GetById(id);

            await result.Should().ThrowAsync<KeyNotFoundException>();
        }
    }
}
