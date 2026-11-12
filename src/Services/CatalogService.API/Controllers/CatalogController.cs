using CatalogService.API.Data;
using CatalogService.API.Models;
using CatalogService.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TopupDist.Contracts.DTOs;
using TopupDist.Contracts.Enums;

namespace CatalogService.API.Controllers;

[ApiController]
[Route("api/catalog")]
public class CatalogController : ControllerBase
{
    private readonly CatalogDbContext _db;
    private readonly CatalogCacheService _cache;

    public CatalogController(CatalogDbContext db, CatalogCacheService cache)
    {
        _db = db;
        _cache = cache;
    }

    [HttpGet("health")]
    public IActionResult Health() => Ok(new { Service = "CatalogService.API", Status = "Healthy", TimestampUtc = DateTime.UtcNow });

    [HttpGet("games")]
    public async Task<ActionResult<List<GameDto>>> GetGames(
        [FromQuery] string? search,
        [FromQuery] string? category,
        CancellationToken ct)
    {
        var allGames = await _cache.GetOrCreateAsync("catalog:games:all", async () =>
        {
            return await _db.Games
                .AsNoTracking()
                .Where(g => g.IsActive)
                .OrderBy(g => g.Name)
                .Select(g => new GameDto(
                    g.Id,
                    g.Slug,
                    g.Name,
                    g.Category.ToString(),
                    g.Publisher,
                    g.Description,
                    g.IconUrl,
                    g.RequiresZoneId,
                    g.IsActive))
                .ToListAsync(ct);
        });

        IEnumerable<GameDto> query = allGames;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(g =>
                g.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                g.Publisher.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category) && Enum.TryParse<GameCategory>(category, true, out var parsedCat))
        {
            query = query.Where(g => g.Category.Equals(parsedCat.ToString(), StringComparison.OrdinalIgnoreCase));
        }

        return Ok(query.ToList());
    }

    [HttpGet("games/{slug}")]
    public async Task<ActionResult<GameDetailDto>> GetGameBySlug(string slug, CancellationToken ct)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();
        var game = await _cache.GetOrCreateAsync($"catalog:game:{normalizedSlug}", async () =>
        {
            var entity = await _db.Games
                .AsNoTracking()
                .Include(g => g.Products.Where(p => p.IsActive))
                .FirstOrDefaultAsync(g => g.Slug == normalizedSlug && g.IsActive, ct);

            if (entity is null) return null;

            return new GameDetailDto(
                entity.Id,
                entity.Slug,
                entity.Name,
                entity.Category.ToString(),
                entity.Publisher,
                entity.Description,
                entity.IconUrl,
                entity.RequiresZoneId,
                entity.Products
                    .OrderBy(p => p.Price)
                    .Select(p => new ProductDto(
                        p.Id,
                        p.GameId,
                        entity.Name,
                        entity.Category.ToString(),
                        p.Name,
                        p.ProviderCode,
                        p.Price,
                        p.IsActive))
                    .ToList());
        });

        return game is null ? NotFound(new { message = $"Game '{slug}' tidak ditemukan." }) : Ok(game);
    }

    [HttpGet("products/{id:guid}")]
    public async Task<ActionResult<ProductDto>> GetProductById(Guid id, CancellationToken ct)
    {
        var product = await _cache.GetOrCreateAsync($"catalog:product:{id}", async () =>
        {
            return await _db.Products
                .AsNoTracking()
                .Include(p => p.Game)
                .Where(p => p.Id == id && p.IsActive && p.Game != null && p.Game.IsActive)
                .Select(p => new ProductDto(
                    p.Id,
                    p.GameId,
                    p.Game!.Name,
                    p.Game.Category.ToString(),
                    p.Name,
                    p.ProviderCode,
                    p.Price,
                    p.IsActive))
                .FirstOrDefaultAsync(ct);
        });

        return product is null ? NotFound(new { message = "Produk tidak ditemukan atau nonaktif." }) : Ok(product);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("games")]
    public async Task<ActionResult<GameDto>> CreateGame([FromBody] CreateGameRequest request, CancellationToken ct)
    {
        var slug = request.Slug.Trim().ToLowerInvariant();
        if (await _db.Games.AnyAsync(g => g.Slug == slug, ct))
        {
            return Conflict(new { message = $"Slug '{slug}' sudah digunakan." });
        }

        var game = new Game
        {
            Slug = slug,
            Name = request.Name.Trim(),
            Category = request.Category,
            Publisher = request.Publisher.Trim(),
            Description = request.Description.Trim(),
            IconUrl = request.IconUrl.Trim(),
            RequiresZoneId = request.RequiresZoneId,
            IsActive = true
        };

        _db.Games.Add(game);
        await _db.SaveChangesAsync(ct);
        _cache.InvalidateAll();

        var dto = new GameDto(game.Id, game.Slug, game.Name, game.Category.ToString(), game.Publisher, game.Description, game.IconUrl, game.RequiresZoneId, game.IsActive);
        return CreatedAtAction(nameof(GetGameBySlug), new { slug = game.Slug }, dto);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("products")]
    public async Task<ActionResult<ProductDto>> CreateProduct([FromBody] CreateProductRequest request, CancellationToken ct)
    {
        var game = await _db.Games.FirstOrDefaultAsync(g => g.Id == request.GameId, ct);
        if (game is null)
        {
            return NotFound(new { message = "Game tidak ditemukan." });
        }

        var code = request.ProviderCode.Trim().ToUpperInvariant();
        if (await _db.Products.AnyAsync(p => p.ProviderCode == code, ct))
        {
            return Conflict(new { message = $"ProviderCode '{code}' sudah ada." });
        }

        var product = new Product
        {
            GameId = game.Id,
            Name = request.Name.Trim(),
            ProviderCode = code,
            Price = request.Price,
            IsActive = true
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync(ct);
        _cache.InvalidateAll();

        var dto = new ProductDto(product.Id, product.GameId, game.Name, game.Category.ToString(), product.Name, product.ProviderCode, product.Price, product.IsActive);
        return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, dto);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("products/{id:guid}")]
    public async Task<ActionResult<ProductDto>> UpdateProduct(Guid id, [FromBody] UpdateProductRequest request, CancellationToken ct)
    {
        var product = await _db.Products.Include(p => p.Game).FirstOrDefaultAsync(p => p.Id == id, ct);
        if (product is null)
        {
            return NotFound(new { message = "Produk tidak ditemukan." });
        }

        product.Name = request.Name.Trim();
        product.ProviderCode = request.ProviderCode.Trim().ToUpperInvariant();
        product.Price = request.Price;
        product.IsActive = request.IsActive;

        await _db.SaveChangesAsync(ct);
        _cache.InvalidateAll();

        return Ok(new ProductDto(product.Id, product.GameId, product.Game!.Name, product.Game.Category.ToString(), product.Name, product.ProviderCode, product.Price, product.IsActive));
    }
}

