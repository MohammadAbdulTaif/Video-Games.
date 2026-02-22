using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using VideoGamesAPI.Exceptions;
using VideoGamesAPI.Models;
using VideoGamesAPI.Models.DTOs;
using VideoGamesAPI.Repositories;

namespace VideoGamesAPI.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository, 
        IConfiguration configuration,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto)
    {
        _logger.LogInformation("Registration attempt for username: {Username}", registerDto.Username);

        if (await _userRepository.UsernameExistsAsync(registerDto.Username))
        {
            _logger.LogWarning("Registration failed: Username {Username} already exists", registerDto.Username);
            throw new DuplicateUserException("Username already exists");
        }

        if (await _userRepository.EmailExistsAsync(registerDto.Email))
        {
            _logger.LogWarning("Registration failed: Email {Email} already exists", registerDto.Email);
            throw new DuplicateUserException("Email already exists");
        }

        var passwordHash = HashPassword(registerDto.Password);

        var user = new User
        {
            Username = registerDto.Username,
            Email = registerDto.Email,
            PasswordHash = passwordHash,
            FullName = registerDto.FullName,
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        _logger.LogInformation("User registered successfully: {Username} (ID: {UserId})", user.Username, user.Id);

        var token = GenerateJwtToken(user);

        return new AuthResponseDto
        {
            Token = token,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName
        };
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
    {
        _logger.LogInformation("Login attempt for: {Username}", loginDto.Username);

        var user = await _userRepository.GetByUsernameOrEmailAsync(loginDto.Username);

        if (user == null)
        {
            _logger.LogWarning("Login failed: User not found - {Username}", loginDto.Username);
            throw new UserNotFoundException(loginDto.Username);
        }

        if (!VerifyPassword(loginDto.Password, user.PasswordHash))
        {
            _logger.LogWarning("Login failed: Invalid password for user {Username}", loginDto.Username);
            throw new UnauthorizedAccessException("Invalid password");
        }

        _logger.LogInformation("User logged in successfully: {Username} (ID: {UserId})", user.Username, user.Id);

        var token = GenerateJwtToken(user);

        return new AuthResponseDto
        {
            Token = token,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName
        };
    }

    public string GenerateJwtToken(User user)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            _configuration["Jwt:Key"] ?? "YourSuperSecretKeyThatShouldBeAtLeast32CharactersLong!"
        ));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"] ?? "VideoGamesAPI",
            audience: _configuration["Jwt:Audience"] ?? "VideoGamesApp",
            claims: claims,
            expires: DateTime.Now.AddDays(7),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }

    private static bool VerifyPassword(string password, string hash)
    {
        var passwordHash = HashPassword(password);
        return passwordHash == hash;
    }
}
