using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UrlShortener.Data;
using UrlShortener.Options;
using UrlShortener.RateLimiting;

namespace UrlShortener.Controllers;

[ApiController]
public class RedirectController(AppDbContext db) : ControllerBase
{
    [HttpGet("/{code}", Name = "RedirectByCode")]
    [EnableRateLimiting(RateLimitingPolicies.Redirect)]
    [ResponseCache(CacheProfileName = RedirectCacheOptions.ProfileName)]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RedirectByCode(string code, CancellationToken cancellationToken)
    {

        var entity = await db.ShortLinks.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Code == code, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        return Redirect(entity.TargetUrl);
    }
}
