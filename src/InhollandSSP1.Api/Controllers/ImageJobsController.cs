using InhollandSSP1.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InhollandSSP1.Api.Controllers;

[ApiController]
[Route("api/image-jobs")]
public class ImageJobsController(
    IImageGenerationService imageGenerationService) : ControllerBase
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
