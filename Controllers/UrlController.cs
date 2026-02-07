using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UrlShortener.Models;
using UrlShortener.Service;

namespace UrlShortener.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UrlController : ControllerBase
    {
        public static string controller = "Url";
        private readonly UrlService _urlService;

        public UrlController(UrlService urlService) { _urlService = urlService; }

        [HttpPost("shorten")]
        public IActionResult Shorten([FromQuery] string originalUrl) {
            if(string.IsNullOrEmpty(originalUrl)) return BadRequest("Url cannot be empty");

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var shorturl = _urlService.CreateShortUrl(originalUrl, baseUrl);
            var shortLink = $"{baseUrl}/api/{controller}/{shorturl.ShortCode}";
            return Ok(new { message = "true", body = shortLink });
        }

        [HttpGet("info/{code}")]
        public IActionResult GetToOriginal(string code)
        {
            var originalUrl = _urlService.GetOriginalUrl(code);

            if (originalUrl == null)
                return NotFound("Short URL not found.");

            return Ok(new { OriginalUrl =  originalUrl });
        }

        [HttpGet("{code}")]
        public IActionResult RedirectToOriginal(string code)
        {
            var originalUrl = _urlService.GetOriginalUrl(code);

            if (originalUrl == null)
                return NotFound("Short URL not found.");

            var destination = originalUrl.StartsWith("http") ? originalUrl : "https://" + originalUrl;

            return Redirect(destination);
        }
    }
}
