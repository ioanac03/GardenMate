using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using SP2026.Business.Models;
using SP2026.Infrastructure;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;

namespace SP2026.UnitTests.IntegrationTests.Controllers
{
    [Collection("IntegrationTests")]
    public class TipControllerTest(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
    {
        private static readonly Guid TestUserId = Guid.Parse("12345678-1234-1234-1234-123456789012");
        [Fact]
        public async Task GetAll_ShouldReturnAllTipsFromDatabase()
        {
            var (user, plant, image, tip1, tip2) = await AddEntities(SetupDataToAddTips);

            var response = await HttpClient.GetAsync("/api/Tip");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var tips = await GetEntities<TipEntity>();
            tips.Should().NotBeNull();
            tips.Should().NotBeEmpty();
            tips.Should().Contain(tips => tips.Title == "How to water your tomatoes");
            tips.Should().Contain(tips => tips.Title == "How to fight bugs");
        }

        [Fact]
        public async Task GetById_WithValidId_ShouldReturnOK()
        {
            var (user, plant, image, tip) = await AddEntities(SetupDataToAddTip);

            var id = tip.Id;

            var response = await HttpClient.GetAsync($"api/Tip/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var tipToBeFound = await GetEntity<TipEntity>(t => t.Id == id);
            tipToBeFound.Should().NotBeNull();
        }

        [Fact]
        public async Task GetById_WithInvalidId_ShouldReturnNotFound()
        {
            var (user, plant, image, tip) = await AddEntities(SetupDataToAddTip);

            var id = Guid.NewGuid();

            var response = await HttpClient.GetAsync($"api/Tip/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var tipToBeFound = await GetEntity<TipEntity>(t => t.Id == id);
            tipToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsATip_ShouldReturnNoContent()
        {
            var (user, plant, image, tip) = await AddEntities(SetupDataToAddTip);

            var id = tip.Id;

            var response = await HttpClient.DeleteAsync($"api/Tip/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var tipToBeFound = await GetEntity<TipEntity>(t => t.Id == id);
            tipToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsNoTip_ShouldReturnNotFound()
        {
            var id = Guid.NewGuid();

            var response = await HttpClient.DeleteAsync($"api/Tip/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task UpdateTipData_WhenThereIsAValidIdAndValidation_ShouldReturnNoContent()
        {
            var (user, plant, image, tip) = await AddEntities(SetupDataToAddTip);

            var id = tip.Id;

            var model = new TipCreateModel
            {
                IdUser = user.Id,
                IdImage = image.Id,
                IdPlant = plant.Id,
                Title = "What to do when raining",
                Category = CategoryType.GeneralCare,
                Date = new DateOnly(2026, 7, 4),
                Season = SeasonType.Autumn,
                Instructions = "Bring the plant indoors",
                Tools = "",
                BestTiming = "Morning",
                CommonMistakes = ""
            };

            var response = await HttpClient.PutAsJsonAsync($"api/Tip/{id}", model);

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var tipToBeFound = await GetEntity<TipEntity>(t => t.Id == id);
            tipToBeFound.Should().NotBeNull();
        }

        [Fact]
        public async Task UpdateTipData_WhenThereIsAnInvalidId_ShouldReturnNotFound()
        {
            var (user, plant, image, tip) = await AddEntities(SetupDataToAddTip);

            var model = new TipCreateModel
            {
                IdUser = user.Id,
                IdImage = image.Id,
                IdPlant = plant.Id,
                Title = "What to do when raining",
                Category = CategoryType.GeneralCare,
                Date = new DateOnly(2026, 7, 4),
                Season = SeasonType.Autumn,
                Instructions = "Bring the plant indoors",
                Tools = "",
                BestTiming = "Morning",
                CommonMistakes = ""
            };

            var id = Guid.NewGuid();

            var response = await HttpClient.PutAsJsonAsync($"api/Tip/{id}", model);

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var tipToBeFound = await GetEntity<TipEntity>(t => t.Id == id);
            tipToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task UpdateTipData_WhenValidationFailed_ShouldReturnBadRequest()
        {
            var (user, plant, image, tip) = await AddEntities(SetupDataToAddTip);

            var model = new TipCreateModel
            {
                IdUser = user.Id,
                IdImage = image.Id,
                IdPlant = plant.Id,
                Title = "",
                Category = CategoryType.GeneralCare,
                Date = new DateOnly(2027, 7, 4),
                Season = SeasonType.Autumn,
                Instructions = "Bring the plant indoors",
                Tools = "",
                BestTiming = "Morning",
                CommonMistakes = ""
            };

            var id = tip.Id;

            var response = await HttpClient.PutAsJsonAsync($"api/Tip/{id}", model);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        }

        private (UserEntity user, PlantEntity plant, ImageEntity image, TipEntity tip) SetupDataToAddTip(MyDbContext dbContext)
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

            var tip = new TipEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Image = image,
                Plant = plant,
                Title = "How to water your tomatoes",
                Category = CategoryType.Watering,
                Date = new DateOnly(2026, 7, 4),
                Season = SeasonType.Summer,
                Instructions = "Water daily",
                Tools = "Watering can",
                BestTiming = "Morning",
                CommonMistakes = "Overwatering"
            };

            dbContext.Users.Add(user);
            dbContext.Plants.Add(plant);
            dbContext.Images.Add(image);
            dbContext.Tips.Add(tip);

            return (user, plant, image, tip);
        }

        private (UserEntity user, PlantEntity plant, ImageEntity image, TipEntity tip1, TipEntity tip2) SetupDataToAddTips(MyDbContext dbContext)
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

            var tip1 = new TipEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Image = image,
                Plant = plant,
                Title = "How to water your tomatoes",
                Category = CategoryType.Watering,
                Date = new DateOnly(2026, 7, 4),
                Season = SeasonType.Summer,
                Instructions = "Water daily",
                Tools = "Watering can",
                BestTiming = "Morning",
                CommonMistakes = "Overwatering"
            };

            var tip2 = new TipEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Image = image,
                Plant = plant,
                Title = "How to fight bugs",
                Category = CategoryType.PestControl,
                Date = new DateOnly(2026, 7, 25),
                Season = SeasonType.Summer,
                Instructions = "Spray the plant",
                Tools = "Anti bug spray",
                BestTiming = "Morning",
                CommonMistakes = "Too much spray can cause the plant to die"
            };

            dbContext.Users.Add(user);
            dbContext.Plants.Add(plant);
            dbContext.Images.Add(image);
            dbContext.Tips.Add(tip1);
            dbContext.Tips.Add(tip2);

            return (user, plant, image, tip1, tip2);
        }
    }
}
