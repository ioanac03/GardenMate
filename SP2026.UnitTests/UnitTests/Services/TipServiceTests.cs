using FluentValidation;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using Moq;
using SP2026.Business.Services;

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
    }
}
