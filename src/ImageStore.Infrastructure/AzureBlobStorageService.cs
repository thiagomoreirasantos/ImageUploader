using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ImageStore.Application;

namespace ImageStore.Infrastructure;

public sealed class AzureBlobStorageService : IFileStorageService
{
    private readonly BlobContainerClient _containerClient;
    private readonly ILogger<AzureBlobStorageService> _logger;

    public AzureBlobStorageService(IOptions<AzureBlobStorageOptions> options, ILogger<AzureBlobStorageService> logger)
    {
        var opts = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        var blobServiceClient = new BlobServiceClient(opts.ConnectionString);
        _containerClient = blobServiceClient.GetBlobContainerClient(opts.ContainerName);
        _containerClient.CreateIfNotExists(PublicAccessType.Blob);
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType, CancellationToken ct = default)
    {
        try
        {
            var blobClient = _containerClient.GetBlobClient(fileName);
            var headers = new BlobHttpHeaders { ContentType = contentType };
            await blobClient.UploadAsync(fileStream, headers, cancellationToken: ct).ConfigureAwait(false);
            return blobClient.Uri.ToString();
        }
        catch (RequestFailedException ex)
        {
            _logger.LogError(ex, "Azure Blob Storage request failed while uploading file '{FileName}' with content type '{ContentType}'.", fileName, contentType);
            throw;
        }
    }
}
