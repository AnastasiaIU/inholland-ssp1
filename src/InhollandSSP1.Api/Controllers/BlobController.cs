using InhollandSSP1.Api.Models;
using InhollandSSP1.Api.Services;
using InhollandSSP1.Api.Services.Storage;
using Microsoft.AspNetCore.Mvc;

namespace InhollandSSP1.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlobController(
    IImageService imageService,
    IImageEditorService imageEditorService,
    IBlobStorageService blobStorageService) : Controller
{
    [HttpPost]
    public async Task<IActionResult> TestBlobUpload(CancellationToken cancellationToken)
    {
        var station = new WeatherStation
        {
            StationId = 6275,
            Region = "Arnhem",
            Temperature = 21.2,
            Timestamp = DateTimeOffset.Now
        };

        var sourceImage = await imageService.GetImageAsync();

        var editedImage = await imageEditorService.AddWeatherDataAsync(
            sourceImage,
            station);

        await using var imageStream = new MemoryStream(editedImage);

        var blobName = $"test/{Guid.NewGuid()}.png";

        var blobUri = await blobStorageService.UploadImageAsync(
            imageStream,
            blobName,
            cancellationToken);

        return Ok(new
        {
            BlobName = blobName,
            Url = blobUri
        });
    }
}
