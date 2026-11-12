using System.ComponentModel.DataAnnotations;
using TopupDist.Contracts.Enums;

namespace TopupDist.Contracts.DTOs;

public record GameDto(
    Guid Id,
    string Slug,
    string Name,
    string Category,
    string Publisher,
    string Description,
    string IconUrl,
    bool RequiresZoneId,
    bool IsActive
);

public record ProductDto(
    Guid Id,
    Guid GameId,
    string GameName,
    string GameCategory,
    string Name,
    string ProviderCode,
    decimal Price,
    bool IsActive
);

public record GameDetailDto(
    Guid Id,
    string Slug,
    string Name,
    string Category,
    string Publisher,
    string Description,
    string IconUrl,
    bool RequiresZoneId,
    List<ProductDto> Products
);

public record CreateGameRequest(
    [Required, MaxLength(100)] string Slug,
    [Required, MaxLength(150)] string Name,
    GameCategory Category,
    [MaxLength(100)] string Publisher,
    [MaxLength(500)] string Description,
    [MaxLength(300)] string IconUrl,
    bool RequiresZoneId
);

public record CreateProductRequest(
    Guid GameId,
    [Required, MaxLength(150)] string Name,
    [Required, MaxLength(60)] string ProviderCode,
    [Range(1000, 100000000)] decimal Price
);

public record UpdateProductRequest(
    [Required, MaxLength(150)] string Name,
    [Required, MaxLength(60)] string ProviderCode,
    [Range(1000, 100000000)] decimal Price,
    bool IsActive
);

