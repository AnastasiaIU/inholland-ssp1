using InhollandSSP1.Application.Models;
using InhollandSSP1.Application.Interfaces;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.Processing;


namespace InhollandSSP1.Infrastructure.ImageEditing;

public class ImageEditorService : IImageEditorService
{
    public byte[] AddWeatherData(byte[] image, WeatherStation station)
    {
        using var inputStream = new MemoryStream(image);

        var temperatureText = station.Temperature.HasValue
            ? $"{station.Temperature.Value:F1} °C"
            : "Not reported";

        using var outputStream = AddTextToImage(
            inputStream,
            ($"Region: {station.Region}", (20, 20), 24, "#FFFFFF"),
            ($"Temperature: {temperatureText}", (20, 60), 24, "#FFFFFF"),
            ($"Date and time: {station.Timestamp:dd-MM-yyyy HH:mm}", (20, 100), 24, "#FFFFFF"));

        return outputStream.ToArray();
    }

    private static MemoryStream AddTextToImage(
        Stream imageStream,
        params (string text, (float x, float y) position, int fontSize, string colorHex)[] texts)
    {
        using var image = Image.Load(imageStream);

        image.Mutate(img =>
        {
            foreach (var (text, (x, y), fontSize, colorHex) in texts)
            {
                var font = ResolveFont(fontSize);
                var color = Color.ParseHex(colorHex);
                var options = new RichTextOptions(font)
                {
                    Origin = new PointF(x, y),
                    WrappingLength = image.Width - 10
                };

                img.DrawText(options, text, color);
            }
        });

        var memoryStream = new MemoryStream();
        image.SaveAsPng(memoryStream);
        memoryStream.Position = 0;

        return memoryStream;
    }

    private static Font ResolveFont(int fontSize)
    {
        foreach (var name in new[] { "Verdana", "DejaVu Sans", "Liberation Sans", "Arial" })
        {
            if (SystemFonts.TryGet(name, out var family))
            {
                return family.CreateFont(fontSize);
            }
        }

        return SystemFonts.Families.First().CreateFont(fontSize);
    }
}
