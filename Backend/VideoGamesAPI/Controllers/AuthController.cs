using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using VideoGamesAPI.Configuration;
using VideoGamesAPI.Models.DTOs;
using VideoGamesAPI.Services;

namespace VideoGamesAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
[EnableRateLimiting(RateLimitingConfiguration.AuthApiPolicy)]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto registerDto)
    {
        _logger.LogInformation("Register endpoint called for username: {Username}", registerDto.Username);
        var result = await _authService.RegisterAsync(registerDto);
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto loginDto)
    {
        _logger.LogInformation("Login endpoint called for: {Username}", loginDto.Username);
        var result = await _authService.LoginAsync(loginDto);
        return Ok(result);
    }
}
