using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using SP2026.Business.Models;
using SP2026.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using SP2026.Infrastructure.Entities;

namespace SP2026.UnitTests.IntegrationTests.Controllers
{
    [Collection("IntegrationTests")]
    public class AuthControllerTests(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
    {
        [Fact]
        public async Task Register_ShouldReturnOk_WhenRegisteringWithGoodValidationAndNoDuplicateUser()
        {
            var request = new RegisterRequestModel
            {
                Username = "Ezio",
                Password = "creed",
                ConfirmPassword = "creed",
                Email = "test@gmail.com",
                ProfilePicture = Infrastructure.Enums.ProfilePictures.Poza1
            };

            var response = await HttpClient.PostAsJsonAsync("/api/Auth/register", request);

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            DbContext.ChangeTracker.Clear();

            var users = await DbContext.Users.FirstOrDefaultAsync(u => u.Email == "test@gmail.com");
            users.Should().NotBeNull();
            users.Username.Should().Be("Ezio");

        }

        [Fact]
        public async Task Register_ShouldReturnBadRequest_WhenValidationFails()
        {
            var request = new RegisterRequestModel
            {
                Username = "Ezio",
                Password = "creed",
                ConfirmPassword = "creed",
                Email = "nuvreauMail.com",
                ProfilePicture = Infrastructure.Enums.ProfilePictures.Poza1
            };

            var response = await HttpClient.PostAsJsonAsync("/api/Auth/register", request);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Register_ShouldReturnConflict_WhenUserExistsWithSameEmail()
        {
            var request = new RegisterRequestModel
            {
                Username = "Ezio",
                Password = "creed",
                ConfirmPassword = "creed",
                Email = "test@gmail.com",
                ProfilePicture = Infrastructure.Enums.ProfilePictures.Poza1
            };

            var request2 = new RegisterRequestModel
            {
                Username = "Gheorghe",
                Password = "creed",
                ConfirmPassword = "creed",
                Email = "test@gmail.com",
                ProfilePicture = Infrastructure.Enums.ProfilePictures.Poza1
            };

            var response = await HttpClient.PostAsJsonAsync("/api/Auth/register", request);

            var response2 = await HttpClient.PostAsJsonAsync("/api/Auth/register", request2);

            response2.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        [Fact]
        public async Task Login_ShouldReturnOk_WhenLoginInfoIsCorrectAndUserExists()
        {
            var register = new RegisterRequestModel
            {
                Username = "Ezio",
                Password = "creed",
                ConfirmPassword = "creed",
                Email = "test@gmail.com",
                ProfilePicture = Infrastructure.Enums.ProfilePictures.Poza1
            };

            await HttpClient.PostAsJsonAsync("/api/Auth/register", register);

            var request = new LoginRequestModel
            {
                Email = "test@gmail.com",
                Password = "creed"
            };

            var response = await HttpClient.PostAsJsonAsync("/api/Auth/login", request);

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var user = await DbContext.Users.FirstOrDefaultAsync(u => u.Email == "test@gmail.com");
            user.Should().NotBeNull();
            user.Email.Should().Be("test@gmail.com");
        }

        [Fact]
        public async Task Login_ShouldReturnUnauthorized_WhenLoginInfoIsIncorrect()
        {
            var register = new RegisterRequestModel
            {
                Username = "Ezio",
                Password = "creed",
                ConfirmPassword = "creed",
                Email = "test@gmail.com",
                ProfilePicture = Infrastructure.Enums.ProfilePictures.Poza1
            };

            await HttpClient.PostAsJsonAsync("/api/Auth/register", register);

            var request = new LoginRequestModel
            {
                Email = "test@gmail.com",
                Password = "bad"
            };

            var response = await HttpClient.PostAsJsonAsync("/api/Auth/login", request);

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        }

        [Fact]
        public async Task Login_ShouldReturnUnauthorized_WhenUserIsNotInTheDatabase()
        {
            var request = new LoginRequestModel
            {
                Email = "test@gmail.com",
                Password = "creed"
            };

            var response = await HttpClient.PostAsJsonAsync("/api/Auth/login", request);

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Refresh_ShouldReturnOk_WhenUserExistAndRefreshTokenNotExpired()
        {
            var register = new RegisterRequestModel
            {
                Username = "Ezio",
                Password = "creed",
                ConfirmPassword = "creed",
                Email = "test@gmail.com",
                ProfilePicture = Infrastructure.Enums.ProfilePictures.Poza1
            };

            await HttpClient.PostAsJsonAsync("/api/Auth/register", register);

            var login = new LoginRequestModel
            {
                Email = "test@gmail.com",
                Password = "creed"
            };

            await HttpClient.PostAsJsonAsync("/api/Auth/login", login);

            var response = await HttpClient.PostAsync("/api/Auth/refresh",null);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Refresh_ShouldReturnUnauthorized_WhenRefreshTokenValueIsEmpty()
        {

            var response = await HttpClient.PostAsync("/api/Auth/refresh", null);

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }


        private static string GetHash(string value)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(value));
            return Convert.ToBase64String(hash);
        }

        //[Fact]
        //public async Task Refresh_ShouldReturnUnauthorized_WhenRefreshTokenExpired()
        //{

        //    var register = new RegisterRequestModel
        //    {
        //        Username = "Ezio",
        //        Password = "creed",
        //        ConfirmPassword = "creed",
        //        Email = "test@gmail.com",
        //        Picture = Infrastructure.Enums.ProfilePictures.Poza1
        //    };

        //    await HttpClient.PostAsJsonAsync("/api/Auth/register", register);

        //    var user = await DbContext.Users.FirstOrDefaultAsync(u => u.Email == "test@gmail.com");

        //    var idUser = user.Id;

        //    var rawTokenValue = "Value";
        //    var expiredToken = new RefreshHashTokenEntity
        //    {
        //        Id = Guid.NewGuid(),
        //        IdUser = idUser,
        //        HashToken = GetHash(rawTokenValue),
        //        Created = DateTime.UtcNow.AddDays(-1),
        //        Expires = DateTime.UtcNow.AddDays(-1)
        //    };
        //    DbContext.RefreshHashToken.Add(expiredToken);
        //    await DbContext.SaveChangesAsync();

        //    var request = new HttpRequestMessage(HttpMethod.Post, "/api/Auth/refresh");
        //    request.Headers.Add("Cookie", $"refreshToken={rawTokenValue}");

        //    var response = await HttpClient.SendAsync(request);

        //    response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        //}

    }
}
