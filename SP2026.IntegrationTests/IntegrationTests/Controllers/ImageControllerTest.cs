using FluentAssertions;
using SP2026.Infrastructure;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using System.Net;

namespace SP2026.UnitTests.IntegrationTests.Controllers
{
    [Collection("IntegrationTests")]
    public class ImageControllerTest(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
    {
        private static readonly Guid TestUserId = Guid.Parse("12345678-1234-1234-1234-123456789012");
        [Fact]
        public async Task GetAll_ShouldReturnAllImagesFromDatabase()
        {
            var (user, plant, image1, image2) = await AddEntities(SetupDataToAddImages);

            var response = await HttpClient.GetAsync("/api/Image");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await GetEntities<ImageEntity>();
            result.Should().NotBeNull();
            result.Should().NotBeEmpty();
            result.Should().Contain(u => u.FileName == "cactus1.jpg");
            result.Should().Contain(u => u.FileName == "tomato.jpg");
        }

        [Fact]
        public async Task GetById_WithValidId_ShouldReturnOK()
        {
            var (user, plant, image) = await AddEntities(SetupDataToAddImage);

            var id = image.Id;

            var response = await HttpClient.GetAsync($"api/Image/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var imageToBeFound = await GetEntity<ImageEntity>(i => i.Id == id);
            imageToBeFound.Should().NotBeNull();
        }

        [Fact]
        public async Task GetById_WithInvalidId_ShouldReturnNotFound()
        {
            var (user, plant, image) = await AddEntities(SetupDataToAddImage);

            var id = Guid.NewGuid();

            var response = await HttpClient.GetAsync($"api/Image/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var imageToBeFound = await GetEntity<ImageEntity>(i => i.Id == id);
            imageToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsAImage_ShouldReturnNoContent()
        {
            var (user, plant, image) = await AddEntities(SetupDataToAddImage);

            var id = image.Id;

            var response = await HttpClient.DeleteAsync($"api/Image/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var imageToBeFound = await GetEntity<ImageEntity>(i => i.Id == id);
            imageToBeFound.Should().BeNull();
        }

        [Fact]
        public async Task Delete_WhenThereIsNoImage_ShouldReturnNotFound()
        {
            var id = Guid.NewGuid();

            var response = await HttpClient.DeleteAsync($"api/Image/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        private (UserEntity user, PlantEntity plant, ImageEntity image) SetupDataToAddImage(MyDbContext dbContext)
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
                Name = "Ghiocel",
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

            dbContext.Users.Add(user);
            dbContext.Plants.Add(plant);
            dbContext.Images.Add(image);

            return (user, plant, image);
        }

        private (UserEntity user, PlantEntity plant, ImageEntity image1, ImageEntity image2) SetupDataToAddImages(MyDbContext dbContext)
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
                Name = "Ghiocel",
                SoilType = 0,
                PlantingDate = new DateOnly(2022, 2, 4),
                TempMax = 30,
                WaterFrequency = 0,
                Location = 0,
                PlantType = 0,
                Difficulty = 0
            };

            var image1 = new ImageEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Plant = plant,
                FilePath = "/uploads/images/cactus1.jpg",
                ContentType = "image/jpeg",
                FileName = "cactus1.jpg",
                UploadedAt = new DateTime(2026, 7, 4, 0, 0, 0, DateTimeKind.Utc)
            };

            var image2 = new ImageEntity
            {
                Id = Guid.NewGuid(),
                User = user,
                Plant = plant,
                FilePath = "/uploads/images/tomato.jpg",
                ContentType = "image/jpg",
                FileName = "tomato.jpg",
                UploadedAt = new DateTime(2026, 8, 25, 0, 0, 0, DateTimeKind.Utc)
            };

            dbContext.Users.Add(user);
            dbContext.Plants.Add(plant);
            dbContext.Images.Add(image1);
            dbContext.Images.Add(image2);

            return (user, plant, image1, image2);
        }
    }
}
