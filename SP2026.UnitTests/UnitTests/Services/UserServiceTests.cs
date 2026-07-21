using FluentAssertions;
using FluentValidation;
using Moq;
using SP2026.Business.Models;
using SP2026.Business.Services;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace SP2026.UnitTests.UnitTests.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _repositoryMock = new();
        private readonly Mock<IRepository<PlantEntity>> _plantRepositoryMock = new();
        private readonly Mock<IRepository<ImageEntity>> _imageRepositoryMock = new();
        private readonly Mock<IRepository<TipEntity>> _tipRepositoryMock = new();
        private readonly Mock<IPlantService> _plantServiceMock = new();
        private readonly Mock<ITipService> _tipServiceMock = new()   ;
        private readonly Mock<IValidator<UserCreateModel>> _validatorMock = new();
        private readonly UserService _sut;

        public UserServiceTests()
        {
            _sut = new UserService(_repositoryMock.Object,_plantRepositoryMock.Object,_imageRepositoryMock.Object,_tipRepositoryMock.Object,_plantServiceMock.Object,_tipServiceMock.Object, _validatorMock.Object);
        }

        [Fact]
        public async Task GetAll_Expect_ReturnAllUsers()
        {
            var users = new List<UserEntity>
            {
                new() {Id = Guid.NewGuid(), Email ="test@gmail.com", PasswordHash = "parola123", Username = "Dan", ProfilePicture = Infrastructure.Enums.ProfilePictures.Poza1},
                new() {Id = Guid.NewGuid() , Email = "nustiu@gmail.com", PasswordHash = "parola@" , Username = "Grigore", ProfilePicture = Infrastructure.Enums.ProfilePictures.Poza1}
            };

            _repositoryMock.Setup(r => r.GetAllWithDetailsAsync()).ReturnsAsync(users);
            _plantRepositoryMock.Setup(r => r.Find(It.IsAny<Expression<Func<PlantEntity, bool>>>()))
                .Returns(new List<PlantEntity>());

            _imageRepositoryMock.Setup(r => r.Find(It.IsAny<Expression<Func<ImageEntity, bool>>>()))
                .Returns(new List<ImageEntity>());

            _tipRepositoryMock.Setup(r => r.Find(It.IsAny<Expression<Func<TipEntity, bool>>>()))
                .Returns(new List<TipEntity>());

            var result = await _sut.GetAll();

            result.Should().NotBeNull();
            result.Should().HaveCount(2);
        }
    }
}
