using Microsoft.AspNetCore.Mvc;
using MultiSoftwareWeb.Models;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using MultiSoftwareWeb.Data;

namespace MultiSoftwareWeb.Controllers
{
    public class MediaController : Controller
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _containerName;
        private readonly AppDbContext _db;

        public MediaController(AppDbContext db, BlobServiceClient blobServiceClient, IConfiguration config)
        {
            _db = db;
            _blobServiceClient = blobServiceClient;
            _containerName = config["AzureStorage:ContainerName"] ?? "mediafiles";
        }

        [HttpGet]
        public IActionResult Upload()
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin")
                return Unauthorized();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin")
                return Unauthorized();

            if (file != null && file.Length > 0)
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
                await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

                var blobClient = containerClient.GetBlobClient(file.FileName);
                await blobClient.UploadAsync(file.OpenReadStream(), overwrite: true);

                _db.MediaFiles.Add(new MediaFile
                {
                    Name = file.FileName,
                    Url = blobClient.Uri.ToString(),
                    Type = GetFileType(file.FileName),
                    UploadedAt = DateTime.UtcNow
                });
                await _db.SaveChangesAsync();

                return RedirectToAction("Uploads");
            }

            ViewBag.Message = "No file selected!";
            return View();
        }

        public async Task<IActionResult> Uploads()
        {
            var mediaFromDb = await Task.FromResult(_db.MediaFiles.OrderByDescending(m => m.UploadedAt).ToList());
            return View(mediaFromDb);
        }

        private string GetFileType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLower();
            return extension switch
            {
                ".jpg" or ".jpeg" or ".png" or ".gif" => "image",
                ".mp4" => "video",
                _ => "unknown"
            };
        }
    }
}
