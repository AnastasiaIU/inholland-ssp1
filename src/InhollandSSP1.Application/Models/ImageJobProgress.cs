namespace InhollandSSP1.Application.Models;

public record ImageJobProgress(
    Guid JobId,
    ImageJobStatus Status,
    int TotalImages,
    int CompletedImages,
    int FailedImages,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    public int ProgressPercentage =>
        TotalImages == 0
        ? 0
        : (int)Math.Round(
            (CompletedImages + FailedImages) * 100.0 / TotalImages);
}
