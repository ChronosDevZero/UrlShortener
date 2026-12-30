namespace UrlShortener.Options;

public sealed class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";

    public RateLimitPolicyOptions CreateLink { get; init; } = new();

    public RateLimitPolicyOptions Redirect { get; init; } = new();
}

public sealed class RateLimitPolicyOptions
{
    public int PermitLimit { get; init; } = 30;

    public int WindowSeconds { get; init; } = 60;
}