using UrlShortener.Models;

namespace UrlShortener.Contracts.Links;

public record ShortLinkResponse(string Code, string TargetUrl, string ShortPath, DateTimeOffset CreatedAt)
{
    public static ShortLinkResponse FromEntity(ShortLink entity, string shortPath) =>
        new(entity.Code, entity.TargetUrl, shortPath, entity.CreatedAt);
}