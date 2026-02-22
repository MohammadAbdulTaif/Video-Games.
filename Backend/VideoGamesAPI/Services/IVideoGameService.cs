using VideoGamesAPI.Models;

namespace VideoGamesAPI.Services;

public interface IVideoGameService
{
    Task<IEnumerable<VideoGame>> GetAllVideoGamesAsync();
    Task<VideoGame?> GetVideoGameByIdAsync(int id);
    Task<VideoGame> CreateVideoGameAsync(VideoGame videoGame);
    Task<bool> UpdateVideoGameAsync(int id, VideoGame videoGame);
    Task<bool> DeleteVideoGameAsync(int id);
}
