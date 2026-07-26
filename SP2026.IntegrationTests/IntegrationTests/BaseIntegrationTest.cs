using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SP2026.Infrastructure;
using System.Linq.Expressions;

namespace SP2026.UnitTests.IntegrationTests
{
    public abstract class BaseIntegrationTest : IAsyncLifetime
    {
        protected readonly IntegrationTestFactory Factory;
        protected readonly HttpClient HttpClient;
        protected readonly IServiceScope Scope;
        protected readonly MyDbContext DbContext;

        protected BaseIntegrationTest(IntegrationTestFactory factory)
        {
            Factory = factory;
            HttpClient = factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost")
            });
            Scope = factory.Services.CreateScope();
            DbContext = Scope.ServiceProvider.GetRequiredService<MyDbContext>();
        }

        public async Task InitializeAsync()
        {
            await DbContext.Database.EnsureCreatedAsync();
        }

        public async Task DisposeAsync()
        {
            await Factory.ResetDatabaseAsync();
            Scope.Dispose();
        }

        // Adaugare date prin alt DbContext, pentru a avea 3 instante
        protected async Task<T> AddEntities<T>(Func<MyDbContext,T> addEntitiesAction)
        {
            var dbContext = Scope.ServiceProvider.GetRequiredService<MyDbContext>();
            var result = addEntitiesAction(dbContext);
            await DbContext.SaveChangesAsync();
            return result;
        }

        // Toate entitatile 
        protected async Task<List<TEntity>> GetEntities<TEntity>() where TEntity : class
        {
            var dbContext = Scope.ServiceProvider.GetRequiredService<MyDbContext>();
            var entities = await dbContext.Set<TEntity>().ToListAsync();
            return entities;
        }

        // Gaseste primul rand din Db sau null
        protected async Task<TEntity> GetEntity<TEntity>() where TEntity : class
        {
            var dbContext = Scope.ServiceProvider.GetRequiredService<MyDbContext>();
            var entity = await dbContext.Set<TEntity>().FirstOrDefaultAsync();
            return entity;
        }

        // Cauti cu Id
        protected async Task<TEntity?> GetEntity<TEntity>(Expression<Func<TEntity, bool>> predicate) where TEntity : class
        {
            var dbContext = Scope.ServiceProvider.GetRequiredService<MyDbContext>();
            return await dbContext.Set<TEntity>().FirstOrDefaultAsync(predicate);
        }
    }
}
