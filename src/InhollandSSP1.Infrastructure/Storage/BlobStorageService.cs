using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using InhollandSSP1.Infrastructure.Configuration;
using InhollandSSP1.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace InhollandSSP1.Infrastructure.Storage;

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

    public async Task<IReadOnlyList<Uri>> ListImagesAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        var images = new List<Uri>();
        var prefix = $"{jobId}/";

        await foreach (var blob in _containerClient.GetBlobsAsync(
            traits: BlobTraits.None,
            states: BlobStates.None,
            prefix: prefix,
            cancellationToken: cancellationToken))
        {
            var blobClient = _containerClient.GetBlobClient(
                blob.Name);

            images.Add(blobClient.Uri);
        }

        return images;
    }

    public async Task<Stream?> OpenImageAsync(
        Guid jobId,
        string imageName,
        CancellationToken cancellationToken = default)
    {
        var blobName = $"{jobId}/{imageName}";
        var blobClient = _containerClient.GetBlobClient(blobName);

        var exists = await blobClient.ExistsAsync(
            cancellationToken);

        if (!exists.Value) return null;

        return await blobClient.OpenReadAsync(
            cancellationToken: cancellationToken);
    }
}
