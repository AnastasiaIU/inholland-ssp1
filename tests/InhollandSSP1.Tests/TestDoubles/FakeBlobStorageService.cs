using InhollandSSP1.Application.Interfaces;

namespace InhollandSSP1.Tests.TestDoubles;

public class FakeBlobStorageService : IBlobStorageService
{
    public IReadOnlyList<Uri> Images { get; set; } = [];

    public byte[]? ImageContent { get; set; }

    public Task<Uri> UploadImageAsync(
        Stream image,
        string blobName,
        CancellationToken cancellationToken = default)
    {
        var uri = new Uri(
            $"https://storage.test/weather-images/{blobName}");

        return Task.FromResult(uri);
    }

    public Task<IReadOnlyList<Uri>> ListImagesAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Images);
    }

    public Task<Stream?> OpenImageAsync(
        Guid jobId,
        string imageName,
        CancellationToken cancellationToken = default)
    {
        Stream? result = ImageContent is null
            ? null
            : new MemoryStream(ImageContent);

        return Task.FromResult(result);
    }
}
