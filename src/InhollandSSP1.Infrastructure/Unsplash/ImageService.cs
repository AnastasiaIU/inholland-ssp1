using InhollandSSP1.Application.Interfaces;
using InhollandSSP1.Infrastructure.Configuration;
using InhollandSSP1.Infrastructure.Unsplash.Dtos;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace InhollandSSP1.Infrastructure.Unsplash;

public class ImageService(
    HttpClient httpClient,
    IOptions<UnsplashOptions> options
    ) : IImageService
{
    public async Task<byte[]> GetImageAsync(
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"photos/{options.Value.PhotoId}");

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Client-ID",
                options.Value.AccessKey);

        using var response = await httpClient.SendAsync(
            request, cancellationToken);

        response.EnsureSuccessStatusCode();

        var photo = await response.Content
            .ReadFromJsonAsync<UnsplashResponse>(
                cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException(
                "Unable to retrieve photo metadata.");

        return await httpClient.GetByteArrayAsync(
            photo.Urls.Regular, cancellationToken);
    }
}
