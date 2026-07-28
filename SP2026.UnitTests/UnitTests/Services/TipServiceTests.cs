using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using SP2026.Business.Models;
using SP2026.Business.Services;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using SP2026.Infrastructure.Repositories.Interfaces;
using System.Numerics;
using static System.Net.Mime.MediaTypeNames;

namespace SP2026.UnitTests.UnitTests.Services
{
    public class TipServiceTests
    {
        private readonly Mock<ITipRepository> _repositoryMock = new();
        private readonly Mock<IRepository<CommentEntity>> _commentRepositoryMock = new();
        private readonly Mock<IRepository<UserEntity>> _userRepositoryMock = new();
        private readonly Mock<IRepository<ImageEntity>> _imageRepositoryMock = new();
        private readonly Mock<IRepository<PlantEntity>> _plantRepositoryMock = new();
        private readonly Mock<IImageService> _imageServiceMock = new();
        private readonly Mock<IValidator<TipCreateModel>> _validatorMock = new();
        private readonly TipService _sut;

        public TipServiceTests()
        {
            _sut = new TipService(_repositoryMock.Object, _commentRepositoryMock.Object, _imageServiceMock.Object, _userRepositoryMock.Object, _imageRepositoryMock.Object, _plantRepositoryMock.Object, _validatorMock.Object);
        }

        [Fact]
        public async Task Create_WhenModelIsValid_ShouldAddTipAndReturnMode()
        {
            var userId = Guid.NewGuid();
            var imageId = Guid.NewGuid();
            var plantId = Guid.NewGuid();

            var tipModel = new TipCreateModel
            {
                IdUser = userId,
                IdImage = imageId,
                IdPlant = plantId,
                Title = "What to do when raining",
                Category = CategoryType.GeneralCare,
                Date = new DateOnly(2026, 7, 4),
                Season = SeasonType.Autumn,
                Instructions = "Bring the plant indoors",
                Tools = "",
                BestTiming = "Morning",
                CommonMistakes = ""
            };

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

            var image = new ImageEntity
            {
                Id = imageId,
                User = user,
                Plant = plant,
                FilePath = "/uploads/images/cactus1.jpg",
                ContentType = "image/jpeg",
                FileName = "cactus1.jpg",
                UploadedAt = new DateTime(2026, 7, 4, 0, 0, 0, DateTimeKind.Utc)
            };

            _userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
            _plantRepositoryMock.Setup(r => r.GetByIdAsync(plantId)).ReturnsAsync(plant);
            _imageRepositoryMock.Setup(r => r.GetByIdAsync(imageId)).ReturnsAsync(image);

            _validatorMock.Setup(v => v.ValidateAsync(tipModel, It.IsAny<CancellationToken>()))
        .ReturnsAsync(new ValidationResult());

            await _sut.Create(tipModel);

            _repositoryMock.Verify(r => r.Add(It.Is<TipEntity>(t => t.Title == tipModel.Title)), Times.Once);

            _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task GetById_WhenTipDoesNotExist_ShouldThrowKeyNotFoundException()
        {
            var id = Guid.NewGuid();
            _repositoryMock.Setup(r => r.GetByIdAllThePlantAsync(id)).ReturnsAsync((TipEntity?)null);

            var result = async () => await _sut.GetById(id);

            await result.Should().ThrowAsync<KeyNotFoundException>();
        }

    }
}
