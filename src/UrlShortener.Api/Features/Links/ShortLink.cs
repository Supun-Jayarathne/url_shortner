using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UrlShortener.Api.Features.Links;

public class ShortLink
{
    [Key]
    public string ShortCode { get; set; } = null!;

    public string DestinationUrl { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Citus Distribution Key
    public int ShortCodeHash { get; set; }
}
