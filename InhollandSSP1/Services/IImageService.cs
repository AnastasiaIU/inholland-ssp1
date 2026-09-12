namespace InhollandSSP1.Services;

public interface IImageService
{
    Task<byte[]> GetImagesAsync();
}
