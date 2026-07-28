using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Mvc;
using MultiSoftwareWeb.Data;

[ApiController]
[Route("api")]
public class StatusController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly BlobServiceClient _blobServiceClient;
    private readonly string _containerName;

    public StatusController(AppDbContext db, BlobServiceClient blobServiceClient, IConfiguration config)
    {
        _db = db;
        _blobServiceClient = blobServiceClient;
        _containerName = config["AzureStorage:ContainerName"] ?? "mediafiles";
    }

    [HttpGet("status")]
    public async Task<IActionResult> GetStatus()
    {
        var dbOk = false;
        var blobOk = false;

        try
        {
            // SQL DB check
            dbOk = await _db.Database.CanConnectAsync();

            // Blob check
            var container = _blobServiceClient.GetBlobContainerClient(_containerName);
            blobOk = await container.ExistsAsync();
        }
        catch { }

        return Ok(new
        {
            Status = "OK",
            Database = dbOk ? "Connected" : "Disconnected",
            BlobStorage = blobOk ? "Available" : "Unavailable",
            Timestamp = DateTime.UtcNow
        });
    }
}
