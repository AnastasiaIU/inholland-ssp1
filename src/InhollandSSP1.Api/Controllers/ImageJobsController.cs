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

        var blobUris = await blobStorageService.ListImagesAsync(
            jobId,
            cancellationToken);

        var images = blobUris
            .Select(blobUri =>
                {
                    var imageName = Uri.UnescapeDataString(
                        Path.GetFileName(blobUri.AbsolutePath));
                    
                    var path = Url.Action(
                        nameof(GetImageAsync),
                        values: new
                        {
                            jobId,
                            image = imageName
                        });
                    
                    if (path is null)
                    {
                        throw new InvalidOperationException(
                            $"Unable to generate an API URL for image '{imageName}'.");
                    }
                    
                    return new Uri(
                        new Uri($"{Request.Scheme}://{Request.Host}"),
                        path);
                })
            .ToList();
        
        return Ok(new
        {
            JobId = jobId,
            Status = progress.Status,
            TotalImages = progress.TotalImages,
            GeneratedImages = images.Count,
            Images = images
        });
    }

    [HttpGet("{jobId:guid}/images/{image}")]
    public async Task<IActionResult> GetImageAsync(
        Guid jobId,
        string image,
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

        if (!IsValidImageName(image))
        {
            return BadRequest(new
            {
                Message = "The image name is invalid."
            });
        }

        var imageStream = await blobStorageService.OpenImageAsync(
            jobId,
            image,
            cancellationToken);

        if (imageStream is null)
        {
            return NotFound(new
            {
                Message = $"Image '{image}' was not found for job '{jobId}'."
            });
        }

        return File(imageStream, "image/png");
    }

    [HttpGet("{jobId:guid}/blob-images")]
    public async Task<IActionResult> GetBlobImagesAsync(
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

        var blobUris = await blobStorageService.ListImagesAsync(
            jobId,
            cancellationToken);

        return Ok(new
        {
            JobId = jobId,
            Status = progress.Status,
            TotalImages = progress.TotalImages,
            GeneratedImages = blobUris.Count,
            Images = blobUris
        });
    }

    private static bool IsValidImageName(string imageName)
    {
        return !string.IsNullOrWhiteSpace(imageName)
            && imageName == Path.GetFileName(imageName)
            && imageName.EndsWith(
                ".png",
                StringComparison.OrdinalIgnoreCase);
    }
}
