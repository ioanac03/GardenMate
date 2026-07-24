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

namespace SP2026.UnitTests.UnitTests.Services
{
    public class PlantServiceTests
    {
        private readonly Mock<IPlantRepository> _repositoryMock = new();
        private readonly Mock<IRepository<UserEntity>> _userRepositoryMock = new();
        private readonly Mock<IRepository<ImageEntity>> _imageRepositoryMock = new();
        private readonly Mock<IImageService> _imageServiceMock = new();
        private readonly Mock<IValidator<PlantCreateModel>> _validatorMock = new();
        private readonly PlantService _sut;

        public PlantServiceTests()
        {
            _sut = new PlantService(_repositoryMock.Object, _userRepositoryMock.Object, _imageRepositoryMock.Object, _imageServiceMock.Object, _validatorMock.Object);
        }

        [Fact]
        public async Task Create_WhenModelIsValid_ShouldAddPlantAndReturnMode()
        {
            var userId = Guid.NewGuid();

            var plantModel = new PlantCreateModel
            {
                IdUser = userId,
                Name = "Wildflower321",
                SoilType = SoilType.Loam,
                PlantingDate = new DateOnly(2022, 2, 4),
                TempMax = 35,
                WaterFrequency = Water.FourTimesAWeek,
                Location = PlantLocation.Outdoor,
                PlantType = PlantType.Flower,
                Difficulty = Difficulty.Easy
            };


            var user = new UserEntity
            {
                Id = userId,
                Email = "gold@gmail.com",
                Username = "Tywin",
                PasswordHash = "lannister",
                ProfilePicture = ProfilePictures.Poza5
            };

            _userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);

            _validatorMock.Setup(v => v.ValidateAsync(plantModel, It.IsAny<CancellationToken>()))
        .ReturnsAsync(new ValidationResult());

            await _sut.Create(plantModel);

            _repositoryMock.Verify(r => r.Add(It.Is<PlantEntity>(p => p.Name == plantModel.Name)), Times.Once);

            _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task GetById_WhenPlantDoesNotExist_ShouldThrowKeyNotFoundException()
        {
            var id = Guid.NewGuid();

            _repositoryMock.Setup(r => r.GetByIdWithDetailsAsync(id)).ReturnsAsync((PlantEntity?)null);

            var result = async () => await _sut.GetById(id);

            await result.Should().ThrowAsync<KeyNotFoundException>()
             .WithMessage("Entity not found");
        }

    }
}