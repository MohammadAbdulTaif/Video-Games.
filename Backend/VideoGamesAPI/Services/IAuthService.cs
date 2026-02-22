using VideoGamesAPI.Models;
using VideoGamesAPI.Models.DTOs;

namespace VideoGamesAPI.Services;

public interface IAuthService
{
    Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto);
    Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
    string GenerateJwtToken(User user);
}
