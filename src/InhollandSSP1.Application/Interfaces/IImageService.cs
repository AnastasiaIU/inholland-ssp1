namespace InhollandSSP1.Application.Interfaces;

public interface IImageService
{
    Task<byte[]> GetImageAsync(
        CancellationToken cancellationToken = default);
}
