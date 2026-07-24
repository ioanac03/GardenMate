using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using SP2026.Business.Models;
using SP2026.Business.Services;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using SP2026.Infrastructure.Repositories.Interfaces;
using static System.Net.Mime.MediaTypeNames;

namespace SP2026.UnitTests.UnitTests.Services
{
    public class CommentServiceTests
    {
        private readonly Mock<ICommentRepository> _repositoryMock = new();
        private readonly Mock<IRepository<UserEntity>> _userRepositoryMock = new();
        private readonly Mock<IRepository<TipEntity>> _tipRepositoryMock = new();
        private readonly Mock<IValidator<CommentCreateModel>> _validatorMock = new();
        private readonly CommentService _sut;

        public CommentServiceTests()
        {
            _sut = new CommentService(_repositoryMock.Object, _userRepositoryMock.Object, _tipRepositoryMock.Object, _validatorMock.Object);
        }

        [Fact]
        public async Task Create_WhenModelIsValid_ShouldAddCommentAndReturnModel()
        {
            var userId = Guid.NewGuid();
            var plantId = Guid.NewGuid();
            var tipId = Guid.NewGuid();

            var commentModel = new CommentCreateModel
            {
                IdUser = userId,
                IdTip = tipId,
                Description = "",
                Date = new DateOnly(2027, 1, 3)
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

            var tip = new TipEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Plant = plant,
                Title = "How to water your tomatoes",
                Category = CategoryType.Watering,
                Date = new DateOnly(2026, 7, 4),
                Season = SeasonType.Summer,
                Instructions = "Water daily",
                Tools = "Watering can",
                BestTiming = "Morning",
                CommonMistakes = "Overwatering"
            };

            _validatorMock.Setup(v => v.ValidateAsync(commentModel, It.IsAny<CancellationToken>()))
        .ReturnsAsync(new ValidationResult());

            _userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
            _tipRepositoryMock.Setup(r => r.GetByIdAsync(tipId)).ReturnsAsync(tip);

            await _sut.Create(commentModel);

            _repositoryMock.Verify(r => r.Add(It.Is<CommentEntity>(c => c.Description == commentModel.Description)), Times.Once);

            _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);

        }

        [Fact]
        public async Task GetById_WhenCommentDoesNotExist_ShouldThrowKeyNotFoundException()
        {
            var id = Guid.NewGuid();

            _repositoryMock.Setup(r => r.GetByIdWithDetailsAsync(id)).ReturnsAsync((CommentEntity?)null);

            var result = async () => await _sut.GetById(id);

            await result.Should().ThrowAsync<KeyNotFoundException>()
             .WithMessage("Entity not found");

        }
    }
}
