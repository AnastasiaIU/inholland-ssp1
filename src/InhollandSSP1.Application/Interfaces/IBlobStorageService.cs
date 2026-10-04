namespace InhollandSSP1.Application.Interfaces;

public interface IBlobStorageService
{
    Task<Uri> UploadImageAsync(
        Stream image,
        string blobName,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Uri>> ListImagesAsync(
        Guid jobId,
        CancellationToken cancellationToken = default);

    Task<Stream?> OpenImageAsync(
        Guid jobId,
        string imageName,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Uri>> ListImageSasUrisAsync(
        Guid jobId,
        TimeSpan validity,
        CancellationToken cancellationToken = default);
}
