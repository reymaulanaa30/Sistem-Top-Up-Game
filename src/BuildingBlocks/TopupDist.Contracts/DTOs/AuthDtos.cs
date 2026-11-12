using System.ComponentModel.DataAnnotations;

namespace TopupDist.Contracts.DTOs;

public record RegisterRequest(
    [Required, MaxLength(100)] string FullName,
    [Required, EmailAddress, MaxLength(150)] string Email,
    [Required, MinLength(6), MaxLength(100)] string Password
);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password
);

public record AuthResponse(
    Guid UserId,
    string FullName,
    string Email,
    string Role,
    string AccessToken,
    DateTime ExpiresAtUtc
);

public record UserProfileDto(
    Guid Id,
    string FullName,
    string Email,
    string Role,
    DateTime CreatedAtUtc
);

