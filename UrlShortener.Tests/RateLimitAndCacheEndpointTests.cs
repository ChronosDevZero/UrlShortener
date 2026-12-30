using System.Net;
using System.Net.Http.Json;

namespace UrlShortener.Tests;

public class RateLimitAndCacheEndpointTests
{
    [Fact]
    public async Task Create_WhenOverPermitLimit_Returns429()
    {
        await using var factory = new RateLimitWebApplicationFactory();
        using var client = factory.CreateClient();

        const string target = "https://example.com/rate-limit";

        var first = await client.PostAsJsonAsync("/api/links", new { targetUrl = target });
        var second = await client.PostAsJsonAsync("/api/links", new { targetUrl = "https://example.org/other" });
        var third = await client.PostAsJsonAsync("/api/links", new { targetUrl = "https://example.net/third" });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
    }

    [Fact]
    public async Task Redirect_IncludesCacheControlMaxAge()
    {
        await using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
        });

        const string target = "https://example.com/cached-redirect";

        var createResponse = await client.PostAsJsonAsync("/api/links", new { targetUrl = target });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<ShortLinkDto>();
        Assert.NotNull(created);

        var redirectResponse = await client.GetAsync($"/{created.Code}");
        Assert.Equal(HttpStatusCode.Redirect, redirectResponse.StatusCode);

        Assert.True(redirectResponse.Headers.CacheControl is not null);
        Assert.Equal(60, redirectResponse.Headers.CacheControl.MaxAge?.TotalSeconds);

        Assert.Equal(target, redirectResponse.Headers.Location?.ToString());
    }

    private sealed record ShortLinkDto(string Code, string TargetUrl, string ShortPath, DateTimeOffset CreatedAt);
}