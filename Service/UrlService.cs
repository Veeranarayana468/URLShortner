using UrlShortener.Data;
using UrlShortener.Models;

namespace UrlShortener.Service
{
    public class UrlService
    {
        private readonly AppDbContext _db;
        private readonly Random _random = new();

        public UrlService(AppDbContext db) { _db = db; }

        public ShortUrl CreateShortUrl(string orignialUrl, string baseUrl) {
            var shortCode = GenerateCode(5);
            var shortUrl = new ShortUrl { OriginalUrl = orignialUrl, ShortCode = shortCode };
            _db.ShortUrls.Add(shortUrl);
            _db.SaveChanges();
            return shortUrl;
        }

        public string? GetOriginalUrl(string code) { 
            var entry = _db.ShortUrls.FirstOrDefault(c => c.ShortCode == code);
            if(entry==null) return null;
            entry.ClickCount++;
            _db.SaveChanges();
            return entry.OriginalUrl;

        }
        private string GenerateCode(int length)
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[_random.Next(s.Length)]).ToArray());
        }
    }
}
