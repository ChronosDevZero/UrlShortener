using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using UrlShortener.Options;
using UrlShortener.RateLimiting;

namespace UrlShortener.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUrlShortenerApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RateLimitingOptions>(configuration.GetSection(RateLimitingOptions.SectionName));
        services.Configure<RedirectCacheOptions>(configuration.GetSection(RedirectCacheOptions.SectionName));

        var cacheOptions = configuration.GetSection(RedirectCacheOptions.SectionName).Get<RedirectCacheOptions>()
            ?? new RedirectCacheOptions();

        services.AddControllers(options =>
        {
            options.CacheProfiles.Add(RedirectCacheOptions.ProfileName, new CacheProfile
            {
                Duration = cacheOptions.DurationSeconds,
                Location = ResponseCacheLocation.Any,
            });
        });

        var rateOptions = configuration.GetSection(RateLimitingOptions.SectionName).Get<RateLimitingOptions>()
            ?? new RateLimitingOptions();

        services.AddRateLimiter(limiter =>
        {
            limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            limiter.AddFixedWindowLimiter(RateLimitingPolicies.CreateLink, options =>
            {
                options.Window = TimeSpan.FromSeconds(rateOptions.CreateLink.WindowSeconds);
                options.PermitLimit = rateOptions.CreateLink.PermitLimit;
                options.QueueLimit = 0;
            });

            limiter.AddFixedWindowLimiter(RateLimitingPolicies.Redirect, options =>
            {
                options.Window = TimeSpan.FromSeconds(rateOptions.Redirect.WindowSeconds);
                options.PermitLimit = rateOptions.Redirect.PermitLimit;
                options.QueueLimit = 0;
            });
        });

        services.AddResponseCaching();

        return services;
    }
}