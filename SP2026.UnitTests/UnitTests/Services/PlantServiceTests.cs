using FluentValidation;
using SP2026.Business.Models;
using SP2026.Business.Services;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using Moq;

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



    }
}