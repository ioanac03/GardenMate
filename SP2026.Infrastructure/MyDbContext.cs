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
    public DbSet<RefreshHashTokenEntity> RefreshHashTokens { get; set; }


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
            Email = "tinysprout@gmail.com",
            PasswordHash = "Zz0ZC3WJZ2IdokPwbDUM5ovkJ2F03IhlYCOf6pI9Slo=", //the password is hash123
            Username = "TinySprout",
            ProfilePicture = ProfilePictures.Poza1
        });

        var plant1Id = Guid.Parse("a1b2c3d4-e5f6-47ae-a8b1-1234567890aa");
        var plant2Id = Guid.Parse("b1b2c3d4-e5f6-47ae-a8b1-1234567890bb");
        var plant3Id = Guid.Parse("c1b2c3d4-e5f6-47ae-a8b1-1234567890cc");
        var plant4Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var plant5Id = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var plant6Id = Guid.Parse("44444444-4444-4444-4444-444444444444");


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
            },
            new
            {
                Id = plant4Id,
                IdUser = userId,
                Name = "Zucchini",
                SoilType = SoilType.Clay,
                PlantType = PlantType.Vegetable,
                PlantingDate = new DateOnly(2026, 1, 1),
                TempMax = 25.0,
                WaterFrequency = Water.TwiceAWeek,
                Difficulty = Difficulty.Medium,
                Location = PlantLocation.Outdoor
            },
            new
            {
                Id = plant5Id,
                IdUser = userId,
                Name = "Cuccumber",
                SoilType = SoilType.Peat,
                PlantType = PlantType.Vegetable,
                PlantingDate = new DateOnly(2025, 5, 10),
                TempMax = 25.0,
                WaterFrequency = Water.TwiceAWeek,
                Difficulty = Difficulty.Easy,
                Location = PlantLocation.Outdoor
            },
            new
            {
                Id = plant6Id,
                IdUser = userId,
                Name = "Apple Tree",
                SoilType = SoilType.Peat,
                PlantType = PlantType.Tree,
                PlantingDate = new DateOnly(2026, 4, 10),
                TempMax = 25.0,
                WaterFrequency = Water.TwiceAWeek,
                Difficulty = Difficulty.Easy,
                Location = PlantLocation.Outdoor
            }
        );

        // Images (each image references a plant)
        var image1Id = Guid.Parse("33333333-3333-3333-3333-333333333331");
        var image2Id = Guid.Parse("33333333-3333-3333-3333-333333333332");
        var image3Id = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var image4Id = Guid.Parse("33333333-3333-3333-3333-333333333337");
        var image5Id = Guid.Parse("33333333-3333-3333-3333-333333333338");
        var image6Id = Guid.Parse("33333333-3333-3333-3333-333333333339");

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
            },
            new
            {
                Id = image4Id,
                IdUser = userId,
                IdPlant = plant4Id,
                FilePath = "/uploads/images/zucchini.jpeg",
                ContentType = "image/jpeg",
                FileName = "zucchini.jpeg",
                UploadedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = image5Id,
                IdUser = userId,
                IdPlant = plant5Id,
                FilePath = "/uploads/images/cuccumber.jpeg",
                ContentType = "image/jpeg",
                FileName = "cuccumber.jpeg",
                UploadedAt = new DateTime(2025, 5, 10, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = image6Id,
                IdUser = userId,
                IdPlant = plant6Id,
                FilePath = "/uploads/images/appletree2.jpeg",
                ContentType = "image/jpeg",
                FileName = "appletree2.jpeg",
                UploadedAt = new DateTime(2026, 7, 4, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        // Tips referencing plants and images
        var tip1Id = Guid.Parse("d1b2c3d4-e5f6-47ae-a8b1-1234567890dd");
        var tip2Id = Guid.Parse("d2b2c3d4-e5f6-47ae-a8b1-1234567890de");
        var tip3Id = Guid.Parse("d3b2c3d4-e5f6-47ae-a8b1-1234567890df");
        var tip4Id = Guid.Parse("d1b2c3d4-e5f6-47ae-a8b1-1234567890d1");
        var tip5Id = Guid.Parse("d2b2c3d4-e5f6-47ae-a8b1-1234567890d2");
        var tip6Id = Guid.Parse("d3b2c3d4-e5f6-47ae-a8b1-1234567890d3");
        builder.Entity<TipEntity>().HasData(
            new//ok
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
            new//ok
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
            new//ok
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
            },
            new
            {//ok
                Id = tip4Id,
                IdUser = userId,
                IdPlant = plant4Id,
                IdImage = image4Id,
                Title = "Fertilizing Zucchini",
                Category = CategoryType.Fertilizing,
                Date = new DateOnly(2026, 3, 22),
                Season = SeasonType.Summer,
                Instructions = "Fertilize zucchini regularly by side-dressing with a balanced organic vegetable fertilizer or compost every 3 to 4 weeks starting when flowers begin to appear, using a hand trowel to gently work the nutrients into the soil.",
                Tools = "-",
                BestTiming = "-",
                CommonMistakes = "Not watering deeply enough, you risk fertilizer burn"
            },
            new//ok
            {
                Id = tip5Id,
                IdUser = userId,
                IdPlant = plant5Id,
                IdImage = image5Id,
                Title = "How to love your cuccumber",
                Category = CategoryType.GeneralCare,
                Date = new DateOnly(2026, 3, 2),
                Season = SeasonType.Summer,
                Instructions = "Water cucumbers consistently with about one inch of water per week—ideally using a soaker hose in the early morning—and provide a sturdy trellis for vertical support. To ensure a bountiful harvest, start seeds indoors 3 to 4 weeks before the last spring frost or direct sow them outdoors once soil temperatures reliably reach 70°F (21°C).",
                Tools = "Soaker hose",
                BestTiming = "Morning",
                CommonMistakes = "Inconsistent Watering"
            },
            new
            {
                Id = tip6Id,
                IdUser = userId,
                IdPlant = plant6Id,
                IdImage = image6Id,
                Title = "Protect apple trees from pests",
                Category = CategoryType.PestControl,
                Date = new DateOnly(2026, 7, 14),
                Season = SeasonType.Spring,
                Instructions = "Protect apple trees from pests by applying dormant oil in the early spring before buds break to smother overwintering insects, and hang pheromone traps in the late spring to monitor and control codling moths.",
                Tools = "-",
                BestTiming = "Early spring",
                CommonMistakes = "-"
            }
        );

        // Seed data for user 2
        var userId2 = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

        builder.Entity<UserEntity>().HasData(new UserEntity
        {
            Id = userId2,
            Email = "daisylover@gmail.com",
            PasswordHash = "Zz0ZC3WJZ2IdokPwbDUM5ovkJ2F03IhlYCOf6pI9Slo=", //the password is hash123
            Username = "DaisyLover",
            ProfilePicture = ProfilePictures.Poza1
        });

        var plant1Id2 = Guid.Parse("a2b2c3d4-e5f6-47ae-a8b1-1234567890aa");
        var plant2Id2 = Guid.Parse("b2b2c3d4-e5f6-47ae-a8b1-1234567890bb");
        var plant3Id2 = Guid.Parse("c2b2c3d4-e5f6-47ae-a8b1-1234567890cc");
        var plant4Id2 = Guid.Parse("11111111-1111-1111-1111-111111111112");
        var plant5Id2 = Guid.Parse("22222222-2222-2222-2222-222222222223");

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
            },
            new
            {
                Id = plant4Id2,
                IdUser = userId2,
                Name = "Lily",
                SoilType = SoilType.Clay,
                PlantType = PlantType.Flower,
                PlantingDate = new DateOnly(2026, 6, 16),
                TempMax = 28.0,
                WaterFrequency = Water.FourTimesAWeek,
                Difficulty = Difficulty.Easy,
                Location = PlantLocation.Outdoor
            },
            new
            {
                Id = plant5Id2,
                IdUser = userId2,
                Name = "Cuccumber",
                SoilType = SoilType.Clay,
                PlantType = PlantType.Vegetable,
                PlantingDate = new DateOnly(2026, 5, 21),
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
        var image4Id2 = Guid.Parse("33333333-3333-3333-3333-333333333316");
        var image5Id2 = Guid.Parse("33333333-3333-3333-3333-333333333317");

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
            },
            new
            {
                Id = image4Id2,
                IdUser = userId2,
                IdPlant = plant4Id2,
                FilePath = "/uploads/images/lily.jpeg",
                ContentType = "image/jpeg",
                FileName = "lily.jpeg",
                UploadedAt = new DateTime(2026, 7, 26, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = image5Id2,
                IdUser = userId2,
                IdPlant = plant5Id2,
                FilePath = "/uploads/images/cuccumber2.jpeg",
                ContentType = "image/jpeg",
                FileName = "cuccumber2.jpeg",
                UploadedAt = new DateTime(2026, 7, 25, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        // Tips referencing plants and images
        var tip1Id2 = Guid.Parse("d4b2c3d4-e5f6-47ae-a8b1-1234567890dd");
        var tip2Id2 = Guid.Parse("d5b2c3d4-e5f6-47ae-a8b1-1234567890de");
        var tip3Id2 = Guid.Parse("d6b2c3d4-e5f6-47ae-a8b1-1234567890df");
        var tip4Id2 = Guid.Parse("d5b2c3d4-e5f6-47ae-a8b1-1234567891de");
        var tip5Id2 = Guid.Parse("d6b2c3d4-e5f6-47ae-a8b1-1234567891df");
        builder.Entity<TipEntity>().HasData(
            new//asta e ok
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
            new//ok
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
            new//ok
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
            },
            new//ok
            {
                Id = tip4Id2,
                IdUser = userId2,
                IdPlant = plant4Id2,
                IdImage = image4Id2,
                Title = "The best advice for watering lillies",
                Category = CategoryType.Fertilizing,
                Date = new DateOnly(2026, 2, 26),
                Season = SeasonType.Spring,
                Instructions = "Water lilies deeply once a week—allowing the top inch of soil to dry out between waterings—using a soaker hose or watering can with a long spout. To help retain moisture and suppress weeds around the root zone, apply a 2-to-3-inch layer of organic mulch using a garden towel.",
                Tools = "-",
                BestTiming = "Early morning",
                CommonMistakes = "-"
            },
            new//nu apare
            {
                Id = tip5Id2,
                IdUser = userId2,
                IdPlant = plant5Id2,
                IdImage = image5Id2,
                Title = "Advice for pest protection",
                Category = CategoryType.Pruning,
                Date = new DateOnly(2026, 7, 25),
                Season = SeasonType.Spring,
                Instructions = "To protect your cucumbers from pests, practice crop rotation and install row covers early, removing them only when flowers appear for pollination. Additionally, handpick visible insects and apply organic neem oil in the evening to safeguard beneficial pollinators.",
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