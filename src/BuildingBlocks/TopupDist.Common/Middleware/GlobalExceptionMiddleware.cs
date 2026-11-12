using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TopupDist.Common.Headers;

namespace TopupDist.Common.Middleware;

/// <summary>
/// Menangani exception tak terduga secara seragam dalam format RFC 7807 ProblemDetails.
/// </summary>
public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var correlationId = context.Items[CustomHeaders.CorrelationId]?.ToString() ?? context.TraceIdentifier;
            _logger.LogError(ex, "Unhandled exception on {Method} {Path} [CorrelationId: {CorrelationId}]",
                context.Request.Method, context.Request.Path, correlationId);

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Internal Server Error",
                Detail = ex.Message,
                Instance = context.Request.Path
            };
            problem.Extensions["correlationId"] = correlationId;

            await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
        }
    }
}

