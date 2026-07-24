using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Moq;
using SP2026.Business.Models;
using SP2026.Business.Services;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using SP2026.Infrastructure.Repositories.Interfaces;
using System.Linq.Expressions;

namespace SP2026.UnitTests.UnitTests.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IConfiguration> _configurationMock = new();
        private readonly Mock<IRepository<UserEntity>> _userRepositoryMock = new();
        private readonly Mock<IRefreshHashTokenRepository> _refreshHashTokenRepositoryMock = new();
        private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock = new();
        private readonly Mock<IValidator<RegisterRequestModel>> _validatorMock = new();
        private readonly AuthService _sut;

        public AuthServiceTests()
        {
            _sut = new AuthService(_configurationMock.Object, _userRepositoryMock.Object, _refreshHashTokenRepositoryMock.Object, _httpContextAccessorMock.Object, _validatorMock.Object);
        }

        [Fact]
        public async Task Login_WhenPasswordIsIncorrect_ShouldReturnNull()
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Email = "test@gmail.com",
                Username = "Ezio",
                PasswordHash = "hash123",
                ProfilePicture = ProfilePictures.Poza1
            };

            _userRepositoryMock.Setup(r => r.Find(It.IsAny<Expression<Func<UserEntity, bool>>>()))
                .Returns(new List<UserEntity> { user });

            var loginRequest = new LoginRequestModel { Email = "test@gmail.com", Password = "parola123" };

            var result = await _sut.Login(loginRequest);

            result.Should().BeNull();
        }
    }
}
