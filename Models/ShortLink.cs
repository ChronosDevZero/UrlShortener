using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Models;

public class ShortLink
{
    public Guid Id { get; set; }

    [MaxLength(32)]
    public required string Code { get; set; }

    [MaxLength(2048)]
    public required string TargetUrl { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}