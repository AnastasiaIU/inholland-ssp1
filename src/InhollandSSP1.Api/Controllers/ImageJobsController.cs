using InhollandSSP1.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InhollandSSP1.Api.Controllers;

[ApiController]
[Route("api/image-jobs")]
public class ImageJobsController(
    IImageGenerationService imageGenerationService,
    IImageJobStatusService statusService,
    IBlobStorageService blobStorageService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> StartAsync(
        CancellationToken cancellationToken)
    {
        var jobId = await imageGenerationService.StartAsync(
            cancellationToken);

        return Accepted(new
        {
            JobId = jobId,
            StatusUrl = Url.ActionLink(
                nameof(GetStatusAsync),
                values: new { jobId })
        });
    }

    [HttpGet("{jobId:guid}")]
    public async Task<IActionResult> GetStatusAsync(
        Guid jobId,
        CancellationToken cancellationToken)
    {
        var progress = await statusService.GetAsync(
            jobId,
            cancellationToken);

        if (progress is null)
        {
            return NotFound(new
            {
                Message = $"Image job '{jobId}' was not found."
            });
        }

        return Ok(progress);
    }

    [HttpGet("{jobId:guid}/images")]
    public async Task<IActionResult> GetImagesAsync(
        Guid jobId,
        CancellationToken cancellationToken)
    {
        var progress = await statusService.GetAsync(
            jobId,
            cancellationToken);

        if (progress is null)
        {
            return NotFound(new
            {
                Message = $"Image job '{jobId}' was not found."
            });
        }

        var images = await blobStorageService.ListImagesAsync(
            jobId,
            cancellationToken);

        return Ok(new
        {
            JobId = jobId,
            Status = progress.Status,
            TotalImages = progress.TotalImages,
            GeneratedImages = images.Count,
            Images = images
        });
    }
}
