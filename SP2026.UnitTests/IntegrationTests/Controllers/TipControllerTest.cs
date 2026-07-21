using FluentAssertions;
using Microsoft.EntityFrameworkCore;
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
    public class TipControllerTest(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
    {
        [Fact]
        public async Task GetAll_ShouldReturnAllTipsFromDatabase()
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

            var idPlant = plant.Id;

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

            var idImage = image.Id;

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
                Category = CategoryType.Watering,
                Date = new DateOnly(2026, 7, 4),
                Season = SeasonType.Summer,
                Instructions = "Water daily",
                Tools = "Watering can",
                BestTiming = "Morning",
                CommonMistakes = "Overwatering"
            };

            DbContext.Tips.Add(tip1);
            await DbContext.SaveChangesAsync();
            DbContext.Tips.Add(tip2);
            await DbContext.SaveChangesAsync();

            var response = await HttpClient.GetAsync("/api/Tip");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            DbContext.ChangeTracker.Clear(); // de vazut in viitor daca este alta abordate mai utila
            // linia de sus sterge din cache-ul EF Core si citeste direct din DB Fake

            var tips = await DbContext.Tips.ToListAsync();
            tips.Should().NotBeNull();
            tips.Should().NotBeEmpty();
            tips.Should().Contain(tips => tips.Title == "How to water your tomatoes");
            tips.Should().Contain(tips => tips.Title == "How to fight bugs");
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

            var idPlant = plant.Id;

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

            var idImage = image.Id;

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

            DbContext.Tips.Add(tip);
            await DbContext.SaveChangesAsync();

            var id = tip.Id;

            var response = await HttpClient.GetAsync($"api/Tip/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var tipToBeFound = await DbContext.Tips.FindAsync(id);
            tipToBeFound.Should().NotBeNull();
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

            var idPlant = plant.Id;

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

            var idImage = image.Id;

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

            DbContext.Tips.Add(tip);
            await DbContext.SaveChangesAsync();

            var id = Guid.NewGuid();

            var response = await HttpClient.GetAsync($"api/Tip/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var tipToBeFound = await DbContext.Tips.FindAsync(id);
            tipToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsATip_ShouldReturnNoContent()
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

            var idPlant = plant.Id;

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

            var idImage = image.Id;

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

            DbContext.Tips.Add(tip);
            await DbContext.SaveChangesAsync();

            var id = tip.Id;

            var response = await HttpClient.DeleteAsync($"api/Tip/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            DbContext.ChangeTracker.Clear(); // de vazut in viitor daca este alta abordate mai utila
            // linia de sus sterge din cache-ul EF Core si citeste direct din DB Fake

            var tipToBeFound = await DbContext.Tips.FindAsync(id);
            tipToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsNoTip_ShouldReturnNotFound()
        {

            var id = Guid.NewGuid();

            var response = await HttpClient.DeleteAsync($"api/Tip/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            DbContext.ChangeTracker.Clear(); // de vazut in viitor daca este alta abordate mai utila
            // linia de sus sterge din cache-ul EF Core si citeste direct din DB Fake
        }

        [Fact]
        public async Task UpdateTipData_WhenThereIsAValidIdAndValidation_ShouldReturnNoContent()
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

            var idPlant = plant.Id;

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

            var idImage = image.Id;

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

            DbContext.Tips.Add(tip);
            await DbContext.SaveChangesAsync();

            var id = tip.Id;

            var model = new TipCreateModel
            {
                IdUser = idUser,
                IdImage = idImage,
                IdPlant = idPlant,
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

            var tipToBeFound = await DbContext.Tips.FindAsync(id);
            tipToBeFound.Should().NotBeNull();
        }

        [Fact]
        public async Task UpdateTipData_WhenThereIsAnInvalidId_ShouldReturnNotFound()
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

            var idPlant = plant.Id;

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

            var idImage = image.Id;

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

            DbContext.Tips.Add(tip);
            await DbContext.SaveChangesAsync();

            var model = new TipCreateModel
            {
                IdUser = idUser,
                IdImage = idImage,
                IdPlant = idPlant,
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

            var tipToBeFound = await DbContext.Tips.FindAsync(id);
            tipToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task UpdateTipData_WhenValidationFailed_ShouldReturnBadRequest()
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

            var idPlant = plant.Id;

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

            var idImage = image.Id;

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

            DbContext.Tips.Add(tip);
            await DbContext.SaveChangesAsync();

            var model = new TipCreateModel
            {
                IdUser = idUser,
                IdImage = idImage,
                IdPlant = idPlant,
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
    }
}
