using VideoGamesAPI.Models;

namespace VideoGamesAPI.Repositories;

public interface IVideoGameRepository
{
    Task<IEnumerable<VideoGame>> GetAllAsync();
    Task<VideoGame?> GetByIdAsync(int id);
    Task<VideoGame> AddAsync(VideoGame videoGame);
    Task UpdateAsync(VideoGame videoGame);
    Task DeleteAsync(VideoGame videoGame);
    Task<bool> ExistsAsync(int id);
    Task SaveChangesAsync();
}
