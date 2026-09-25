using InhollandSSP1.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace InhollandSSP1.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImageJobsController(
    ImageGenerationService imageGenerationService) : Controller
{
    [HttpPost]
    public async Task<IActionResult> Start(
        CancellationToken cancellationToken)
    {
        var jobId = await imageGenerationService.StartAsync(
            cancellationToken);

        return Accepted(new { JobId = jobId });
    }
}
