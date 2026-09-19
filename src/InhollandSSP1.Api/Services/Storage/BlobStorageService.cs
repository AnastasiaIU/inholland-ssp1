using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using InhollandSSP1.Api.Configuration;
using Microsoft.Extensions.Options;

namespace InhollandSSP1.Api.Services.Storage;

public class BlobStorageService(
    BlobServiceClient blobServiceClient,
    IOptions<AzureStorageOptions> options
    ) : IBlobStorageService
{
    private readonly BlobContainerClient _containerClient = blobServiceClient
        .GetBlobContainerClient(options.Value.ImageContainerName);

    public async Task<Uri> UploadImageAsync(
        Stream image,
        string blobName,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(image);

        if (string.IsNullOrWhiteSpace(blobName))
        {
            throw new ArgumentException(
            "Blob name cannot be empty.",
            nameof(blobName));
        }

        if (image.CanSeek) image.Position = 0;

        var blobClient = _containerClient.GetBlobClient(blobName);

        var uploadOptions = new BlobUploadOptions
        {
            HttpHeaders = new BlobHttpHeaders
            {
                ContentType = "image/png"
            }
        };

        await blobClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);

        await blobClient.UploadAsync(
            image,
            uploadOptions,
            cancellationToken);

        return blobClient.Uri;
    }
}
