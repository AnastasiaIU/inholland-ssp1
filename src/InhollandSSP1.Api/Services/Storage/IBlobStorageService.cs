namespace InhollandSSP1.Api.Services.Storage;

public interface IBlobStorageService
{
    Task<Uri> UploadImageAsync(
        Stream image,
        string blobName,
        CancellationToken cancellationToken = default);
}
