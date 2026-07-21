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
    public class CommentControllerTest(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
    {
        [Fact]
        public async Task GetAll_ShouldReturnAllCommentsFromDatabase()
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

            var idTip = tip.Id;

            var comment1 = new CommentEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Tip = tip,
                Description = "Wow ce frumos",
                Date = new DateOnly(2026, 1, 2)
            };

            var comment2 = new CommentEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Tip = tip,
                Description = "Nice plant",
                Date = new DateOnly(2026, 2, 2)
            };

            DbContext.Comments.Add(comment1);
            await DbContext.SaveChangesAsync();
            DbContext.Comments.Add(comment2);
            await DbContext.SaveChangesAsync();

            var response = await HttpClient.GetAsync("/api/Comment");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            DbContext.ChangeTracker.Clear(); // de vazut in viitor daca este alta abordate mai utila
            // linia de sus sterge din cache-ul EF Core si citeste direct din DB Fake

            var comments = await DbContext.Comments.ToListAsync();
            comments.Should().NotBeNull();
            comments.Should().Contain(comment => comment.Description == "Wow ce frumos");
            comments.Should().Contain(comment => comment.Description == "Nice plant");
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

            var idTip = tip.Id;

            var comment = new CommentEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Tip = tip,
                Description = "Wow ce frumos",
                Date = new DateOnly(2026, 1, 2)
            };

            DbContext.Comments.Add(comment);
            await DbContext.SaveChangesAsync();

            var id = comment.Id;

            var response = await HttpClient.GetAsync($"api/Comment/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var commentToBeFound = await DbContext.Comments.FindAsync(id);
            commentToBeFound.Should().NotBeNull();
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

            var idTip = tip.Id;

            var comment = new CommentEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Tip = tip,
                Description = "Wow ce frumos",
                Date = new DateOnly(2026, 1, 2)
            };

            DbContext.Comments.Add(comment);
            await DbContext.SaveChangesAsync();

            var id = Guid.NewGuid();

            var response = await HttpClient.GetAsync($"api/Comment/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var commentToBeFound = await DbContext.Comments.FindAsync(id);
            commentToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsAComment_ShouldReturnNoContent()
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

            var idTip = tip.Id;

            var comment = new CommentEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Tip = tip,
                Description = "Wow ce frumos",
                Date = new DateOnly(2026, 1, 2)
            };

            DbContext.Comments.Add(comment);
            await DbContext.SaveChangesAsync();

            var id = comment.Id;

            var response = await HttpClient.DeleteAsync($"api/Comment/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            DbContext.ChangeTracker.Clear(); // de vazut in viitor daca este alta abordate mai utila
            // linia de sus sterge din cache-ul EF Core si citeste direct din DB Fake

            var commentToBeFound = await DbContext.Comments.FindAsync(id);
            commentToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsNoComment_ShouldReturnNotFound()
        {

            var id = Guid.NewGuid();

            var response = await HttpClient.DeleteAsync($"api/Comment/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            DbContext.ChangeTracker.Clear(); // de vazut in viitor daca este alta abordate mai utila
            // linia de sus sterge din cache-ul EF Core si citeste direct din DB Fake
        }

        [Fact]
        public async Task UpdateCommentData_WhenThereIsAValidIdAndValidation_ShouldReturnNoContent()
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

            var idTip = tip.Id;

            var comment = new CommentEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Tip = tip,
                Description = "Wow ce frumos",
                Date = new DateOnly(2026, 1, 2)
            };

            DbContext.Comments.Add(comment);
            await DbContext.SaveChangesAsync();

            var id = comment.Id;

            var model = new CommentCreateModel
            {
                IdUser = idUser,
                IdTip = idTip,
                Description = "Bun sfat",
                Date = new DateOnly(2026, 1, 3)
            };

            var response = await HttpClient.PutAsJsonAsync($"api/Comment/{id}", model);

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var commentToBeFound = await DbContext.Comments.FindAsync(id);
            commentToBeFound.Should().NotBeNull();
        }

        [Fact]
        public async Task UpdateCommentData_WhenThereIsAnInvalidId_ShouldReturnNotFound()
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

            var idTip = tip.Id;

            var comment = new CommentEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Tip = tip,
                Description = "Wow ce frumos",
                Date = new DateOnly(2026, 1, 2)
            };

            DbContext.Comments.Add(comment);
            await DbContext.SaveChangesAsync();

            var model = new CommentCreateModel
            {
                IdUser = idUser,
                IdTip = idTip,
                Description = "Bun sfat",
                Date = new DateOnly(2026, 1, 3)
            };

            var id = Guid.NewGuid();

            var response = await HttpClient.PutAsJsonAsync($"api/Comment/{id}", model);

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var commentToBeFound = await DbContext.Comments.FindAsync(id);
            commentToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task UpdateCommentData_WhenValidationFailed_ShouldReturnBadRequest()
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

            var idTip = tip.Id;

            var comment = new CommentEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Tip = tip,
                Description = "Wow ce frumos",
                Date = new DateOnly(2026, 1, 2)
            };

            DbContext.Comments.Add(comment);
            await DbContext.SaveChangesAsync();

            var model = new CommentCreateModel
            {
                IdUser = idUser,
                IdTip = idTip,
                Description = "",
                Date = new DateOnly(2027, 1, 3)
            };

            var id = comment.Id;

            var response = await HttpClient.PutAsJsonAsync($"api/Comment/{id}", model);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        }
    }
}
