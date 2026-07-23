using Moq;
using FluentValidation;
using SP2026.Business.Models;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using SP2026.Business.Services;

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
    }
}
