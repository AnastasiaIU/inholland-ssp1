using Microsoft.AspNetCore.Mvc;
using InhollandSSP1.Services;

namespace InhollandSSP1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImageController(IImageService imageService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var image = await imageService.GetImagesAsync();

        return File(image, "image/jpeg");
    }
}
