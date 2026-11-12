using System.Security.Claims;
using AuthService.API.Data;
using AuthService.API.Models;
using AuthService.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TopupDist.Contracts.DTOs;
using TopupDist.Contracts.Enums;

namespace AuthService.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthDbContext _db;
    private readonly IPasswordHasher<AppUser> _passwordHasher;
    private readonly JwtTokenService _jwtTokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        AuthDbContext db,
        IPasswordHasher<AppUser> passwordHasher,
        JwtTokenService jwtTokenService,
        ILogger<AuthController> logger)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _logger = logger;
    }

    [HttpGet("health")]
    public IActionResult Health() => Ok(new { Service = "AuthService.API", Status = "Healthy", TimestampUtc = DateTime.UtcNow });

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var exists = await _db.Users.AnyAsync(u => u.Email == normalizedEmail, ct);
        if (exists)
        {
            return Conflict(new { message = "Email sudah terdaftar." });
        }

        var user = new AppUser
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            Role = UserRole.Customer,
            CreatedAtUtc = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Registered new user {Email} with Id {UserId}", user.Email, user.Id);

        var (token, expiresAt) = _jwtTokenService.GenerateToken(user);
        return CreatedAtAction(nameof(Me), new AuthResponse(user.Id, user.FullName, user.Email, user.Role.ToString(), token, expiresAt));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);
        if (user is null)
        {
            return Unauthorized(new { message = "Email atau password salah." });
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { message = "Email atau password salah." });
        }

        var (token, expiresAt) = _jwtTokenService.GenerateToken(user);
        _logger.LogInformation("User {Email} logged in successfully.", user.Email);

        return Ok(new AuthResponse(user.Id, user.FullName, user.Email, user.Role.ToString(), token, expiresAt));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserProfileDto>> Me(CancellationToken ct)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is null)
        {
            return NotFound();
        }

        return Ok(new UserProfileDto(user.Id, user.FullName, user.Email, user.Role.ToString(), user.CreatedAtUtc));
    }
}

