using InhollandSSP1.Application.Models;

namespace InhollandSSP1.Tests.Application.Models;

public class ImageJobProgressTests
{
    [Fact]
    public void ProgressPercentage_WhenProcessing_ReturnsPercentage()
    {
        var progress = CreateProgress(
            totalImages: 50,
            completedImages: 18,
            failedImages: 0);

        Assert.Equal(36, progress.ProgressPercentage);
    }

    [Fact]
    public void ProgressPercentage_WhenImagePermanentlyFailed_CountsItAsProcessed()
    {
        var progress = CreateProgress(
            totalImages: 50,
            completedImages: 49,
            failedImages: 1);

        Assert.Equal(100, progress.ProgressPercentage);
    }

    [Fact]
    public void ProgressPercentage_WhenTotalIsZero_ReturnsZero()
    {
        var progress = CreateProgress(
            totalImages: 0,
            completedImages: 0,
            failedImages: 0);

        Assert.Equal(0, progress.ProgressPercentage);
    }

    [Fact]
    public void ProgressPercentage_WhenResultIsNotWhole_RoundsToNearestInteger()
    {
        var progress = CreateProgress(
            totalImages: 3,
            completedImages: 2,
            failedImages: 0);

        Assert.Equal(67, progress.ProgressPercentage);
    }

    [Fact]
    public void ProgressPercentage_WhenCompletedAndFailedImagesRemain_ReturnsPartialProgress()
    {
        var progress = CreateProgress(
            totalImages: 10,
            completedImages: 6,
            failedImages: 1);

        Assert.Equal(70, progress.ProgressPercentage);
    }

    private static ImageJobProgress CreateProgress(
        int totalImages,
        int completedImages,
        int failedImages)
    {
        var now = DateTimeOffset.UtcNow;

        return new ImageJobProgress(
            Guid.NewGuid(),
            ImageJobStatus.Processing,
            totalImages,
            completedImages,
            failedImages,
            now,
            now);
    }
}
