using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using SP2026.Business.Models;
using SP2026.Infrastructure.Entities;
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
                PasswordHash = "test"
            };
            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var response = await HttpClient.GetAsync("/api/User");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<List<UserModel>>();
            result.Should().NotBeNull();
            result.Should().NotBeEmpty();
            result.Should().Contain(u => u.Email == "ceva@gmail.com");
        }
    }
}
