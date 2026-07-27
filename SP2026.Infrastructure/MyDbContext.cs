using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Enums;
using System;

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

        // Seed data
        var userId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

        builder.Entity<UserEntity>().HasData(new UserEntity
        {
            Id = userId,
            Email = "seeduser@gmail.com",
            PasswordHash = "Zz0ZC3WJZ2IdokPwbDUM5ovkJ2F03IhlYCOf6pI9Slo=", //the password is hash123
            Username = "SeedUser",
            ProfilePicture = ProfilePictures.Poza1
        });

        var plant1Id = Guid.Parse("a1b2c3d4-e5f6-47ae-a8b1-1234567890aa");
        var plant2Id = Guid.Parse("b1b2c3d4-e5f6-47ae-a8b1-1234567890bb");
        var plant3Id = Guid.Parse("c1b2c3d4-e5f6-47ae-a8b1-1234567890cc");

        builder.Entity<PlantEntity>().HasData(
            new
            {
                Id = plant1Id,
                IdUser = userId,
                Name = "Aloe Vera",
                SoilType = SoilType.Loam,
                PlantType = PlantType.Succulent,
                PlantingDate = new DateOnly(2026, 7, 4),
                TempMax = 30.0,
                WaterFrequency = Water.TwiceAWeek,
                Difficulty = Difficulty.Easy,
                Location = PlantLocation.Indoor
            },
            new
            {
                Id = plant2Id,
                IdUser = userId,
                Name = "Tomato",
                SoilType = SoilType.Clay,
                PlantType = PlantType.Vegetable,
                PlantingDate = new DateOnly(2026, 6, 15),
                TempMax = 28.0,
                WaterFrequency = Water.FourTimesAWeek,
                Difficulty = Difficulty.Medium,
                Location = PlantLocation.Outdoor
            },
            new
            {
                Id = plant3Id,
                IdUser = userId,
                Name = "Rose",
                SoilType = SoilType.Loam,
                PlantType = PlantType.Flower,
                PlantingDate = new DateOnly(2026, 5, 10),
                TempMax = 25.0,
                WaterFrequency = Water.TwiceAWeek,
                Difficulty = Difficulty.Medium,
                Location = PlantLocation.Outdoor
            }
        );

        // Images (each image references a plant)
        var image1Id = Guid.Parse("33333333-3333-3333-3333-333333333331");
        var image2Id = Guid.Parse("33333333-3333-3333-3333-333333333332");
        var image3Id = Guid.Parse("33333333-3333-3333-3333-333333333333");

        builder.Entity<ImageEntity>().HasData(
            new
            {
                Id = image1Id,
                IdUser = userId,
                IdPlant = plant1Id,
                FilePath = "/uploads/images/aloe.jpg",
                ContentType = "image/jpeg",
                FileName = "aloe.jpg",
                UploadedAt = new DateTime(2026, 7, 4, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = image2Id,
                IdUser = userId,
                IdPlant = plant2Id,
                FilePath = "/uploads/images/tomato.jpg",
                ContentType = "image/jpeg",
                FileName = "tomato.jpg",
                UploadedAt = new DateTime(2026, 7, 4, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = image3Id,
                IdUser = userId,
                IdPlant = plant3Id,
                FilePath = "/uploads/images/rose.jpg",
                ContentType = "image/jpeg",
                FileName = "rose.jpg",
                UploadedAt = new DateTime(2026, 7, 4, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        // Tips referencing plants and images
        var tip1Id = Guid.Parse("d1b2c3d4-e5f6-47ae-a8b1-1234567890dd");
        var tip2Id = Guid.Parse("d2b2c3d4-e5f6-47ae-a8b1-1234567890de");
        var tip3Id = Guid.Parse("d3b2c3d4-e5f6-47ae-a8b1-1234567890df");

        builder.Entity<TipEntity>().HasData(
            new
            {
                Id = tip1Id,
                IdUser = userId,
                IdPlant = plant1Id,
                IdImage = image1Id,
                Title = "Watering Aloe",
                Category = CategoryType.Watering,
                Date = new DateOnly(2026, 7, 4),
                Season = SeasonType.Summer,
                Instructions = "Water sparingly once every two weeks.",
                Tools = "None",
                BestTiming = "Morning",
                CommonMistakes = "Overwatering"
            },
            new
            {
                Id = tip2Id,
                IdUser = userId,
                IdPlant = plant2Id,
                IdImage = image2Id,
                Title = "Tomato Care",
                Category = CategoryType.Fertilizing,
                Date = new DateOnly(2026, 7, 4),
                Season = SeasonType.Summer,
                Instructions = "Fertilize every 2 weeks.",
                Tools = "Fertilizer",
                BestTiming = "Evening",
                CommonMistakes = "Underfeeding"
            },
            new
            {
                Id = tip3Id,
                IdUser = userId,
                IdPlant = plant3Id,
                IdImage = image3Id,
                Title = "Pruning Roses",
                Category = CategoryType.Pruning,
                Date = new DateOnly(2026, 7, 4),
                Season = SeasonType.Spring,
                Instructions = "Prune in early spring to promote growth.",
                Tools = "Pruners",
                BestTiming = "Morning",
                CommonMistakes = "Cutting too much"
            }
        );

        // Seed data for user 2
        var userId2 = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

        builder.Entity<UserEntity>().HasData(new UserEntity
        {
            Id = userId2,
            Email = "gardenMateManager@gmail.com",
            PasswordHash = "Zz0ZC3WJZ2IdokPwbDUM5ovkJ2F03IhlYCOf6pI9Slo=", //the password is hash123
            Username = "Manager",
            ProfilePicture = ProfilePictures.Poza1
        });

        var plant1Id2 = Guid.Parse("a2b2c3d4-e5f6-47ae-a8b1-1234567890aa");
        var plant2Id2 = Guid.Parse("b2b2c3d4-e5f6-47ae-a8b1-1234567890bb");
        var plant3Id2 = Guid.Parse("c2b2c3d4-e5f6-47ae-a8b1-1234567890cc");

        builder.Entity<PlantEntity>().HasData(
            new
            {
                Id = plant1Id2,
                IdUser = userId2,
                Name = "Cactus",
                SoilType = SoilType.Loam,
                PlantType = PlantType.Succulent,
                PlantingDate = new DateOnly(2026, 7, 26),
                TempMax = 20.0,
                WaterFrequency = Water.TwiceAWeek,
                Difficulty = Difficulty.Easy,
                Location = PlantLocation.Indoor
            },
            new
            {
                Id = plant2Id2,
                IdUser = userId2,
                Name = "Hydrangea",
                SoilType = SoilType.Clay,
                PlantType = PlantType.Flower,
                PlantingDate = new DateOnly(2026, 6, 26),
                TempMax = 28.0,
                WaterFrequency = Water.FourTimesAWeek,
                Difficulty = Difficulty.Medium,
                Location = PlantLocation.Outdoor
            },
            new
            {
                Id = plant3Id2,
                IdUser = userId2,
                Name = "Peach Tree",
                SoilType = SoilType.Clay,
                PlantType = PlantType.Tree,
                PlantingDate = new DateOnly(2026, 5, 25),
                TempMax = 25.0,
                WaterFrequency = Water.TwiceAWeek,
                Difficulty = Difficulty.Medium,
                Location = PlantLocation.Outdoor
            }
        );

        // Images (each image references a plant)
        var image1Id2 = Guid.Parse("33333333-3333-3333-3333-333333333334");
        var image2Id2 = Guid.Parse("33333333-3333-3333-3333-333333333335");
        var image3Id2 = Guid.Parse("33333333-3333-3333-3333-333333333336");

        builder.Entity<ImageEntity>().HasData(
            new
            {
                Id = image1Id2,
                IdUser = userId2,
                IdPlant = plant1Id2,
                FilePath = "/uploads/images/cactus.jpg",
                ContentType = "image/jpeg",
                FileName = "cactus.jpg",
                UploadedAt = new DateTime(2026, 7, 26, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = image2Id2,
                IdUser = userId2,
                IdPlant = plant2Id2,
                FilePath = "/uploads/images/hydrangea.jpg",
                ContentType = "image/jpeg",
                FileName = "hydrangea.jpg",
                UploadedAt = new DateTime(2026, 7, 26, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = image3Id2,
                IdUser = userId2,
                IdPlant = plant3Id2,
                FilePath = "/uploads/images/peachtree.jpg",
                ContentType = "image/jpeg",
                FileName = "peachtree.jpg",
                UploadedAt = new DateTime(2026, 7, 25, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        // Tips referencing plants and images
        var tip1Id2 = Guid.Parse("d4b2c3d4-e5f6-47ae-a8b1-1234567890dd");
        var tip2Id2 = Guid.Parse("d5b2c3d4-e5f6-47ae-a8b1-1234567890de");
        var tip3Id2 = Guid.Parse("d6b2c3d4-e5f6-47ae-a8b1-1234567890df");

        builder.Entity<TipEntity>().HasData(
            new
            {
                Id = tip1Id2,
                IdUser = userId2,
                IdPlant = plant1Id2,
                IdImage = image1Id2,
                Title = "Watering Cactus",
                Category = CategoryType.Watering,
                Date = new DateOnly(2026, 7, 26),
                Season = SeasonType.Summer,
                Instructions = "I think i water it too much",
                Tools = "None",
                BestTiming = "Morning",
                CommonMistakes = "Overwatering"
            },
            new
            {
                Id = tip2Id2,
                IdUser = userId2,
                IdPlant = plant2Id2,
                IdImage = image2Id2,
                Title = "I discovered a good fertilizer for my hydrangea",
                Category = CategoryType.Fertilizing,
                Date = new DateOnly(2026, 7, 26),
                Season = SeasonType.Summer,
                Instructions = "Fertilize every 2 weeks.",
                Tools = "Fertilizer",
                BestTiming = "Evening",
                CommonMistakes = "Underfeeding"
            },
            new
            {
                Id = tip3Id2,
                IdUser = userId2,
                IdPlant = plant3Id2,
                IdImage = image3Id2,
                Title = "Peach Tree is easy to mantain",
                Category = CategoryType.Pruning,
                Date = new DateOnly(2026, 7, 25),
                Season = SeasonType.Spring,
                Instructions = "This tree only needs sun and watering",
                Tools = "water",
                BestTiming = "Morning",
                CommonMistakes = "Forget to water it"
            }
        );

        var userId3 = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");

        builder.Entity<UserEntity>().HasData(new UserEntity
        {
            Id = userId3,
            Email = "admin@gmail.com",
            PasswordHash = "Zz0ZC3WJZ2IdokPwbDUM5ovkJ2F03IhlYCOf6pI9Slo=", //the password is hash123
            Username = "admin",
            ProfilePicture = ProfilePictures.Poza4
        });
    }
}