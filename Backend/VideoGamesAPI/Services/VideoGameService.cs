using Microsoft.EntityFrameworkCore;
using VideoGamesAPI.Exceptions;
using VideoGamesAPI.Models;
using VideoGamesAPI.Repositories;

namespace VideoGamesAPI.Services;

public class VideoGameService : IVideoGameService
{
    private readonly IVideoGameRepository _repository;
    private readonly ILogger<VideoGameService> _logger;

    public VideoGameService(IVideoGameRepository repository, ILogger<VideoGameService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IEnumerable<VideoGame>> GetAllVideoGamesAsync()
    {
        _logger.LogInformation("Retrieving all video games");
        var games = await _repository.GetAllAsync();
        _logger.LogInformation("Retrieved {Count} video games", games.Count());
        return games;
    }

    public async Task<VideoGame?> GetVideoGameByIdAsync(int id)
    {
        _logger.LogInformation("Retrieving video game with ID: {Id}", id);
        var game = await _repository.GetByIdAsync(id);
        
        if (game == null)
        {
            _logger.LogWarning("Video game not found with ID: {Id}", id);
            throw new VideoGameNotFoundException(id);
        }

        _logger.LogInformation("Retrieved video game: {Title} (ID: {Id})", game.Title, game.Id);
        return game;
    }

    public async Task<VideoGame> CreateVideoGameAsync(VideoGame videoGame)
    {
        _logger.LogInformation("Creating new video game: {Title}", videoGame.Title);
        
        var createdGame = await _repository.AddAsync(videoGame);
        await _repository.SaveChangesAsync();
        
        _logger.LogInformation("Video game created successfully: {Title} (ID: {Id})", createdGame.Title, createdGame.Id);
        return createdGame;
    }

    public async Task<bool> UpdateVideoGameAsync(int id, VideoGame videoGame)
    {
        _logger.LogInformation("Updating video game with ID: {Id}", id);

        if (id != videoGame.Id)
        {
            _logger.LogWarning("ID mismatch: URL ID {UrlId} does not match body ID {BodyId}", id, videoGame.Id);
            throw new ArgumentException("ID mismatch");
        }

        try
        {
            await _repository.UpdateAsync(videoGame);
            await _repository.SaveChangesAsync();
            
            _logger.LogInformation("Video game updated successfully: {Title} (ID: {Id})", videoGame.Title, videoGame.Id);
            return true;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            if (!await _repository.ExistsAsync(id))
            {
                _logger.LogWarning("Update failed: Video game not found with ID: {Id}", id);
                throw new VideoGameNotFoundException(id);
            }
            
            _logger.LogError(ex, "Concurrency error updating video game with ID: {Id}", id);
            throw;
        }
    }

    public async Task<bool> DeleteVideoGameAsync(int id)
    {
        _logger.LogInformation("Deleting video game with ID: {Id}", id);
        
        var videoGame = await _repository.GetByIdAsync(id);
        if (videoGame == null)
        {
            _logger.LogWarning("Delete failed: Video game not found with ID: {Id}", id);
            throw new VideoGameNotFoundException(id);
        }

        await _repository.DeleteAsync(videoGame);
        await _repository.SaveChangesAsync();
        
        _logger.LogInformation("Video game deleted successfully: {Title} (ID: {Id})", videoGame.Title, videoGame.Id);
        return true;
    }
}
