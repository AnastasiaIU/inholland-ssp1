using InhollandSSP1.Configuration;
using InhollandSSP1.Dtos;
using Microsoft.Extensions.Options;

namespace InhollandSSP1.Services;

public class ImageService(
    HttpClient httpClient,
    IOptions<UnsplashOptions> options
    ) : IImageService
{
    public async Task<byte[]> GetImagesAsync()
    {
        var _options = options.Value;

        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"photos/{_options.PhotoId}");

        request.Headers.Add(
            "Authorization",
            $"Client-ID {_options.AccessKey}");

        var response = await httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var photo = await response.Content
            .ReadFromJsonAsync<UnsplashResponse>()
            ?? throw new Exception("Unable to retrieve photo metadata.");

        return await httpClient.GetByteArrayAsync(photo.Urls.Regular);
    }
}
