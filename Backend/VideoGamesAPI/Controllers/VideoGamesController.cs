using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using VideoGamesAPI.Configuration;
using VideoGamesAPI.Models;
using VideoGamesAPI.Services;

namespace VideoGamesAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
[EnableRateLimiting(RateLimitingConfiguration.SlidingPolicy)]
public class VideoGamesController : ControllerBase
{
    private readonly IVideoGameService _videoGameService;
    private readonly ILogger<VideoGamesController> _logger;

    public VideoGamesController(IVideoGameService videoGameService, ILogger<VideoGamesController> logger)
    {
        _videoGameService = videoGameService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<VideoGame>>> GetVideoGames()
    {
        _logger.LogInformation("GetVideoGames endpoint called");
        var videoGames = await _videoGameService.GetAllVideoGamesAsync();
        return Ok(videoGames);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<VideoGame>> GetVideoGame(int id)
    {
        _logger.LogInformation("GetVideoGame endpoint called for ID: {Id}", id);
        var videoGame = await _videoGameService.GetVideoGameByIdAsync(id);
        return Ok(videoGame);
    }

    [Authorize]
    [HttpPut("{id}")]
    [EnableRateLimiting(RateLimitingConfiguration.FixedPolicy)]
    public async Task<IActionResult> UpdateVideoGame(int id, VideoGame videoGame)
    {
        _logger.LogInformation("UpdateVideoGame endpoint called for ID: {Id}", id);
        await _videoGameService.UpdateVideoGameAsync(id, videoGame);
        return NoContent();
    }

    [Authorize]
    [HttpPost]
    [EnableRateLimiting(RateLimitingConfiguration.FixedPolicy)]
    public async Task<ActionResult<VideoGame>> CreateVideoGame(VideoGame videoGame)
    {
        _logger.LogInformation("CreateVideoGame endpoint called for: {Title}", videoGame.Title);
        var createdGame = await _videoGameService.CreateVideoGameAsync(videoGame);
        return CreatedAtAction(nameof(GetVideoGame), new { id = createdGame.Id }, createdGame);
    }

    [Authorize]
    [HttpDelete("{id}")]
    [EnableRateLimiting(RateLimitingConfiguration.FixedPolicy)]
    public async Task<IActionResult> DeleteVideoGame(int id)
    {
        _logger.LogInformation("DeleteVideoGame endpoint called for ID: {Id}", id);
        await _videoGameService.DeleteVideoGameAsync(id);
        return NoContent();
    }
}
