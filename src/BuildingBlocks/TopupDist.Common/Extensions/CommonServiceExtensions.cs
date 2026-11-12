using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using TopupDist.Common.Http;
using TopupDist.Common.Middleware;

namespace TopupDist.Common.Extensions;

public static class CommonServiceExtensions
{
    public static IServiceCollection AddTopupCommon(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddTransient<CorrelationIdDelegatingHandler>();
        return services;
    }

    public static IApplicationBuilder UseTopupCommonMiddlewares(this IApplicationBuilder app)
    {
        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseMiddleware<GlobalExceptionMiddleware>();
        return app;
    }
}

