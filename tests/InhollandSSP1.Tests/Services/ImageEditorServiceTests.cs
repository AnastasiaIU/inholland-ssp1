using FluentAssertions;
using InhollandSSP1.Api.Models;
using InhollandSSP1.Api.Services;
using SixLabors.ImageSharp;
using System.Security.Cryptography;

namespace InhollandSSP1.Tests.Services;

public class ImageEditorServiceTests
{
    private readonly IImageEditorService _service;

    public ImageEditorServiceTests()
    {
        _service = new ImageEditorService();
    }

    [Fact]
    public async Task AddWeatherDataAsync_WithValidImageAndStation_ReturnsModifiedImage()
    {
        // Arrange
        var testImage = CreateTestImageWithSize(800, 600);
        var originalHash = ComputeHash(testImage);
        var station = new WeatherStation
        {
            StationId = 6275,
            StationName = "Meetstation Arnhem",
            Region = "Arnhem",
            Timestamp = new DateTimeOffset(2024, 1, 1, 12, 0, 0, TimeSpan.Zero),
            Temperature = 20.5
        };

        // Act
        var result = await _service.AddWeatherDataAsync(testImage, station);
        var resultHash = ComputeHash(result);

        // Assert
        result.Should().NotBeNull();
        result.Should().NotBeEmpty();
        // Assert: the image content changed (hash is different)
        resultHash.Should().NotBe(originalHash, "edited image should have different content than original");
        // Verify PNG format
        VerifyPngFormat(result);
    }

    private static byte[] CreateTestImageWithSize(
    int width,
    int height,
    SixLabors.ImageSharp.PixelFormats.Rgba32? backgroundColor = null)
    {
        var color = backgroundColor ?? new SixLabors.ImageSharp.PixelFormats.Rgba32(0, 0, 0, 255);

        using var image = new Image<SixLabors.ImageSharp.PixelFormats.Rgba32>(width, height, color);
        using var memoryStream = new MemoryStream();
        image.SaveAsPng(memoryStream);
        return memoryStream.ToArray();
    }

    private static void VerifyPngFormat(byte[] imageData)
    {
        // PNG signature: 89 50 4E 47 0D 0A 1A 0A
        imageData.Should().HaveCountGreaterThanOrEqualTo(8, "image should have at least PNG header");
        imageData[0].Should().Be(0x89);
        imageData[1].Should().Be(0x50);
        imageData[2].Should().Be(0x4E);
        imageData[3].Should().Be(0x47);
        imageData[4].Should().Be(0x0D);
        imageData[5].Should().Be(0x0A);
        imageData[6].Should().Be(0x1A);
        imageData[7].Should().Be(0x0A);
    }

    private static string ComputeHash(byte[] data)
    {
        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(data);
        return Convert.ToHexString(hash);
    }
}
