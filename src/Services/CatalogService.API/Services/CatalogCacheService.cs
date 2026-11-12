using Microsoft.Extensions.Caching.Memory;

namespace CatalogService.API.Services;

/// <summary>
/// Mengelola Cache-Aside untuk katalog produk menggunakan IMemoryCache dan tracking key untuk invalidasi.
/// </summary>
public sealed class CatalogCacheService
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<CatalogCacheService> _logger;
    private readonly HashSet<string> _trackedKeys = new();
    private readonly object _lock = new();

    public CatalogCacheService(IMemoryCache cache, ILogger<CatalogCacheService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan? ttl = null)
    {
        if (_cache.TryGetValue(key, out T? cached) && cached is not null)
        {
            _logger.LogInformation("Cache HIT for key {CacheKey}", key);
            return cached;
        }

        _logger.LogInformation("Cache MISS for key {CacheKey}. Fetching from database...", key);
        var value = await factory();

        if (value is not null)
        {
            _cache.Set(key, value, ttl ?? TimeSpan.FromMinutes(5));
            lock (_lock)
            {
                _trackedKeys.Add(key);
            }
        }

        return value;
    }

    public void InvalidateAll()
    {
        List<string> keys;
        lock (_lock)
        {
            keys = _trackedKeys.ToList();
            _trackedKeys.Clear();
        }

        foreach (var key in keys)
        {
            _cache.Remove(key);
        }

        _logger.LogInformation("Invalidated {Count} catalog cache entries.", keys.Count);
    }
}

