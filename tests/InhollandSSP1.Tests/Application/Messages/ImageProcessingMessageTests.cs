using InhollandSSP1.Application.Messages;
using System.Text.Json;

namespace InhollandSSP1.Tests.Application.Messages;

public class ImageProcessingMessageTests
{
    [Fact]
    public void ImageProcessingMessage_WithMissingTemperature_PreservesNull()
    {
        var original = CreateMessage(null);

        var json = JsonSerializer.Serialize(original);

        var deserialized =
            JsonSerializer.Deserialize<ImageProcessingMessage>(json);

        Assert.NotNull(deserialized);
        Assert.Null(deserialized.Temperature);
    }

    [Fact]
    public void ImageProcessingMessage_WithNegativeTemperature_PreservesValue()
    {
        var original = CreateMessage(-12.4);

        var json = JsonSerializer.Serialize(original);

        var deserialized =
            JsonSerializer.Deserialize<ImageProcessingMessage>(json);

        Assert.NotNull(deserialized);
        Assert.Equal(-12.4, deserialized.Temperature);
    }

    private static ImageProcessingMessage CreateMessage(
        double? temperature)
    {
        return new ImageProcessingMessage(
            Guid.NewGuid(),
            6275,
            "Meetstation Arnhem",
            "Arnhem",
            temperature,
            new DateTimeOffset(
                2026, 9, 26, 16, 40, 0,
                TimeSpan.FromHours(2)));
    }
}
