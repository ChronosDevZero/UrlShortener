namespace UrlShortener.Options;

public sealed class RedirectCacheOptions
{
    public const string SectionName = "RedirectCache";

    public const string ProfileName = "redirect";

    public int DurationSeconds { get; init; } = 60;
}