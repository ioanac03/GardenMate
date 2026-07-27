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
using System.Linq.Expressions;
namespace SP2026.UnitTests.UnitTests.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _repositoryMock = new();
        private readonly Mock<IRepository<PlantEntity>> _plantRepositoryMock = new();
        private readonly Mock<IRepository<ImageEntity>> _imageRepositoryMock = new();
        private readonly Mock<IRepository<TipEntity>> _tipRepositoryMock = new();
        private readonly Mock<IPlantService> _plantServiceMock = new();
        private readonly Mock<ITipService> _tipServiceMock = new();
        private readonly Mock<IValidator<UserCreateModel>> _validatorMock = new();
        private readonly UserService _sut;

        public UserServiceTests()
        {
            _sut = new UserService(_repositoryMock.Object, _plantRepositoryMock.Object, _imageRepositoryMock.Object, _tipRepositoryMock.Object, _plantServiceMock.Object, _tipServiceMock.Object, _validatorMock.Object);
        }

        [Fact]
        public async Task Create_WhenModelIsValid_ShouldAddUserAndReturnModel()
        {
            var userModel = new UserCreateModel
            {
                Email = "gold@gmail.com",
                Username = "Tywin",
                PasswordHash = "lannister",
                ProfilePicture = ProfilePictures.Poza5
            };

            _validatorMock.Setup(v => v.ValidateAsync(userModel, It.IsAny<CancellationToken>()))
        .ReturnsAsync(new ValidationResult());

            await _sut.Create(userModel);

            _repositoryMock.Verify(r => r.Add(It.Is<UserEntity>(u => u.Email == userModel.Email)), Times.Once);

            _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);

        }

        [Fact]
        public async Task GetById_WhenUserDoesNotExist_ShouldThrowKeyNotFoundException()
        {
            var id = Guid.NewGuid();

            _repositoryMock.Setup(r => r.GetByIdWithDetailsAsync(id)).ReturnsAsync((UserEntity?)null);

            var result = async () => await _sut.GetById(id);

            await result.Should().ThrowAsync<KeyNotFoundException>()
             .WithMessage("Entity not found");

        }

    }
}
