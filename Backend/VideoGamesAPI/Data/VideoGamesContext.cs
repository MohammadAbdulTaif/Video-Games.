using Microsoft.EntityFrameworkCore;
using VideoGamesAPI.Models;

namespace VideoGamesAPI.Data;

public class VideoGamesContext : DbContext
{
    public VideoGamesContext(DbContextOptions<VideoGamesContext> options)
        : base(options)
    {
    }

    public DbSet<VideoGame> VideoGames { get; set; } = null!;

    public DbSet<User> Users { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<VideoGame>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Publisher).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Developer).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Genre).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Platform).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Rating).HasPrecision(3, 1);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<VideoGame>().HasData(
            new VideoGame
            {
                Id = 1,
                Title = "The Legend of Zelda: Breath of the Wild",
                Publisher = "Nintendo",
                Developer = "Nintendo EPD",
                Genre = "Action-Adventure",
                Platform = "Nintendo Switch",
                ReleaseDate = new DateTime(2017, 3, 3),
                Rating = 9.7m
            },
            new VideoGame
            {
                Id = 2,
                Title = "God of War",
                Publisher = "Sony Interactive Entertainment",
                Developer = "Santa Monica Studio",
                Genre = "Action-Adventure",
                Platform = "PlayStation 4, PC",
                ReleaseDate = new DateTime(2018, 4, 20),
                Rating = 9.5m
            },
            new VideoGame
            {
                Id = 3,
                Title = "Elden Ring",
                Publisher = "Bandai Namco",
                Developer = "FromSoftware",
                Genre = "Action RPG",
                Platform = "PC, Xbox, PlayStation",
                ReleaseDate = new DateTime(2022, 2, 25),
                Rating = 9.6m
            },
            new VideoGame
            {
                Id = 4,
                Title = "Minecraft",
                Publisher = "Mojang Studios",
                Developer = "Mojang Studios",
                Genre = "Sandbox",
                Platform = "Multi-platform",
                ReleaseDate = new DateTime(2011, 11, 18),
                Rating = 9.0m
            },
            new VideoGame
            {
                Id = 5,
                Title = "The Witcher 3: Wild Hunt",
                Publisher = "CD Projekt",
                Developer = "CD Projekt Red",
                Genre = "Action RPG",
                Platform = "PC, Xbox, PlayStation, Switch",
                ReleaseDate = new DateTime(2015, 5, 19),
                Rating = 9.8m
            }
        );
    }
}
