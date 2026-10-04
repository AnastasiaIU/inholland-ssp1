using InhollandSSP1.Application.Interfaces;

namespace InhollandSSP1.Tests.TestDoubles;

public class FakeBlobStorageService : IBlobStorageService
{
    public IReadOnlyList<Uri> Images { get; set; } = [];

    public Task<Uri> UploadImageAsync(
        Stream image,
        string blobName,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(
            new Uri($"https://storage.test/weather-images/{blobName}"));
    }

    public Task<IReadOnlyList<Uri>> ListImagesAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Images);
    }
}
