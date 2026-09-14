using InhollandSSP1.Api.Models;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.Processing;

namespace InhollandSSP1.Api.Services;

public class ImageEditorService : IImageEditorService
{
    public Task<byte[]> AddWeatherDataAsync(byte[] image, WeatherStation station)
    {
        using var inputStream = new MemoryStream(image);

        using var outputStream = AddTextToImage(
            inputStream,
            ($"Region: {station.Region}", (20, 20), 24, "#FFFFFF"),
            ($"Temperature: {station.Temperature}°C", (20, 60), 24, "#FFFFFF"),
            ($"Date and time: {station.Timestamp:dd-MM-yyyy HH:mm}", (20, 100), 24, "#FFFFFF"));

        return Task.FromResult(outputStream.ToArray());
    }

    private static MemoryStream AddTextToImage(
        Stream imageStream,
        params (string text, (float x, float y) position, int fontSize, string colorHex)[] texts)
    {
        using var image = Image.Load(imageStream);

        image.Mutate(context =>
        {
            context.Paint(canvas =>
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

                    canvas.DrawText(options, text, Brushes.Solid(color), null);
                }
            });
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
