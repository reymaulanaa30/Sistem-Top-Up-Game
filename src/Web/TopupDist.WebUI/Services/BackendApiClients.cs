using System.Net.Http.Headers;
using System.Net.Http.Json;
using TopupDist.Common.Headers;
using TopupDist.Contracts.DTOs;

namespace TopupDist.WebUI.Services;

public sealed class AuthWebClient
{
    private readonly HttpClient _http;
    public AuthWebClient(HttpClient http) => _http = http;

    public async Task<(AuthResponse? Data, string? Error)> LoginAsync(LoginRequest request)
    {
        try
        {
            var resp = await _http.PostAsJsonAsync("/api/auth/login", request);
            if (!resp.IsSuccessStatusCode)
            {
                return (null, "Email atau password tidak valid.");
            }
            return (await resp.Content.ReadFromJsonAsync<AuthResponse>(), null);
        }
        catch (Exception)
        {
            return (null, "AuthService sedang tidak dapat dihubungi (pastikan port 5101 aktif).");
        }
    }

    public async Task<(AuthResponse? Data, string? Error)> RegisterAsync(RegisterRequest request)
    {
        try
        {
            var resp = await _http.PostAsJsonAsync("/api/auth/register", request);
            if (!resp.IsSuccessStatusCode)
            {
                var body = await resp.Content.ReadAsStringAsync();
                return (null, $"Registrasi gagal ({(int)resp.StatusCode}): {body}");
            }
            return (await resp.Content.ReadFromJsonAsync<AuthResponse>(), null);
        }
        catch (Exception)
        {
            return (null, "AuthService sedang tidak dapat dihubungi (pastikan port 5101 aktif).");
        }
    }
}

public sealed class CatalogWebClient
{
    private readonly HttpClient _http;
    public CatalogWebClient(HttpClient http) => _http = http;

    public async Task<(List<GameDto> Games, string? Error)> GetGamesAsync(string? search, string? category)
    {
        try
        {
            var query = $"/api/catalog/games?search={Uri.EscapeDataString(search ?? "")}&category={Uri.EscapeDataString(category ?? "")}";
            var games = await _http.GetFromJsonAsync<List<GameDto>>(query) ?? new();
            return (games, null);
        }
        catch (Exception)
        {
            return (new List<GameDto>(), "CatalogService belum aktif di port 5102. Jalankan Multiple Startup Projects di Visual Studio 2026.");
        }
    }

    public async Task<GameDetailDto?> GetGameBySlugAsync(string slug)
    {
        try
        {
            var resp = await _http.GetAsync($"/api/catalog/games/{Uri.EscapeDataString(slug)}");
            return resp.IsSuccessStatusCode ? await resp.Content.ReadFromJsonAsync<GameDetailDto>() : null;
        }
        catch
        {
            return null;
        }
    }
}

public sealed class OrderWebClient
{
    private readonly HttpClient _http;
    public OrderWebClient(HttpClient http) => _http = http;

    public async Task<(OrderResponse? Order, string? Error)> CreateOrderAsync(
        CreateOrderRequest request,
        string idempotencyKey,
        string? bearerToken)
    {
        try
        {
            using var msg = new HttpRequestMessage(HttpMethod.Post, "/api/orders");
            msg.Content = JsonContent.Create(request);
            msg.Headers.Add(CustomHeaders.IdempotencyKey, idempotencyKey);
            if (!string.IsNullOrWhiteSpace(bearerToken))
            {
                msg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
            }

            var resp = await _http.SendAsync(msg);
            if (!resp.IsSuccessStatusCode)
            {
                var err = await resp.Content.ReadAsStringAsync();
                return (null, $"Gagal membuat order ({(int)resp.StatusCode}): {err}");
            }

            return (await resp.Content.ReadFromJsonAsync<OrderResponse>(), null);
        }
        catch (Exception)
        {
            return (null, "OrderService sedang tidak dapat dihubungi (pastikan port 5103 aktif).");
        }
    }

    public async Task<OrderResponse?> GetOrderByNumberAsync(string orderNumber)
    {
        try
        {
            var resp = await _http.GetAsync($"/api/orders/{Uri.EscapeDataString(orderNumber)}");
            return resp.IsSuccessStatusCode ? await resp.Content.ReadFromJsonAsync<OrderResponse>() : null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<(List<OrderResponse> Orders, string? Error)> GetHistoryAsync(Guid? userId)
    {
        try
        {
            var url = userId.HasValue ? $"/api/orders/history?userId={userId}" : "/api/orders/history";
            var list = await _http.GetFromJsonAsync<List<OrderResponse>>(url) ?? new();
            return (list, null);
        }
        catch
        {
            return (new List<OrderResponse>(), "OrderService belum aktif di port 5103.");
        }
    }
}

