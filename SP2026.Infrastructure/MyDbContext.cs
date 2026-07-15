using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure.Entities;
using System.Reflection.Emit;
using static SP2026.Infrastructure.Entities.TipEntity;

namespace SP2026.Infrastructure;

public class MyDbContext : DbContext
{
    public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
    {
    }

    public DbSet<UserEntity> Users { get; set; }
    public DbSet<CommentEntity> Comments { get; set; }
    public DbSet<TipEntity> Tips { get; set; }
    public DbSet<ImageEntity> Images { get; set; }
    public DbSet<PlantEntity> Plants { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<CommentEntity>().HasData(new CommentEntity
        {
            Id = Guid.Parse("cd99c6f3-e16f-47ae-a8b1-8756568b2d68"),
            IdTip = Guid.Parse("a1b2c3d4-e5f6-4789-a123-456789abcdef"),
            IdUser = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Date = new DateOnly(2026, 7, 3),
            Description = "This is a test comment."
        });

        builder.Entity<TipEntity>().HasData(new TipEntity
        {
            Id = Guid.Parse("a1b2c3d4-e5f6-4789-a123-456789abcdef"),
            IdUser = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            IdImage = null,
            IdPlant = Guid.Parse("a1b2c3d4-e5f6-47ae-a8b1-1234567890ab"),
            Title = "How to water your tomatoes",
            Category = TipEntity.CategoryType.Watering,
            Date = new DateOnly(2026, 7, 4),
            Season = SeasonType.Summer,
            Instructions = "Water daily",
            Tools = "Watering can",
            BestTiming = "Morning",
            CommonMistakes = "Overwatering"
        });

        builder.Entity<ImageEntity>().HasData(new ImageEntity
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            IdUser = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            IdPlant = Guid.Parse("a1b2c3d4-e5f6-47ae-a8b1-1234567890ab"),
            FilePath = "/uploads/images/cactus1.jpg",
            ContentType = "image/jpeg",
            FileName = "cactus1.jpg",
            UploadedAt = new DateTime(2026, 7, 4, 0, 0, 0, DateTimeKind.Utc)
        });

        // One user has many images, and one image belongs to one user
        builder.Entity<ImageEntity>()
            .HasOne<UserEntity>()
            .WithMany(u => u.Images)
            .HasForeignKey(i => i.IdUser);

        // One user has many plants, and one plant belongs to one user
        builder.Entity<PlantEntity>()
        .HasOne<UserEntity>()                 
        .WithMany(u => u.Plants)
        .HasForeignKey(p => p.IdUser);

        builder.Entity<TipEntity>()
            .HasOne<UserEntity>() 
            .WithMany(t => t.Tips)
            .HasForeignKey(t => t.IdUser)
            .OnDelete(DeleteBehavior.NoAction);

        //a plant references to a single plant, but a plant can be reffered to many tips
        //also, when creating a plant it does not need to be included in a tip from the start 
        builder.Entity<TipEntity>()
            .HasOne(t => t.Plant)
            .WithMany()
            .HasForeignKey(t => t.IdPlant)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<TipEntity>()
            .HasOne<ImageEntity>()
            .WithMany()
            .HasForeignKey(t => t.IdImage)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<ImageEntity>()
            .HasOne<PlantEntity>()
            .WithMany()
            .HasForeignKey(i => i.IdPlant)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<CommentEntity>()
            .HasOne<TipEntity>()
            .WithMany()
            .HasForeignKey(c => c.IdTip)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CommentEntity>()
            .HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(c => c.IdUser)
            .OnDelete(DeleteBehavior.NoAction);

    }


}