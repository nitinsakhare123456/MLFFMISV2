using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebMIS.Areas.InceptionMIS.Controllers
{
    public class ImageController : Controller
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Get(string url)
        {
            if (string.IsNullOrEmpty(url))
                return NotFound();

            try
            {
                var bytes = await _httpClient.GetByteArrayAsync(url);
                return File(bytes, "image/jpeg"); // or image/png
            }
            catch
            {
                return NotFound();
            }
        }
        public async Task<IActionResult> GetVideo(string url)
        {
            if (string.IsNullOrEmpty(url))
                return NotFound();

            try
            {
                var bytes = await _httpClient.GetByteArrayAsync(url);
                return File(bytes, "video/mp4");
            }
            catch
            {
                return NotFound();
            }
        }
    }
}
