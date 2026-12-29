using Microsoft.AspNetCore.Mvc;
using MiniFinTrack.Api.Models;
using MiniFinTrack.Api.Data;
using Microsoft.AspNetCore.Identity;
using MiniFinTrack.Api.Dtos;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace MiniFinTrack.Api.Controllers;


[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly FinTrackDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ILogger<AuthController> _logger; 
    private readonly IConfiguration _configuration;

    public AuthController(FinTrackDbContext context, IPasswordHasher<User> passwordHasher, ILogger<AuthController> logger,  IConfiguration configuration)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _logger = logger;
        _configuration = configuration;

    }
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        string email = dto.Email.Trim().ToLowerInvariant();
        bool taken = await _context.Users.AnyAsync(u => u.Email == email);
        if (taken)
        {
            return Problem(title: "Email is already registered.", statusCode: StatusCodes.Status409Conflict);
        }
        var user = new User {Email = email};
        user.PasswordHash = _passwordHasher.HashPassword(user,dto.Password);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        _logger.LogInformation("User {Id} was registered", user.Id);
        var response = new UserResponseDto {Id = user.Id, Email = user.Email};
        return StatusCode(StatusCodes.Status201Created,response);
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        string email = dto.Email.Trim().ToLowerInvariant();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if(user == null)
        {
            return Problem(title: "Invalid email or password.", statusCode: StatusCodes.Status401Unauthorized);
        }
        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if(result == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Failed login attempt for user {Id}", user.Id);
            return Problem(title: "Invalid email or password.", statusCode: StatusCodes.Status401Unauthorized);
        }
        List<Claim> claims = new List<Claim>
        {
             new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
             new Claim(JwtRegisteredClaimNames.Email, user.Email)
        };
        string? keyText = _configuration["Jwt:Key"];
        if (string.IsNullOrEmpty(keyText))
        {
            throw new InvalidOperationException("Jwt:Key is not configured.");
        }
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyText));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        int minutes = _configuration.GetValue<int>("Jwt:ExpiryMinutes");
        var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                Expires = DateTime.UtcNow.AddMinutes(minutes),
                SigningCredentials = credentials
            };
            string token = new JsonWebTokenHandler().CreateToken(descriptor);
            return Ok(new { token });
    }
}