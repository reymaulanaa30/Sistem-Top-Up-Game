using Microsoft.Extensions.Logging;

namespace TopupDist.Common.Http;

/// <summary>
/// Helper retry sederhana dengan exponential backoff untuk komunikasi HTTP antar-service.
/// </summary>
public static class HttpRetryHelper
{
    public static async Task<HttpResponseMessage> ExecuteWithRetryAsync(
        Func<Task<HttpResponseMessage>> action,
        ILogger logger,
        int maxRetries = 3,
        CancellationToken cancellationToken = default)
    {
        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                var response = await action();
                if ((int)response.StatusCode < 500 || attempt == maxRetries)
                {
                    return response;
                }

                logger.LogWarning("Upstream returned {StatusCode} on attempt {Attempt}/{MaxRetries}. Retrying...",
                    (int)response.StatusCode, attempt, maxRetries);
            }
            catch (HttpRequestException ex) when (attempt < maxRetries)
            {
                logger.LogWarning(ex, "HTTP request failed on attempt {Attempt}/{MaxRetries}. Retrying...",
                    attempt, maxRetries);
            }

            await Task.Delay(TimeSpan.FromMilliseconds(200 * Math.Pow(2, attempt - 1)), cancellationToken);
        }

        return await action();
    }
}

