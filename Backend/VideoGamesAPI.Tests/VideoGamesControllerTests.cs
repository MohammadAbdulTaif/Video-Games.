using Microsoft.EntityFrameworkCore;
using VideoGamesAPI.Controllers;
using VideoGamesAPI.Data;
using VideoGamesAPI.Models;
using VideoGamesAPI.Repositories;
using VideoGamesAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace VideoGamesAPI.Tests;

public class VideoGamesControllerTests
{
    private VideoGamesContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<VideoGamesContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new VideoGamesContext(options);

        context.VideoGames.AddRange(
            new VideoGame
            {
                Id = 1,
                Title = "Test Game 1",
                Publisher = "Test Publisher 1",
                Developer = "Test Developer 1",
                Genre = "Action",
                Platform = "PC",
                ReleaseDate = new DateTime(2020, 1, 1),
                Rating = 8.5m
            },
            new VideoGame
            {
                Id = 2,
                Title = "Test Game 2",
                Publisher = "Test Publisher 2",
                Developer = "Test Developer 2",
                Genre = "RPG",
                Platform = "Console",
                ReleaseDate = new DateTime(2021, 6, 15),
                Rating = 9.0m
            }
        );
        context.SaveChanges();

        return context;
    }

    private VideoGamesController CreateController(VideoGamesContext context)
    {
        var repository = new VideoGameRepository(context);
        var serviceLogger = new Mock<ILogger<VideoGameService>>();
        var service = new VideoGameService(repository, serviceLogger.Object);
        var controllerLogger = new Mock<ILogger<VideoGamesController>>();
        return new VideoGamesController(service, controllerLogger.Object);
    }

    [Fact]
    public async Task GetVideoGames_ReturnsAllVideoGames()
    {
        using var context = GetInMemoryContext();
        var controller = CreateController(context);

        var result = await controller.GetVideoGames();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var videoGames = Assert.IsAssignableFrom<IEnumerable<VideoGame>>(okResult.Value);
        Assert.Equal(2, videoGames.Count());
    }

    [Fact]
    public async Task GetVideoGame_WithValidId_ReturnsVideoGame()
    {
        using var context = GetInMemoryContext();
        var controller = CreateController(context);

        var result = await controller.GetVideoGame(1);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var videoGame = Assert.IsType<VideoGame>(okResult.Value);
        Assert.Equal("Test Game 1", videoGame.Title);
        Assert.Equal(8.5m, videoGame.Rating);
    }

    [Fact]
    public async Task GetVideoGame_WithInvalidId_ThrowsNotFoundException()
    {
        using var context = GetInMemoryContext();
        var controller = CreateController(context);

        await Assert.ThrowsAsync<VideoGamesAPI.Exceptions.VideoGameNotFoundException>(
            async () => await controller.GetVideoGame(999));
    }

    [Fact]
    public async Task CreateVideoGame_AddsNewVideoGame()
    {
        using var context = GetInMemoryContext();
        var controller = CreateController(context);
        var newGame = new VideoGame
        {
            Title = "New Game",
            Publisher = "New Publisher",
            Developer = "New Developer",
            Genre = "Strategy",
            Platform = "PC",
            ReleaseDate = new DateTime(2023, 3, 1),
            Rating = 8.0m
        };

        var result = await controller.CreateVideoGame(newGame);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var returnedGame = Assert.IsType<VideoGame>(createdResult.Value);
        Assert.Equal("New Game", returnedGame.Title);
        Assert.Equal(3, context.VideoGames.Count());
    }

    [Fact]
    public async Task UpdateVideoGame_WithValidId_UpdatesVideoGame()
    {
        using var context = GetInMemoryContext();
        var controller = CreateController(context);

        context.ChangeTracker.Clear();

        var updatedGame = new VideoGame
        {
            Id = 1,
            Title = "Updated Game 1",
            Publisher = "Updated Publisher 1",
            Developer = "Updated Developer 1",
            Genre = "Adventure",
            Platform = "Multi-platform",
            ReleaseDate = new DateTime(2020, 1, 1),
            Rating = 9.5m
        };

        var result = await controller.UpdateVideoGame(1, updatedGame);

        Assert.IsType<NoContentResult>(result);
        var game = await context.VideoGames.FindAsync(1);
        Assert.Equal("Updated Game 1", game!.Title);
        Assert.Equal(9.5m, game.Rating);
    }

    [Fact]
    public async Task UpdateVideoGame_WithMismatchedId_ThrowsArgumentException()
    {
        using var context = GetInMemoryContext();
        var controller = CreateController(context);
        var updatedGame = new VideoGame
        {
            Id = 1,
            Title = "Updated Game",
            Publisher = "Publisher",
            Developer = "Developer",
            Genre = "Genre",
            Platform = "Platform",
            ReleaseDate = DateTime.Now,
            Rating = 8.0m
        };

        await Assert.ThrowsAsync<ArgumentException>(
            async () => await controller.UpdateVideoGame(999, updatedGame));
    }

    [Fact]
    public async Task DeleteVideoGame_WithValidId_RemovesVideoGame()
    {
        using var context = GetInMemoryContext();
        var controller = CreateController(context);

        var result = await controller.DeleteVideoGame(1);

        Assert.IsType<NoContentResult>(result);
        Assert.Equal(1, context.VideoGames.Count());
        Assert.Null(await context.VideoGames.FindAsync(1));
    }

    [Fact]
    public async Task DeleteVideoGame_WithInvalidId_ThrowsNotFoundException()
    {
        using var context = GetInMemoryContext();
        var controller = CreateController(context);

        await Assert.ThrowsAsync<VideoGamesAPI.Exceptions.VideoGameNotFoundException>(
            async () => await controller.DeleteVideoGame(999));
    }
}
