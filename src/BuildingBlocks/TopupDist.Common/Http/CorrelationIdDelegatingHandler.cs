using Microsoft.AspNetCore.Http;
using TopupDist.Common.Headers;

namespace TopupDist.Common.Http;

/// <summary>
/// Meneruskan header X-Correlation-Id secara otomatis saat service memanggil service lain via HttpClient.
/// </summary>
public sealed class CorrelationIdDelegatingHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CorrelationIdDelegatingHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var correlationId = _httpContextAccessor.HttpContext?.Items[CustomHeaders.CorrelationId]?.ToString()
            ?? _httpContextAccessor.HttpContext?.TraceIdentifier;

        if (!string.IsNullOrWhiteSpace(correlationId) && !request.Headers.Contains(CustomHeaders.CorrelationId))
        {
            request.Headers.Add(CustomHeaders.CorrelationId, correlationId);
        }

        return base.SendAsync(request, cancellationToken);
    }
}

