using FluentAssertions;
using SP2026.Business.Models;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace SP2026.UnitTests.IntegrationTests.Controllers
{
    [Collection("IntegrationTests")]
    public class ImageControllerTest(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
    {
        [Fact]
        public async Task GetAll_ShouldReturnAllImagesFromDatabase()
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

            var idUser = user.Id;

            var plant = new PlantEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Name = "Test Planta",
                SoilType = 0,
                PlantType = 0,
                PlantingDate = new DateOnly(2026, 7, 4),
                TempMax = 20.0,
                WaterFrequency = 0,
                Difficulty = 0,
                Location = 0
            };

            var idPlant = plant.Id;

            DbContext.Plants.Add(plant);
            await DbContext.SaveChangesAsync();

            var image = new ImageEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Plant = plant,
                FilePath = "/uploads/images/cactus1.jpg",
                ContentType = "image/jpeg",
                FileName = "cactus1.jpg",
                UploadedAt = new DateTime(2026, 7, 4, 0, 0, 0, DateTimeKind.Utc)
            };

            DbContext.Images.Add(image);
            await DbContext.SaveChangesAsync();

            var response = await HttpClient.GetAsync("/api/Image");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<List<ImageModel>>();
            result.Should().NotBeNull();
            result.Should().NotBeEmpty();
            result.Should().Contain(u => u.FileName == "cactus1.jpg");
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

            var idUser = user.Id;

            var plant = new PlantEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Name = "Test Planta",
                SoilType = 0,
                PlantType = 0,
                PlantingDate = new DateOnly(2026, 7, 4),
                TempMax = 20.0,
                WaterFrequency = 0,
                Difficulty = 0,
                Location = 0
            };

            var idPlant = plant.Id;

            DbContext.Plants.Add(plant);
            await DbContext.SaveChangesAsync();

            var image = new ImageEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Plant = plant,
                FilePath = "/uploads/images/cactus1.jpg",
                ContentType = "image/jpeg",
                FileName = "cactus1.jpg",
                UploadedAt = new DateTime(2026, 7, 4, 0, 0, 0, DateTimeKind.Utc)
            };

            DbContext.Images.Add(image);
            await DbContext.SaveChangesAsync();

            var id = image.Id;

            var response = await HttpClient.GetAsync($"api/Image/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var imageToBeFound = await DbContext.Images.FindAsync(id);
            imageToBeFound.Should().NotBeNull();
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

            var idUser = user.Id;

            var plant = new PlantEntity
            {
                Id = Guid.NewGuid(),
                            User = user,
                Name = "Test Planta",
                SoilType = 0,
                PlantType = 0,
                PlantingDate = new DateOnly(2026, 7, 4),
                TempMax = 20.0,
                WaterFrequency = 0,
                Difficulty = 0,
                Location = 0
            };

            var idPlant = plant.Id;

            DbContext.Plants.Add(plant);
            await DbContext.SaveChangesAsync();

            var image = new ImageEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Plant = plant,
                FilePath = "/uploads/images/cactus1.jpg",
                ContentType = "image/jpeg",
                FileName = "cactus1.jpg",
                UploadedAt = new DateTime(2026, 7, 4, 0, 0, 0, DateTimeKind.Utc)
            };

            var id = Guid.NewGuid();

            var response = await HttpClient.GetAsync($"api/Image/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var imageToBeFound = await DbContext.Images.FindAsync(id);
            imageToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsAImage_ShouldReturnNoContent()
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

            var idUser = user.Id;

            var plant = new PlantEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Name = "Test Planta",
                SoilType = 0,
                PlantType = 0,
                PlantingDate = new DateOnly(2026, 7, 4),
                TempMax = 20.0,
                WaterFrequency = 0,
                Difficulty = 0,
                Location = 0
            };

            var idPlant = plant.Id;

            DbContext.Plants.Add(plant);
            await DbContext.SaveChangesAsync();

            var image = new ImageEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Plant = plant,
                FilePath = "/uploads/images/cactus1.jpg",
                ContentType = "image/jpeg",
                FileName = "cactus1.jpg",
                UploadedAt = new DateTime(2026, 7, 4, 0, 0, 0, DateTimeKind.Utc)
            };

            DbContext.Images.Add(image);
            await DbContext.SaveChangesAsync();

            var id = image.Id;

            var response = await HttpClient.DeleteAsync($"api/Image/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            DbContext.ChangeTracker.Clear(); // de vazut in viitor daca este alta abordate mai utila
            // linia de sus sterge din cache-ul EF Core si citeste direct din DB Fake

            var imageToBeFound = await DbContext.Images.FindAsync(id);
            imageToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsNoImage_ShouldReturnNotFound()
        {

            var id = Guid.NewGuid();

            var response = await HttpClient.DeleteAsync($"api/Image/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            DbContext.ChangeTracker.Clear(); // de vazut in viitor daca este alta abordate mai utila
            // linia de sus sterge din cache-ul EF Core si citeste direct din DB Fake
        }
    }
}
