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
using Moq;
using Respawn;
using SP2026.Infrastructure;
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
                var testUserId = "12345678-1234-1234-1234-123456789012";

                var ticket = new AuthenticationTicket(
                    new ClaimsPrincipal(new ClaimsIdentity([
                        new Claim(ClaimTypes.NameIdentifier, testUserId),
                        new Claim(ClaimTypes.Role, "RequireAdminRole")
                    ], "Test")),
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
        }

        public new async Task DisposeAsync()
        {
            await _dbConnection.CloseAsync();
        }

    }
    [CollectionDefinition("IntegrationTests")]
    public class IntegrationTestCollection : ICollectionFixture<IntegrationTestFactory> { }
}
