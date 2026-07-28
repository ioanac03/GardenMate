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
    public class PlantControllerTest(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
    {
        private static readonly Guid TestUserId = Guid.Parse("12345678-1234-1234-1234-123456789012");
        [Fact]
        public async Task GetAll_ShouldReturnAllPlantsFromDatabase()
        {
            var (user, plant1,plant2,plant3) = await AddEntities(SetupDataToAddPlants);

            var response = await HttpClient.GetAsync("/api/Plant");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var plants = await GetEntities<PlantEntity>();
            plants.Should().NotBeNull();
            plants.Should().NotBeEmpty();
            plants.Should().Contain(p => p.Name == "Ghiocel");
            plants.Should().Contain(p => p.Name == "Trandafir");
            plants.Should().Contain(p => p.Name == "Wildflower");
        }

        [Fact]
        public async Task GetById_WithValidId_ShouldReturnOK()
        {
            var (user, plant) = await AddEntities(SetupDataToAddPlant);

            var id = plant.Id;

            var response = await HttpClient.GetAsync($"api/Plant/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var plantToBeFound = await GetEntity<PlantEntity>(p => p.Id == id);
            plantToBeFound.Should().NotBeNull();
        }

        [Fact]
        public async Task GetById_WithInvalidId_ShouldReturnNotFound()
        {
            var (user, plant) = await AddEntities(SetupDataToAddPlant);

            var id = Guid.NewGuid();

            var response = await HttpClient.GetAsync($"api/Plant/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var plantToBeFound = await GetEntity<PlantEntity>(p => p.Id == id);
            plantToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsAPlant_ShouldReturnNoContent()
        {
            var (user, plant) = await AddEntities(SetupDataToAddPlant);

            var id = plant.Id;

            var response = await HttpClient.DeleteAsync($"api/Plant/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var plantToBeFound = await GetEntity<PlantEntity>(p => p.Id == id);
            plantToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsNoPlant_ShouldReturnNotFound()
        {
            var id = Guid.NewGuid();

            var response = await HttpClient.DeleteAsync($"api/Plant/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task UpdatePlantData_WhenThereIsAValidIdAndValidation_ShouldReturnNoContent()
        {
            var (user, plant) = await AddEntities(SetupDataToAddPlant);

            var model = new PlantCreateModel
            {
                IdUser = user.Id,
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

            var plantToBeFound = await GetEntity<PlantEntity>(p => p.Id == id);
            plantToBeFound.Should().NotBeNull();
        }

        [Fact]
        public async Task UpdatePlantData_WhenThereIsAnInvalidId_ShouldReturnNotFound()
        {
            var (user, plant) = await AddEntities(SetupDataToAddPlant);

            var model = new PlantCreateModel
            {
                IdUser = user.Id,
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

            var plantToBeFound = await GetEntity<PlantEntity>(p => p.Id == id);
            plantToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task UpdatePlantData_WhenValidationFailed_ShouldReturnBadRequest()
        {
            var (user, plant) = await AddEntities(SetupDataToAddPlant);

            var model = new PlantCreateModel
            {
                IdUser = user.Id,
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

        private (UserEntity user, PlantEntity plant) SetupDataToAddPlant(MyDbContext dbContext)
        {
            var user = new UserEntity
            {
                Id = TestUserId,
                Username = "Castamere",
                PasswordHash = "Lanister",
                Email = "gold@gmail.com",
                ProfilePicture = ProfilePictures.Poza1
            };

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
            dbContext.Users.Add(user);
            dbContext.Plants.Add(plant);

            return (user, plant);
        }

        private (UserEntity user, PlantEntity plant1, PlantEntity plant2, PlantEntity plant3) SetupDataToAddPlants(MyDbContext dbContext)
        {
            var user = new UserEntity
            {
                Id = TestUserId,
                Username = "Castamere",
                PasswordHash = "Lanister",
                Email = "gold@gmail.com",
                ProfilePicture = ProfilePictures.Poza1
            };

            var plant1 = new PlantEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Name = "Ghiocel",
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
                Name = "Trandafir",
                SoilType = SoilType.Silt,
                PlantingDate = new DateOnly(2023, 2, 4),
                TempMax = 30,
                WaterFrequency = Water.TwiceAWeek,
                Location = PlantLocation.Outdoor,
                PlantType = PlantType.Succulent,
                Difficulty = Difficulty.Hard
            };

            var plant3 = new PlantEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Name = "Wildflower",
                SoilType = SoilType.Chalk,
                PlantingDate = new DateOnly(2024, 2, 4),
                TempMax = 30,
                WaterFrequency = Water.TwiceAWeek,
                Location = PlantLocation.Outdoor,
                PlantType = PlantType.Flower,
                Difficulty = Difficulty.Easy
            };
            dbContext.Users.Add(user);
            dbContext.Plants.Add(plant1);
            dbContext.Plants.Add(plant2);
            dbContext.Plants.Add(plant3);


            return (user, plant1,plant2,plant3);
        }
    }
}
