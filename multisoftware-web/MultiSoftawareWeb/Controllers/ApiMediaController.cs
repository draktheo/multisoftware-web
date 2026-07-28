using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultiSoftwareWeb.Data;
using MultiSoftwareWeb.Models;

namespace MultiSoftwareWeb.Controllers
{
    [ApiController]
    [Route("api/media")]
    public class MediaApiController : ControllerBase
    {
        private readonly AppDbContext _db;

        public MediaApiController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetMedia()
        {
            var media = await _db.MediaFiles
                .OrderByDescending(m => m.UploadedAt)
                .Select(m => new
                {
                    m.Name,
                    m.Url,
                    m.Type,
                    m.UploadedAt
                })
                .ToListAsync();

            return Ok(media);
        }
    }
}
