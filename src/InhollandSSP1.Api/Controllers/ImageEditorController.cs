using InhollandSSP1.Api.Models;
using InhollandSSP1.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace InhollandSSP1.Api.Controllers;

[ApiController]
[Route("api/image-edited")]
public class ImageEditorController(IImageService imageService, IImageEditorService imageEditorService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var station = new WeatherStation
        {
            StationId = 6275,
            StationName = "Meetstation Arnhem",
            Region = "Arnhem",
            Timestamp = DateTimeOffset.Now,
            Temperature = 20.5
        };

        var originalImage = await imageService.GetImageAsync();

        var editedImage = await imageEditorService
            .AddWeatherDataAsync(originalImage, station);

        return File(editedImage, "image/jpeg");
    }
}
