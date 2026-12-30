using Microsoft.AspNetCore.Hosting;

namespace UrlShortener.Tests;

/// <summary>
/// Uses <c>appsettings.Testing.json</c> for tight create-link limits (429 tests).
/// </summary>
public sealed class RateLimitWebApplicationFactory : CustomWebApplicationFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseEnvironment("Testing");
    }
}