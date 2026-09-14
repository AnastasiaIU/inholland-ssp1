namespace InhollandSSP1.Api.Services;

public interface IImageService
{
    Task<byte[]> GetImageAsync();
}
