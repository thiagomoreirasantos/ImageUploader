using ImageStore.Application;
using ImageStore.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace ImageStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UploadsController : ControllerBase
{
    private readonly IFileStorageService _storage;
    private readonly ILogger<UploadsController> _logger;
    private static readonly string[] _permittedExtensions = new[] { 
        ".jpg", ".jpeg", ".png" };
    private const long MaxFileSize = 1 * 1024 * 1024; // 1MB

    public UploadsController(IFileStorageService storage, ILogger<UploadsController> logger)
    {
        _storage = storage;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Upload([FromForm] IFormFile file, CancellationToken ct)
    {
        if (file is null)
            return BadRequest("File is required");

        if (file.Length == 0)
            return BadRequest("File is empty");

        if (file.Length > MaxFileSize)
            return BadRequest("File size exceeds 1MB");

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrEmpty(ext) || !_permittedExtensions.Contains(ext, StringComparer.OrdinalIgnoreCase))
            return BadRequest("Invalid file type");

        var blobName = $"{Guid.NewGuid()}{ext.ToLowerInvariant()}";

        try
        {
            await using var stream = file.OpenReadStream();
            var url = await _storage.UploadAsync(stream, blobName, file.ContentType, ct);
            return Created(string.Empty, new UploadResult(blobName, url));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading file");
            return StatusCode(500, "An error occurred while uploading the file");
        }
    }
}
