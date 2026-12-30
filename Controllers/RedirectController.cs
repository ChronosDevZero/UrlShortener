using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrlShortener.Data;

namespace UrlShortener.Controllers;

[ApiController]
public class RedirectController(AppDbContext db) : ControllerBase
{
    [HttpGet("/{code}", Name = "RedirectByCode")]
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
