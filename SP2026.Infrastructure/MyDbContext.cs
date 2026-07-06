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
    public DbSet<TipEntity> Tips { get; set; }
    public DbSet<ImageEntity> Images { get; set; }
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

        builder.Entity<TipEntity>().HasData(new TipEntity
        {
            Id = Guid.Parse("a1b2c3d4-e5f6-4789-a123-456789abcdef"),
            IdUser = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            IdImage = null,
            IdPlant = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Title = "How to water your tomatoes",
            Description = "This is a test tip about watering.",
            Category = TipEntity.CategoryType.Watering,
            Date = new DateOnly(2026, 7, 4)
        });

        builder.Entity<ImageEntity>().HasData(new ImageEntity
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            UserId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            FilePath = "/uploads/images/cactus1.jpg",
            ContentType = "image/jpeg",
            FileName = "cactus1.jpg",
            UploadedAt = new DateTime(2026, 7, 4, 0, 0, 0, DateTimeKind.Utc)
        });

        //for the image table, add the user id as a fk with one to many relations(one user can have more imgs and one img is owned by a user
        //modelBuilder.Entity<ImageEntity>()
        //    .HasOne(i => i.User)
        //    .WithMany(u => u.Images)
        //    .HasForeignKey(i => i.UserId);

        builder.Entity<PlantEntity>()
        .HasOne<UserEntity>()                 
        .WithMany(u => u.Plants)
        .HasForeignKey(p => p.IdUser);

        //tips relations
        builder.Entity<TipEntity>()
            .HasOne(t => t.User)
            .WithMany()
            .HasForeignKey(t => t.IdUser)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<TipEntity>()
            .HasOne(t => t.Image)
            .WithMany()
            .HasForeignKey(t => t.IdImage)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<TipEntity>()
            .HasOne(t => t.Plant)
            .WithMany()
            .HasForeignKey(t => t.IdPlant)
            .OnDelete(DeleteBehavior.Restrict);

    }


}