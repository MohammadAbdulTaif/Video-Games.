using Microsoft.EntityFrameworkCore;
using VideoGamesAPI.Data;
using VideoGamesAPI.Models;

namespace VideoGamesAPI.Repositories;

public class VideoGameRepository : IVideoGameRepository
{
    private readonly VideoGamesContext _context;

    public VideoGameRepository(VideoGamesContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<VideoGame>> GetAllAsync()
    {
        return await _context.VideoGames.ToListAsync();
    }

    public async Task<VideoGame?> GetByIdAsync(int id)
    {
        return await _context.VideoGames.FindAsync(id);
    }

    public async Task<VideoGame> AddAsync(VideoGame videoGame)
    {
        _context.VideoGames.Add(videoGame);
        return videoGame;
    }

    public async Task UpdateAsync(VideoGame videoGame)
    {
        _context.Entry(videoGame).State = EntityState.Modified;
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(VideoGame videoGame)
    {
        _context.VideoGames.Remove(videoGame);
        await Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.VideoGames.AnyAsync(e => e.Id == id);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
