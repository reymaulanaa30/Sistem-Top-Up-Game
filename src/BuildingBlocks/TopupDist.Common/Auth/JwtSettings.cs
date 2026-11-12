namespace TopupDist.Common.Auth;

public sealed class JwtSettings
{
    public const string SectionName = "JwtSettings";
    public string Issuer { get; set; } = "TopupDist.AuthService";
    public string Audience { get; set; } = "TopupDist.Clients";
    public string SecretKey { get; set; } = "TopupDist-SuperSecret-JWT-Key-2026-Minimum32Chars!";
    public int ExpiryMinutes { get; set; } = 120;
}

