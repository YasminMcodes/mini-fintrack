using Microsoft.AspNetCore.Mvc;
using MiniFinTrack.Api.Models;
using MiniFinTrack.Api.Data;
using Microsoft.AspNetCore.Identity;
using MiniFinTrack.Api.Dtos;
using Microsoft.EntityFrameworkCore;
namespace MiniFinTrack.Api.Controllers;


[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly FinTrackDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ILogger<AuthController> _logger; 

    public AuthController(FinTrackDbContext context, IPasswordHasher<User> passwordHasher, ILogger<AuthController> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _logger = logger;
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
}