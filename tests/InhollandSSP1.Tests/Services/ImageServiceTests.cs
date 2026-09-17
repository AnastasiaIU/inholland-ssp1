using System.Net;
using System.Text.Json;
using FluentAssertions;
using InhollandSSP1.Api.Configuration;
using InhollandSSP1.Api.Dtos;
using InhollandSSP1.Api.Services;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;

namespace InhollandSSP1.Tests.Services;

public class ImageServiceTests
{
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly HttpClient _httpClient;
    private readonly Mock<IOptions<UnsplashOptions>> _mockOptions;

    public ImageServiceTests()
    {
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_mockHttpMessageHandler.Object)
        {
            BaseAddress = new Uri("https://example.com/")
        };

        _mockOptions = new Mock<IOptions<UnsplashOptions>>();
        _mockOptions.Setup(o => o.Value).Returns(new UnsplashOptions
        {
            AccessKey = "test-access-key",
            PhotoId = "test-photo-id"
        });
    }

    [Fact]
    public async Task GetImageAsync_WithValidResponse_ReturnsByteArray()
    {
        // Arrange
        var photoMetadata = new UnsplashResponse
        {
            Urls = new UnsplashUrls
            {
                Regular = "https://example.com/image.jpg"
            }
        };

        var imageBytes = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }; // JPEG header

        var callCount = 0;
        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .Returns((HttpRequestMessage request, CancellationToken ct) =>
            {
                callCount++;
                if (callCount == 1 && request.RequestUri?.PathAndQuery.Contains("photos") == true)
                {
                    // First call: get photo metadata
                    var jsonResponse = JsonSerializer.Serialize(photoMetadata);
                    return Task.FromResult(new HttpResponseMessage
                    {
                        StatusCode = HttpStatusCode.OK,
                        Content = new StringContent(jsonResponse, System.Text.Encoding.UTF8, "application/json")
                    });
                }
                else
                {
                    // Second call: get actual image
                    return Task.FromResult(new HttpResponseMessage
                    {
                        StatusCode = HttpStatusCode.OK,
                        Content = new ByteArrayContent(imageBytes)
                    });
                }
            });

        var service = new ImageService(_httpClient, _mockOptions.Object);

        // Act
        var result = await service.GetImageAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().Equal(imageBytes);
    }

    [Fact]
    public async Task GetImageAsync_WithMetadataHttpError_ThrowsException()
    {
        // Arrange
        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.Unauthorized
            });

        var service = new ImageService(_httpClient, _mockOptions.Object);

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(() => service.GetImageAsync());
    }

    [Fact]
    public async Task GetImageAsync_WithImageHttpError_ThrowsException()
    {
        // Arrange
        var photoMetadata = new UnsplashResponse
        {
            Urls = new UnsplashUrls
            {
                Regular = "https://example.com/image.jpg"
            }
        };

        var callCount = 0;
        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .Returns((HttpRequestMessage request, CancellationToken ct) =>
            {
                callCount++;
                if (callCount == 1)
                {
                    var jsonResponse = JsonSerializer.Serialize(photoMetadata);
                    return Task.FromResult(new HttpResponseMessage
                    {
                        StatusCode = HttpStatusCode.OK,
                        Content = new StringContent(jsonResponse, System.Text.Encoding.UTF8, "application/json")
                    });
                }
                else
                {
                    return Task.FromResult(new HttpResponseMessage
                    {
                        StatusCode = HttpStatusCode.NotFound
                    });
                }
            });

        var service = new ImageService(_httpClient, _mockOptions.Object);

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(() => service.GetImageAsync());
    }
}
