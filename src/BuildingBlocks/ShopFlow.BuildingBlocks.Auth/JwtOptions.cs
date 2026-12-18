namespace ShopFlow.BuildingBlocks.Auth;

/// <summary>
/// Strongly typed "Jwt" configuration section (issuer, audience, lifetimes).
/// The signing key is a secret and comes from user secrets or the environment, never from appsettings.json.
/// </summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string SigningKey { get; set; } = string.Empty;
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 7;
}
