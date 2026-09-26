namespace InhollandSSP1.Application.Interfaces;

public interface IBlobStorageService
{
    Task<Uri> UploadImageAsync(
        Stream image,
        string blobName,
        CancellationToken cancellationToken = default);
}
