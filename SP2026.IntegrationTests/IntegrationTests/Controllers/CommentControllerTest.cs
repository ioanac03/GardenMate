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
    public class CommentControllerTest(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
    {
        private static readonly Guid TestUserId = Guid.Parse("12345678-1234-1234-1234-123456789012");
        [Fact]
        public async Task GetAll_ShouldReturnAllCommentsFromDatabase()
        {
            var (user, plant, image, tip, comment1,comment2,comment3) = await AddEntities(SetupDataToAddComments);

            var response = await HttpClient.GetAsync("/api/Comment");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var comments = await GetEntities<CommentEntity>();
            comments.Should().NotBeNull();
            comments.Should().Contain(comment => comment.Description == "Wow ce frumos");
            comments.Should().Contain(comment => comment.Description == "Super");
            comments.Should().Contain(comment => comment.Description == "Cum ai facut xyz?");
        }

        [Fact]
        public async Task GetById_WithValidId_ShouldReturnOK()
        {
            var (user, plant, image, tip, comment) = await AddEntities(SetupDataToAddComment);

            var response = await HttpClient.GetAsync($"api/Comment/{comment.Id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var commentToBeFound = await GetEntity<CommentEntity>(c => c.Id == comment.Id);
            commentToBeFound.Should().NotBeNull();
        }

        [Fact]
        public async Task GetById_WithInvalidId_ShouldReturnNotFound()
        {
            var (user, plant, image, tip, comment) = await AddEntities(SetupDataToAddComment);

            var id = Guid.NewGuid();

            var response = await HttpClient.GetAsync($"api/Comment/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var commentToBeFound = await GetEntity<CommentEntity>(c => c.Id == id);
            commentToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsAComment_ShouldReturnNoContent()
        {
            var (user, plant, image, tip, comment) = await AddEntities(SetupDataToAddComment);

            var id = comment.Id;

            var response = await HttpClient.DeleteAsync($"api/Comment/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var commentToBeFound = await GetEntity<CommentEntity>(c => c.Id == comment.Id);
            commentToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsNoComment_ShouldReturnNotFound()
        {
            var id = Guid.NewGuid();

            var response = await HttpClient.DeleteAsync($"api/Comment/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var comments = await GetEntities<CommentEntity>();
            comments.Should().NotBeNull();
        }

        [Fact]
        public async Task UpdateCommentData_WhenThereIsAValidIdAndValidation_ShouldReturnNoContent()
        {
            var (user, plant, image, tip, comment) = await AddEntities(SetupDataToAddComment);

            var id = comment.Id;

            var model = new CommentCreateModel
            {
                IdUser = user.Id,
                IdTip = tip.Id,
                Description = "Bun sfat",
                Date = new DateOnly(2026, 1, 3)
            };

            var response = await HttpClient.PutAsJsonAsync($"api/Comment/{id}", model);

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var commentToBeFound = await GetEntity<CommentEntity>(c => c.Id == comment.Id);
            commentToBeFound.Should().NotBeNull();
        }

        [Fact]
        public async Task UpdateCommentData_WhenThereIsAnInvalidId_ShouldReturnNotFound()
        {
            var (user, plant, image, tip, comment) = await AddEntities(SetupDataToAddComment);

            var model = new CommentCreateModel
            {
                IdUser = user.Id,
                IdTip = tip.Id,
                Description = "Bun sfat",
                Date = new DateOnly(2026, 1, 3)
            };

            var id = Guid.NewGuid();

            var response = await HttpClient.PutAsJsonAsync($"api/Comment/{id}", model);

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var commentToBeFound = await GetEntity<CommentEntity>(c => c.Id == id);
            commentToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task UpdateCommentData_WhenValidationFailed_ShouldReturnBadRequest()
        {
            var (user, plant, image, tip, comment) = await AddEntities(SetupDataToAddComment);

            var model = new CommentCreateModel
            {
                IdUser = user.Id,
                IdTip = tip.Id,
                Description = "",
                Date = new DateOnly(2027, 1, 3)
            };

            var id = comment.Id;

            var response = await HttpClient.PutAsJsonAsync($"api/Comment/{id}", model);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        }

        private (UserEntity user, PlantEntity plant, ImageEntity image, TipEntity tip, CommentEntity comment) SetupDataToAddComment(MyDbContext dbContext)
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

            var comment = new CommentEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Tip = tip,
                Description = "Wow ce frumos",
                Date = new DateOnly(2026, 1, 2)
            };

            dbContext.Users.Add(user);
            dbContext.Plants.Add(plant);
            dbContext.Images.Add(image);
            dbContext.Tips.Add(tip);
            dbContext.Comments.Add(comment);

            return (user, plant, image, tip, comment);
        }


        private (UserEntity user, PlantEntity plant, ImageEntity image, TipEntity tip, CommentEntity comment1, CommentEntity comment2, CommentEntity comment3) SetupDataToAddComments(MyDbContext dbContext)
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

            var comment1 = new CommentEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Tip = tip,
                Description = "Wow ce frumos",
                Date = new DateOnly(2026, 1, 3)
            };

            var comment2 = new CommentEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Tip = tip,
                Description = "Super",
                Date = new DateOnly(2026, 5, 2)
            };

            var comment3 = new CommentEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Tip = tip,
                Description = "Cum ai facut xyz?",
                Date = new DateOnly(2026, 4, 28)
            };

            dbContext.Users.Add(user);
            dbContext.Plants.Add(plant);
            dbContext.Images.Add(image);
            dbContext.Tips.Add(tip);
            dbContext.Comments.Add(comment1);
            dbContext.Comments.Add(comment2);
            dbContext.Comments.Add(comment3);

            return (user, plant, image, tip, comment1,comment2,comment3);
        }
    }
}
