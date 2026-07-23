using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Moq;
using SP2026.Business.Models;
using SP2026.Business.Services;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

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
    }
}
