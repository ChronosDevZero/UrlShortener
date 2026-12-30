using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using UrlShortener.RateLimiting;
using Microsoft.EntityFrameworkCore;
using UrlShortener.Contracts.Links;
using UrlShortener.Data;
using UrlShortener.Models;
using UrlShortener.Services;

namespace UrlShortener.Controllers;

[ApiController]
[Route("api/links")]
public class LinksController(
    AppDbContext db,
    IShortCodeGenerator codeGenerator) : ControllerBase
{
    private static readonly HashSet<string> ReservedCodes = new(StringComparer.OrdinalIgnoreCase)
    {
        "health", "api", "openapi",
    };

    [HttpPost]
    [EnableRateLimiting(RateLimitingPolicies.CreateLink)]
    public async Task<ActionResult<ShortLinkResponse>> Create(
        [FromBody] CreateShortLinkRequest request,
        CancellationToken cancellationToken)
    {
        const int maxAttempts = 10;
        for (var attempt = 0; attempt < maxAttempts; attempt++)
        {
            var code = codeGenerator.GenerateCode();
            if (ReservedCodes.Contains(code))
            {
                continue;
            }

            var exists = await db.ShortLinks.AsNoTracking()
                .AnyAsync(s => s.Code == code, cancellationToken);
            if (exists)
            {
                continue;
            }

            var entity = new ShortLink
            {
                Id = Guid.NewGuid(),
                Code = code,
                TargetUrl = request.TargetUrl,
                CreatedAt = DateTimeOffset.UtcNow,
            };

            db.ShortLinks.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            var shortPath = $"/{entity.Code}";
            return CreatedAtRoute("RedirectByCode", new { code = entity.Code }, ShortLinkResponse.FromEntity(entity, shortPath));
        }

        return Problem(
            title: "Could not allocate short code",
            detail: "Try again later.",
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    [HttpGet("{code}")]
    public async Task<ActionResult<ShortLinkResponse>> GetByCode(string code, CancellationToken cancellationToken)
    {
        var entity = await db.ShortLinks.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Code == code, cancellationToken);

        if (entity is null)
        {
            return NotFound();
        }

        return Ok(ShortLinkResponse.FromEntity(entity, $"/{entity.Code}"));
    }
}