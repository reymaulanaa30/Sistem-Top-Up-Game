using System.ComponentModel.DataAnnotations;
using TopupDist.Contracts.Enums;

namespace CatalogService.API.Models;

public class Game
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, MaxLength(100)]
    public string Slug { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    public GameCategory Category { get; set; } = GameCategory.Topup;

    [MaxLength(100)]
    public string Publisher { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(300)]
    public string IconUrl { get; set; } = string.Empty;

    public bool RequiresZoneId { get; set; }

    public bool IsActive { get; set; } = true;

    public List<Product> Products { get; set; } = new();
}

