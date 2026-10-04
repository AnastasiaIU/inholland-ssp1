using InhollandSSP1.Api.Authentication;
using InhollandSSP1.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InhollandSSP1.Api.Controllers;

[ApiController]
[Route("api/image-jobs")]
public class ImageJobsController(
    IImageGenerationService imageGenerationService,
    IImageJobStatusService statusService,
    IBlobStorageService blobStorageService) : ControllerBase
{
    [Authorize(AuthenticationSchemes = ApiKeyAuthenticationHandler.SchemeName)]
    [HttpPost]
    public async Task<IActionResult> StartAsync(
        CancellationToken cancellationToken)
    {
        var jobId = await imageGenerationService.StartAsync(
            cancellationToken);

        return Accepted(new
        {
            JobId = jobId
        });
    }

    [Authorize(AuthenticationSchemes = ApiKeyAuthenticationHandler.SchemeName)]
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

        var apiBaseUrl =
            $"{Request.Scheme}://{Request.Host}{Request.PathBase}";

        var apiLinks = blobUris
            .Select(blobUri =>
            {
                var imageName = Uri.UnescapeDataString(
                    Path.GetFileName(blobUri.AbsolutePath));

                return $"{apiBaseUrl}/api/image-jobs/{jobId}/images/{Uri.EscapeDataString(imageName)}";
            })
            .ToList();

        return Ok(new
        {
            JobId = jobId,
            Status = progress.Status,
            TotalImages = progress.TotalImages,
            GeneratedImages = apiLinks.Count,
            Images = apiLinks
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

    [Authorize(AuthenticationSchemes = ApiKeyAuthenticationHandler.SchemeName)]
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

        var validity = TimeSpan.FromMinutes(15);

        var images = await blobStorageService.ListImageSasUrisAsync(
            jobId,
            validity,
            cancellationToken);

        return Ok(new
        {
            JobId = jobId,
            Status = progress.Status,
            TotalImages = progress.TotalImages,
            GeneratedImages = images.Count,
            LinksExpireAt = DateTimeOffset.UtcNow.Add(validity),
            Images = images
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
