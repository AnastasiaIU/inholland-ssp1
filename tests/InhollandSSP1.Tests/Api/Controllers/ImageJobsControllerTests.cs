using InhollandSSP1.Api.Controllers;
using InhollandSSP1.Application.Models;
using InhollandSSP1.Tests.TestDoubles;
using Microsoft.AspNetCore.Mvc;

namespace InhollandSSP1.Tests.Api.Controllers;

public class ImageJobsControllerTests
{
    [Fact]
    public async Task GetStatusAsync_WhenJobExists_ReturnsProgress()
    {
        // Arrange
        var jobId = Guid.NewGuid();
        var progress = CreateProgress(
            jobId,
            ImageJobStatus.Processing,
            totalImages: 50,
            completedImages: 20,
            failedImages: 0);

        var statusService = new FakeImageJobStatusService
        {
            Progress = progress
        };

        var controller = CreateController(statusService);

        // Act
        var result = await controller.GetStatusAsync(
            jobId,
            CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProgress =
            Assert.IsType<ImageJobProgress>(okResult.Value);

        Assert.Equal(jobId, returnedProgress.JobId);
        Assert.Equal(ImageJobStatus.Processing, returnedProgress.Status);
        Assert.Equal(50, returnedProgress.TotalImages);
        Assert.Equal(20, returnedProgress.CompletedImages);
        Assert.Equal(0, returnedProgress.FailedImages);
        Assert.Equal(40, returnedProgress.ProgressPercentage);
    }

    [Fact]
    public async Task GetStatusAsync_WhenJobDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var controller = CreateController(
            new FakeImageJobStatusService());

        // Act
        var result = await controller.GetStatusAsync(
            Guid.NewGuid(),
            CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetImagesAsync_WhenJobDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var controller = CreateController(
            new FakeImageJobStatusService());

        // Act
        var result = await controller.GetImagesAsync(
            Guid.NewGuid(),
            CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    private static ImageJobsController CreateController(
        FakeImageJobStatusService statusService,
        FakeBlobStorageService? blobService = null)
    {
        return new ImageJobsController(
            new FakeImageGenerationService(),
            statusService,
            blobService ?? new FakeBlobStorageService());
    }

    private static ImageJobProgress CreateProgress(
        Guid jobId,
        ImageJobStatus status,
        int totalImages,
        int completedImages,
        int failedImages)
    {
        var now = DateTimeOffset.UtcNow;

        return new ImageJobProgress(
            jobId,
            status,
            totalImages,
            completedImages,
            failedImages,
            now,
            now);
    }
}
