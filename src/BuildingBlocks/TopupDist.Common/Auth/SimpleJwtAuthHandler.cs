using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace TopupDist.Common.Auth;

public static class SimpleJwtDefaults
{
    public const string AuthenticationScheme = "Bearer";
}

/// <summary>
/// Handler autentikasi JWT ringan menggunakan System.IdentityModel.Tokens.Jwt agar kompatibel di semua microservice.
/// </summary>
public sealed class SimpleJwtAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly JwtSettings _jwtSettings;

    public SimpleJwtAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IOptions<JwtSettings> jwtSettings)
        : base(options, logger, encoder)
    {
        _jwtSettings = jwtSettings.Value;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("Authorization", out var authHeader))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var headerValue = authHeader.ToString();
        if (!headerValue.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var token = headerValue["Bearer ".Length..].Trim();
        if (string.IsNullOrEmpty(token))
        {
            return Task.FromResult(AuthenticateResult.Fail("Missing bearer token."));
        }

        try
        {
            var handler = new JwtSecurityTokenHandler();
            var validationParams = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = _jwtSettings.Issuer,
                ValidateAudience = true,
                ValidAudience = _jwtSettings.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromSeconds(30),
                RoleClaimType = ClaimTypes.Role,
                NameClaimType = ClaimTypes.Name
            };

            var principal = handler.ValidateToken(token, validationParams, out _);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
        catch (Exception ex)
        {
            Logger.LogWarning(ex, "JWT validation failed.");
            return Task.FromResult(AuthenticateResult.Fail("Invalid JWT token."));
        }
    }
}

public static class JwtAuthExtensions
{
    public static IServiceCollection AddTopupJwtAuth(this IServiceCollection services, Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.AddAuthentication(SimpleJwtDefaults.AuthenticationScheme)
            .AddScheme<AuthenticationSchemeOptions, SimpleJwtAuthHandler>(SimpleJwtDefaults.AuthenticationScheme, _ => { });
        services.AddAuthorization();
        return services;
    }
}

