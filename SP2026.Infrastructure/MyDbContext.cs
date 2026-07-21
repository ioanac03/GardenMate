using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;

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

        // One user has many images, and one image belongs to one user
        builder.Entity<ImageEntity>()
            .HasOne(i => i.User)
            .WithMany(u => u.Images)
            .HasForeignKey("IdUser"); 
        // Sunt adaugate aici aceste linii de HasForeignKey pentru 
        // a fi sigur da EFCore va folosi aceleasi nume pentru FK

        builder.Entity<ImageEntity>()
            .HasOne(i => i.Plant)
            .WithMany()
            .HasForeignKey("IdPlant")
            .OnDelete(DeleteBehavior.NoAction);

        // One user has many plants, and one plant belongs to one user
        builder.Entity<PlantEntity>()
            .HasOne(p => p.User)
            .WithMany(u => u.Plants)
            .HasForeignKey("IdUser");

        builder.Entity<TipEntity>()
            .HasOne(t => t.User)
            .WithMany(u => u.Tips)
            .HasForeignKey("IdUser")
            .OnDelete(DeleteBehavior.NoAction);

        // A plant references to a single plant, but a plant can be reffered to many tips
        builder.Entity<TipEntity>()
            .HasOne(t => t.Plant)
            .WithMany()
            .HasForeignKey("IdPlant")
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<TipEntity>()
            .HasOne(t => t.Image)
            .WithMany()
            .HasForeignKey("IdImage")
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<CommentEntity>()
          .HasOne(c => c.Tip)
          .WithMany()
          .HasForeignKey("IdTip")
          .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CommentEntity>()
            .HasOne(c => c.User)          
            .WithMany()
            .HasForeignKey("IdUser")
            .OnDelete(DeleteBehavior.NoAction);

        // A user can have multiple refresh tokens over time
        builder.Entity<RefreshHashTokenEntity>()
            .HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(r => r.IdUser)
            .OnDelete(DeleteBehavior.Cascade);


        builder.Entity<UserEntity>().HasData(new UserEntity
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Email = "test@test.com",
            PasswordHash = "hash123",
            Username = "Lynx",
        });

        builder.Entity<PlantEntity>().HasData(new
        {
            Id = Guid.Parse("a1b2c3d4-e5f6-47ae-a8b1-1234567890ab"),
            IdUser = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Test Planta",
            SoilType = SoilType.Clay,
            PlantType = PlantType.Flower,
            PlantingDate = new DateOnly(2026, 7, 4),
            TempMax = 20.0,
            WaterFrequency = Water.TwiceAWeek,
            Difficulty = Difficulty.Easy,
            Location = PlantLocation.Outdoor
        });

        builder.Entity<ImageEntity>().HasData(new
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            IdUser = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            IdPlant = Guid.Parse("a1b2c3d4-e5f6-47ae-a8b1-1234567890ab"),
            FilePath = "/uploads/images/cactus1.jpg",
            ContentType = "image/jpeg",
            FileName = "cactus1.jpg",
            UploadedAt = new DateTime(2026, 7, 4, 0, 0, 0, DateTimeKind.Utc)
        });

        builder.Entity<TipEntity>().HasData(new
        {
            Id = Guid.Parse("a1b2c3d4-e5f6-4789-a123-456789abcdef"),
            IdUser = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            IdImage = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            IdPlant = Guid.Parse("a1b2c3d4-e5f6-47ae-a8b1-1234567890ab"),
            Title = "How to water your tomatoes",
            Category = CategoryType.Watering,
            Date = new DateOnly(2026, 7, 4),
            Season = SeasonType.Summer,
            Instructions = "Water daily",
            Tools = "Watering can",
            BestTiming = "Morning",
            CommonMistakes = "Overwatering"
        });

        builder.Entity<CommentEntity>().HasData(new
        {
            Id = Guid.Parse("cd99c6f3-e16f-47ae-a8b1-8756568b2d68"),
            IdTip = Guid.Parse("a1b2c3d4-e5f6-4789-a123-456789abcdef"),
            IdUser = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Date = new DateOnly(2026, 7, 3),
            Description = "This is a test comment."
        });
    }
}