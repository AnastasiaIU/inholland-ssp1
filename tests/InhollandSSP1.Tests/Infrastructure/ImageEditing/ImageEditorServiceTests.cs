using InhollandSSP1.Application.Models;
using InhollandSSP1.Infrastructure.ImageEditing;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace InhollandSSP1.Tests.Infrastructure.ImageEditing;

public class ImageEditorServiceTests
{
    [Fact]
    public void AddWeatherData_WithValidImage_ReturnsPng()
    {
        var service = new ImageEditorService();
        var sourceImage = CreateSourceImage();

        var station = CreateStation(18.5);

        var result = service.AddWeatherData(
            sourceImage,
            station);

        Assert.NotEmpty(result);

        using var outputImage = Image.Load(result);

        Assert.Equal(600, outputImage.Width);
        Assert.Equal(300, outputImage.Height);
        Assert.Equal("PNG", outputImage.Metadata.DecodedImageFormat?.Name);
    }

    [Fact]
    public void AddWeatherData_WithMissingTemperature_ReturnsImage()
    {
        var service = new ImageEditorService();
        var sourceImage = CreateSourceImage();

        var station = CreateStation(null);

        var result = service.AddWeatherData(
            sourceImage,
            station);

        Assert.NotEmpty(result);

        using var outputImage = Image.Load(result);
        Assert.Equal("PNG", outputImage.Metadata.DecodedImageFormat?.Name);
    }

    [Fact]
    public void AddWeatherData_WithNegativeTemperature_ReturnsImage()
    {
        var service = new ImageEditorService();
        var sourceImage = CreateSourceImage();

        var station = CreateStation(-8.6);

        var result = service.AddWeatherData(
            sourceImage,
            station);

        Assert.NotEmpty(result);

        using var outputImage = Image.Load(result);
        Assert.Equal("PNG", outputImage.Metadata.DecodedImageFormat?.Name);
    }

    private static byte[] CreateSourceImage()
    {
        using var image = new Image<Rgba32>(
            600,
            300,
            Color.DarkBlue);

        using var stream = new MemoryStream();

        image.SaveAsPng(stream);

        return stream.ToArray();
    }

    private static WeatherStation CreateStation(
        double? temperature)
    {
        return new WeatherStation
        {
            StationId = 6275,
            StationName = "Meetstation Arnhem",
            Region = "Arnhem",
            Temperature = temperature,
            Timestamp = new DateTimeOffset(
                2026, 9, 26, 16, 40, 0,
                TimeSpan.FromHours(2))
        };
    }
}
