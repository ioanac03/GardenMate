using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SP2026.Business.Models;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using System.Net;
using System.Net.Http.Json;
namespace SP2026.UnitTests.IntegrationTests.Controllers
{
    [Collection("IntegrationTests")]
    public class PlantControllerTest(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
    {
        [Fact]
        public async Task GetAll_ShouldReturnAllPlantsFromDatabase()
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "Castamere",
                PasswordHash = "Lanister",
                Email = "gold@gmail.com",
                ProfilePicture = ProfilePictures.Poza1
            };

            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var idUser = user.Id;

            var plant1 = new PlantEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Name = "Ghiocel123",
                SoilType = 0,
                PlantingDate = new DateOnly(2022, 2, 4),
                TempMax = 30,
                WaterFrequency = 0,
                Location = 0,
                PlantType = 0,
                Difficulty = 0
            };

            var plant2 = new PlantEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Name = "Trandafir123",
                SoilType = 0,
                PlantingDate = new DateOnly(2021, 1, 16),
                TempMax = 30,
                WaterFrequency = 0,
                Location = 0,
                PlantType = 0,
                Difficulty = 0
            };
            DbContext.Plants.Add(plant1);
            await DbContext.SaveChangesAsync();
            DbContext.Plants.Add(plant2);
            await DbContext.SaveChangesAsync();

            var response = await HttpClient.GetAsync("/api/Plant");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            DbContext.ChangeTracker.Clear(); // de vazut in viitor daca este alta abordate mai utila
            // linia de sus sterge din cache-ul EF Core si citeste direct din DB Fake

            var plants = await DbContext.Plants.ToListAsync();
            plants.Should().NotBeNull();
            plants.Should().NotBeEmpty();
            plants.Should().Contain(p => p.Name == "Ghiocel123");
            plants.Should().Contain(p => p.Name == "Trandafir123");
        }

        [Fact]
        public async Task GetById_WithValidId_ShouldReturnOK()
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "Castamere",
                PasswordHash = "Lanister",
                Email = "gold@gmail.com",
                ProfilePicture = ProfilePictures.Poza1
            };

            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var idUser = user.Id;

            var plant = new PlantEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Name = "Ghiocel123",
                SoilType = 0,
                PlantingDate = new DateOnly(2022, 2, 4),
                TempMax = 30,
                WaterFrequency = 0,
                Location = 0,
                PlantType = 0,
                Difficulty = 0
            };

            DbContext.Plants.Add(plant);
            await DbContext.SaveChangesAsync();

            var id = plant.Id;

            var response = await HttpClient.GetAsync($"api/Plant/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var plantToBeFound = await DbContext.Plants.FindAsync(id);
            plantToBeFound.Should().NotBeNull();
        }

        [Fact]
        public async Task GetById_WithInvalidId_ShouldReturnNotFound()
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "Castamere",
                PasswordHash = "Lanister",
                Email = "gold@gmail.com",
                ProfilePicture = ProfilePictures.Poza1
            };

            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var idUser = user.Id;

            var plant = new PlantEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Name = "Ghiocel123",
                SoilType = 0,
                PlantingDate = new DateOnly(2022, 2, 4),
                TempMax = 30,
                WaterFrequency = 0,
                Location = 0,
                PlantType = 0,
                Difficulty = 0
            };

            DbContext.Plants.Add(plant);
            await DbContext.SaveChangesAsync();

            var id = Guid.NewGuid();

            var response = await HttpClient.GetAsync($"api/Plant/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var plantToBeFound = await DbContext.Plants.FindAsync(id);
            plantToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsAPlant_ShouldReturnNoContent()
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "Castamere",
                PasswordHash = "Lanister",
                Email = "gold@gmail.com",
                ProfilePicture = ProfilePictures.Poza1
            };

            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var idUser = user.Id;

            var plant = new PlantEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Name = "Ghiocel123",
                SoilType = 0,
                PlantingDate = new DateOnly(2022, 2, 4),
                TempMax = 30,
                WaterFrequency = 0,
                Location = 0,
                PlantType = 0,
                Difficulty = 0
            };

            DbContext.Plants.Add(plant);
            await DbContext.SaveChangesAsync();

            var id = plant.Id;

            var response = await HttpClient.DeleteAsync($"api/Plant/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            DbContext.ChangeTracker.Clear(); // de vazut in viitor daca este alta abordate mai utila
            // linia de sus sterge din cache-ul EF Core si citeste direct din DB Fake

            var plantToBeFound = await DbContext.Plants.FindAsync(id);
            plantToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsNoPlant_ShouldReturnNotFound()
        {

            var id = Guid.NewGuid();

            var response = await HttpClient.DeleteAsync($"api/Plant/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            DbContext.ChangeTracker.Clear(); // de vazut in viitor daca este alta abordate mai utila
            // linia de sus sterge din cache-ul EF Core si citeste direct din DB Fake
        }

        [Fact]
        public async Task UpdatePlantData_WhenThereIsAValidIdAndValidation_ShouldReturnNoContent()
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "Castamere",
                PasswordHash = "Lanister",
                Email = "gold@gmail.com",
                ProfilePicture = ProfilePictures.Poza1
            };

            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var idUser = user.Id;

            var plant = new PlantEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Name = "Ghiocel123",
                SoilType = 0,
                PlantingDate = new DateOnly(2022, 2, 4),
                TempMax = 30,
                WaterFrequency = 0,
                Location = 0,
                PlantType = 0,
                Difficulty = 0
            };

            DbContext.Plants.Add(plant);
            await DbContext.SaveChangesAsync();

            var model = new PlantCreateModel
            {
                IdUser = idUser,
                Name = "Wildflower321",
                SoilType = SoilType.Loam,
                PlantingDate = new DateOnly(2022, 2, 4),
                TempMax = 35,
                WaterFrequency = Water.FourTimesAWeek,
                Location = PlantLocation.Outdoor,
                PlantType = PlantType.Flower,
                Difficulty = Difficulty.Easy
            };

            var id = plant.Id;

            var response = await HttpClient.PutAsJsonAsync($"api/Plant/{id}", model);

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var plantToBeFound = await DbContext.Plants.FindAsync(id);
            plantToBeFound.Should().NotBeNull();
        }

        [Fact]
        public async Task UpdatePlantData_WhenThereIsAnInvalidId_ShouldReturnNotFound()
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "Castamere",
                PasswordHash = "Lanister",
                Email = "gold@gmail.com",
                ProfilePicture = ProfilePictures.Poza1
            };

            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var idUser = user.Id;

            var plant = new PlantEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Name = "Ghiocel123",
                SoilType = 0,
                PlantingDate = new DateOnly(2022, 2, 4),
                TempMax = 30,
                WaterFrequency = 0,
                Location = 0,
                PlantType = 0,
                Difficulty = 0
            };

            DbContext.Plants.Add(plant);
            await DbContext.SaveChangesAsync();

            var model = new PlantCreateModel
            {
                IdUser = idUser,
                Name = "Wildflower321",
                SoilType = SoilType.Loam,
                PlantingDate = new DateOnly(2022, 2, 4),
                TempMax = 35,
                WaterFrequency = Water.FourTimesAWeek,
                Location = PlantLocation.Outdoor,
                PlantType = PlantType.Flower,
                Difficulty = Difficulty.Easy
            };

            var id = Guid.NewGuid();

            var response = await HttpClient.PutAsJsonAsync($"api/Plant/{id}", model);

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var plantToBeFound = await DbContext.Plants.FindAsync(id);
            plantToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task UpdatePlantData_WhenValidationFailed_ShouldReturnBadRequest()
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = "Castamere",
                PasswordHash = "Lanister",
                Email = "gold@gmail.com",
                ProfilePicture = ProfilePictures.Poza1
            };

            DbContext.Users.Add(user);
            await DbContext.SaveChangesAsync();

            var idUser = user.Id;

            var plant = new PlantEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Name = "Ghiocel123",
                SoilType = 0,
                PlantingDate = new DateOnly(2022, 2, 4),
                TempMax = 30,
                WaterFrequency = 0,
                Location = 0,
                PlantType = 0,
                Difficulty = 0
            };

            DbContext.Plants.Add(plant);
            await DbContext.SaveChangesAsync();

            var model = new PlantCreateModel
            {
                IdUser = idUser,
                Name = "Wildflower321",
                SoilType = SoilType.Loam,
                PlantingDate = new DateOnly(2022, 2, 4),
                TempMax = 5000000,
                WaterFrequency = Water.FourTimesAWeek,
                Location = PlantLocation.Outdoor,
                PlantType = PlantType.Flower,
                Difficulty = Difficulty.Easy
            };

            var id = plant.Id;

            var response = await HttpClient.PutAsJsonAsync($"api/Plant/{id}", model);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        }
    }
}
