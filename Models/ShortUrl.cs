using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Models
{
    public class ShortUrl
    {
        [Key]
        public int Id { get; set; }
        [Required,MaxLength(500)]
        public string? OriginalUrl { get; set; }
        [Required,MaxLength(10)]
        public string? ShortCode { get; set; }

        public DateTime CreatedAt { get; set; }

        public int ClickCount { get; set; }
    }
}
