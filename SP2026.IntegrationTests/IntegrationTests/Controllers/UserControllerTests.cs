using FluentAssertions;
using SP2026.Business.Models;
using SP2026.Infrastructure;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using System.Net;
using System.Net.Http.Json;
namespace SP2026.UnitTests.IntegrationTests.Controllers
{
    [Collection("IntegrationTests")]
    public class UserControllerTests(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
    {
        [Fact]
        public async Task GetAll_ShouldReturnAllUsersFromDatabase()
        {
            var (user1, user2) = await AddEntities(SetupDataToAddUsers);

            var response = await HttpClient.GetAsync("/api/User");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await GetEntities<UserEntity>();
            result.Should().NotBeNull();
            result.Should().NotBeEmpty();
            result.Should().Contain(u => u.Email == "gold@gmail.com");
            result.Should().Contain(u => u.Email == "GOT@gmail.com");
        }

        [Fact]
        public async Task GetById_WithValidId_ShouldReturnOK()
        {
            var user = await AddEntities(SetupDataToAddUser);

            var id = user.Id;

            var response = await HttpClient.GetAsync($"api/User/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var userToBeFound = await GetEntity<UserEntity>(u => u.Id == id);
            userToBeFound.Should().NotBeNull();
        }

        [Fact]
        public async Task GetById_WithInvalidId_ShouldReturnNotFound()
        {
            var user = await AddEntities(SetupDataToAddUser);

            var id = Guid.NewGuid();

            var response = await HttpClient.GetAsync($"api/User/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var userToBeFound = await GetEntity<UserEntity>(u => u.Id == id);
            userToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsAUser_ShouldReturnNoContent()
        {
            var user = await AddEntities(SetupDataToAddUser);

            var id = user.Id;

            var response = await HttpClient.DeleteAsync($"api/User/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var userToBeFound = await GetEntity<UserEntity>(u => u.Id == id);
            userToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsNoUser_ShouldReturnNotFound()
        {

            var id = Guid.NewGuid();

            var response = await HttpClient.DeleteAsync($"api/User/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task UpdateUserData_WhenThereIsAValidIdAndValidation_ShouldReturnNoContent()
        {
            var user = await AddEntities(SetupDataToAddUser);

            var id = user.Id;

            var model = new UserCreateModel
            {
                Email = "emailNou@gmail.com",
                Username = "Undertale",
                PasswordHash = "AmSchimbatParola",
                ProfilePicture = ProfilePictures.Poza1
            };

            var response = await HttpClient.PutAsJsonAsync($"api/User/{id}",model);

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var userToBeFound = await GetEntity<UserEntity>(u => u.Id == id);
            userToBeFound.Should().NotBeNull();
        }

        [Fact]
        public async Task UpdateUserData_WhenThereIsAnInvalidId_ShouldReturnNotFound()
        {
            var user = await AddEntities(SetupDataToAddUser);

            var model = new UserCreateModel
            {
                Email = "emailNou@gmail.com",
                Username = "Undertale",
                PasswordHash = "AmSchimbatParola",
                ProfilePicture = ProfilePictures.Poza1
            };

            var id = Guid.NewGuid();

            var response = await HttpClient.PutAsJsonAsync($"api/User/{id}", model);

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var userToBeFound = await GetEntity<UserEntity>(u => u.Id == id);
            userToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task UpdateUserData_WhenValidationFailed_ShouldReturnBadRequest()
        {
            var user = await AddEntities(SetupDataToAddUser);

            var model = new UserCreateModel
            {
                Email = "emailNougmail.com",
                Username = "Undertale",
                PasswordHash = "AmSchimbatParola",
                ProfilePicture = ProfilePictures.Poza1
            };

            var id = user.Id;

            var response = await HttpClient.PutAsJsonAsync($"api/User/{id}", model);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        }

        private UserEntity SetupDataToAddUser(MyDbContext dbContext)
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "Castamere",
                PasswordHash = "Lanister",
                Email = "gold@gmail.com",
                ProfilePicture = ProfilePictures.Poza1
            };
            dbContext.Users.Add(user);

            return user;
        }

        private (UserEntity user1, UserEntity user2) SetupDataToAddUsers(MyDbContext dbContext)
        {
            var user1 = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "Castamere",
                PasswordHash = "Lanister",
                Email = "gold@gmail.com",
                ProfilePicture = ProfilePictures.Poza1
            };

            var user2 = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "Tywin",
                PasswordHash = "Gold",
                Email = "GOT@gmail.com",
                ProfilePicture = ProfilePictures.Poza5
            };

            dbContext.Users.Add(user1);
            dbContext.Users.Add(user2);

            return (user1, user2);
        }
    }
}
