using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace UrlShortener.Tests;

public class ShortLinksEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ShortLinksEndpointTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
        });
    }

    [Fact]
    public async Task Create_AndRedirect_Returns302ToTarget()
    {
        const string target = "https://example.com/path";

        var createResponse = await _client.PostAsJsonAsync("/api/links", new { targetUrl = target });
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<ShortLinkDto>();
        Assert.NotNull(created);
        Assert.False(string.IsNullOrWhiteSpace(created.Code));

        var redirectResponse = await _client.GetAsync($"/{created.Code}");
        Assert.Equal(HttpStatusCode.Redirect, redirectResponse.StatusCode);
        Assert.Equal(target, redirectResponse.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Create_WithInvalidUrl_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/api/links", new { targetUrl = "not-a-url" });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Redirect_UnknownCode_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/doesnotexist99");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetApiLinkMetadata_ReturnsOk()
    {
        const string target = "https://example.org";

        var createResponse = await _client.PostAsJsonAsync("/api/links", new { targetUrl = target });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<ShortLinkDto>();
        Assert.NotNull(created);

        var getResponse = await _client.GetAsync($"/api/links/{created.Code}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var body = await getResponse.Content.ReadFromJsonAsync<ShortLinkDto>();
        Assert.NotNull(body);
        Assert.Equal(target, body.TargetUrl);
    }

    private sealed record ShortLinkDto(string Code, string TargetUrl, string ShortPath, DateTimeOffset CreatedAt);
}