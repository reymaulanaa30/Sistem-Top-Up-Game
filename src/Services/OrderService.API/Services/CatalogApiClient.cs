using System.Net.Http.Json;
using TopupDist.Common.Http;
using TopupDist.Contracts.DTOs;

namespace OrderService.API.Services;

/// <summary>
/// Mengambil detail dan harga asli produk dari CatalogService.API via REST HTTP dengan retry sederhana.
/// </summary>
public sealed class CatalogApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CatalogApiClient> _logger;

    public CatalogApiClient(HttpClient httpClient, ILogger<CatalogApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ProductDto?> GetProductByIdAsync(Guid productId, CancellationToken ct)
    {
        var response = await HttpRetryHelper.ExecuteWithRetryAsync(
            () => _httpClient.GetAsync($"/api/catalog/products/{productId}", ct),
            _logger,
            maxRetries: 3,
            cancellationToken: ct);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("CatalogService returned {StatusCode} for ProductId {ProductId}",
                (int)response.StatusCode, productId);
            return null;
        }

        return await response.Content.ReadFromJsonAsync<ProductDto>(cancellationToken: ct);
    }
}

