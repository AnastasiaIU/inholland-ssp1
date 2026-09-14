using Microsoft.AspNetCore.Mvc;
using InhollandSSP1.Api.Services;

namespace InhollandSSP1.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImageController(IImageService imageService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var image = await imageService.GetImageAsync();

        return File(image, "image/jpeg");
    }
}
