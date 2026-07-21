using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using SP2026.Business.Models;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
namespace SP2026.UnitTests.IntegrationTests.Controllers
{
    [Collection("IntegrationTests")]
    public class UserControllerTests(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
    {
        [Fact]
        public async Task GetAll_ShouldReturnAllUsersFromDatabase()
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "Test",
                Email = "ceva@gmail.com",
                PasswordHash = "test",
                ProfilePicture = ProfilePictures.Poza1
            };
            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            // SOLUTIE TEMPORARA
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            jsonOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());

            var response = await HttpClient.GetAsync("/api/User");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<List<UserModel>>(jsonOptions);
            result.Should().NotBeNull();
            result.Should().NotBeEmpty();
            result.Should().Contain(u => u.Email == "ceva@gmail.com");
        }

        [Fact]
        public async Task GetById_WithValidId_ShouldReturnOK()
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "Test",
                Email = "ceva@gmail.com",
                PasswordHash = "test",
                ProfilePicture = ProfilePictures.Poza1
            };

            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var id = user.Id;

            var response = await HttpClient.GetAsync($"api/User/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var userToBeFound = await DbContext.Users.FindAsync(id);
            userToBeFound.Should().NotBeNull();
        }

        [Fact]
        public async Task GetById_WithInvalidId_ShouldReturnNotFound()
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "Test",
                Email = "ceva@gmail.com",
                PasswordHash = "test",
                ProfilePicture = ProfilePictures.Poza1
            };

            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var id = Guid.NewGuid();

            var response = await HttpClient.GetAsync($"api/User/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var userToBeFound = await DbContext.Users.FindAsync(id);
            userToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsAUser_ShouldReturnNoContent()
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "Test",
                Email = "ceva@gmail.com",
                PasswordHash = "test",
                ProfilePicture = ProfilePictures.Poza1
            };

            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var id = user.Id;

            var response = await HttpClient.DeleteAsync($"api/User/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            DbContext.ChangeTracker.Clear(); // de vazut in viitor daca este alta abordate mai utila
            // linia de sus sterge din cache-ul EF Core si citeste direct din DB Fake

            var userToBeFound = await DbContext.Users.FindAsync(id);
            userToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsNoUser_ShouldReturnNotFound()
        {

            var id = Guid.NewGuid();

            var response = await HttpClient.DeleteAsync($"api/User/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            DbContext.ChangeTracker.Clear(); // de vazut in viitor daca este alta abordate mai utila
            // linia de sus sterge din cache-ul EF Core si citeste direct din DB Fake
        }

        [Fact]
        public async Task UpdateUserData_WhenThereIsAValidIdAndValidation_ShouldReturnNoContent()
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "Test",
                Email = "ceva@gmail.com",
                PasswordHash = "test",
                ProfilePicture = ProfilePictures.Poza1
            };

            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var id = user.Id;

            var model = new UserCreateModel
            {
                Email = "emailNou@gmail.com",
                Username = "Undertale",
                PasswordHash = "AmSchimbatParola",
                Picture = ProfilePictures.Poza1
            };

            var response = await HttpClient.PutAsJsonAsync($"api/User/{id}",model);

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var userToBeFound = await DbContext.Users.FindAsync(id);
            userToBeFound.Should().NotBeNull();
        }

        [Fact]
        public async Task UpdateUserData_WhenThereIsAnInvalidId_ShouldReturnNotFound()
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "Test",
                Email = "ceva@gmail.com",
                PasswordHash = "test",
                ProfilePicture = ProfilePictures.Poza1
            };

            var model = new UserCreateModel
            {
                Email = "emailNou@gmail.com",
                Username = "Undertale",
                PasswordHash = "AmSchimbatParola",
                Picture = ProfilePictures.Poza1
            };

            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var id = Guid.NewGuid();

            var response = await HttpClient.PutAsJsonAsync($"api/User/{id}", model);

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var userToBeFound = await DbContext.Users.FindAsync(id);
            userToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task UpdateUserData_WhenValidationFailed_ShouldReturnBadRequest()
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "Test",
                Email = "ceva@gmail.com",
                PasswordHash = "test",
                ProfilePicture = ProfilePictures.Poza1
            };

            var model = new UserCreateModel
            {
                Email = "emailNougmail.com",
                Username = "Undertale",
                PasswordHash = "AmSchimbatParola",
                Picture = ProfilePictures.Poza1
            };

            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var id = user.Id;

            var response = await HttpClient.PutAsJsonAsync($"api/User/{id}", model);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        }
    }
}
