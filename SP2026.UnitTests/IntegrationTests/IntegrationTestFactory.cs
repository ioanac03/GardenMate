using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Moq;
using Respawn;
using SP2026.Infrastructure;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using System.Data.Common;
using System.Security.Claims;

namespace SP2026.UnitTests.IntegrationTests
{
    public class IntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        private DbConnection _dbConnection = null!;
        private Respawner _respawner = null!;

        // GardenMate_Test - numele bazei de date 'fake'
        public string ConnectionString { get; set; } = "Server=(localdb)\\MSSQLLocalDB;Database=GardenMate_Test;Trusted_Connection=True;TrustServerCertificate=True";


        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("https_port", "443");

            builder.ConfigureTestServices(services =>
            {
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<MyDbContext>));

                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<MyDbContext>(options =>
                {
                    options.UseSqlServer(ConnectionString);
                });

                var mockEvaluator = new Mock<IPolicyEvaluator>();

                var ticket = new AuthenticationTicket(
                    new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Role, "RequireAdminRole")], "Test")),
                    "TestScheme");

                mockEvaluator.Setup(x => x.AuthenticateAsync(It.IsAny<AuthorizationPolicy>(), It.IsAny<HttpContext>()))
                    .ReturnsAsync(AuthenticateResult.Success(ticket));
                mockEvaluator.Setup(x => x.AuthorizeAsync(It.IsAny<AuthorizationPolicy>(), It.IsAny<AuthenticateResult>(), It.IsAny<HttpContext>(), It.IsAny<object>()))
                    .ReturnsAsync(PolicyAuthorizationResult.Success());

                services.AddSingleton(mockEvaluator.Object);
            });
        }

        public async Task InitializeAsync()
        {
            var optionsBuilder = new DbContextOptionsBuilder<MyDbContext>();
            optionsBuilder.UseSqlServer(ConnectionString);

            await using (var context = new MyDbContext(optionsBuilder.Options))
            {
                await context.Database.EnsureCreatedAsync();
            }

            _dbConnection = new SqlConnection(ConnectionString);
            await _dbConnection.OpenAsync();

            _respawner = await Respawner.CreateAsync(_dbConnection, new RespawnerOptions
            {
                DbAdapter = DbAdapter.SqlServer,
                SchemasToInclude = ["dbo"]
            });
        }

        public async Task ResetDatabaseAsync()
        {
            await _respawner.ResetAsync(_dbConnection);

            // Daca introduc acest cod atunci pentru fiecare test voi avea aceste date fara sa le mai introduc eu in teste manual


            //using (var scope = Services.CreateScope())
            //{
            //    var dbContext = scope.ServiceProvider.GetRequiredService<MyDbContext>();

            //    if (!dbContext.Users.Any())
            //    {
            //        var seedUser = new UserEntity
            //        {
            //            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            //            Email = "test@test.com",
            //            PasswordHash = "hash123",
            //            Username = "Lynx"
            //        };
            //        dbContext.Users.Add(seedUser);

            //        var seedPlant = new PlantEntity
            //        {
            //            Id = Guid.Parse("a1b2c3d4-e5f6-47ae-a8b1-1234567890ab"),
            //            IdUser = seedUser.Id,
            //            Name = "Test Planta",
            //            SoilType = 0,
            //            PlantType = 0,
            //            PlantingDate = new DateOnly(2026, 7, 4),
            //            TempMax = 20.0,
            //            WaterFrequency = 0,
            //            Difficulty = 0,
            //            Location = 0
            //        };
            //        dbContext.Plants.Add(seedPlant);

            //        var seedTip = new TipEntity
            //        {
            //            Id = Guid.Parse("a1b2c3d4-e5f6-4789-a123-456789abcdef"),
            //            IdUser = seedUser.Id,
            //            IdPlant = seedPlant.Id,
            //            Title = "How to water your tomatoes",
            //            Category = CategoryType.Watering,
            //            Date = new DateOnly(2026, 7, 4),
            //            Season = SeasonType.Summer,
            //            Instructions = "Water daily",
            //            Tools = "Watering can",
            //            BestTiming = "Morning",
            //            CommonMistakes = "Overwatering"
            //        };
            //        dbContext.Tips.Add(seedTip);

            //        dbContext.Comments.Add(new CommentEntity
            //        {
            //            Id = Guid.Parse("cd99c6f3-e16f-47ae-a8b1-8756568b2d68"),
            //            IdTip = seedTip.Id,
            //            IdUser = seedUser.Id,
            //            Date = new DateOnly(2026, 7, 3),
            //            Description = "This is a test comment."
            //        });

            //        await dbContext.SaveChangesAsync();
            //    }
            //}
        }

        public new async Task DisposeAsync()
        {
            await _dbConnection.CloseAsync();
        }

    }
    [CollectionDefinition("IntegrationTests")]
    public class IntegrationTestCollection : ICollectionFixture<IntegrationTestFactory> { }
}
