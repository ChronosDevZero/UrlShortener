using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Contracts.Links;

public class CreateShortLinkRequest
{
    [Required]
    [Url]
    [MaxLength(2048)]
    public required string TargetUrl { get; init; }
}