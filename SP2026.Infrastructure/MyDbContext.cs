using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure.Entities;
using System.Reflection.Emit;

namespace SP2026.Infrastructure;

public class MyDbContext : DbContext
{
    public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
    {
    }

    public DbSet<UserEntity> Users { get; set; }
    public DbSet<CommentEntity> Comments { get; set; }
    public DbSet<PlantEntity> Plants { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<CommentEntity>().HasData(new CommentEntity
        {
            Id = Guid.Parse("cd99c6f3-e16f-47ae-a8b1-8756568b2d68"), 
            Date = new DateOnly(2026, 7, 3), 
            Description = "This is a test comment."
        });
        
    }

}