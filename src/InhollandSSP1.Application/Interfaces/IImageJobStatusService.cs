using InhollandSSP1.Application.Models;

namespace InhollandSSP1.Application.Interfaces;

public interface IImageJobStatusService
{
    Task CreateAsync(
        Guid jobId,
        CancellationToken cancellationToken = default);

    Task StartProcessingAsync(
        Guid jobId,
        int totalImages,
        CancellationToken cancellationToken = default);

    Task RecordImageCompletedAsync(
        Guid jobId,
        int stationId,
        Uri imageUrl,
        CancellationToken cancellationToken = default);

    Task RecordImageFailedAsync(
        Guid jobId,
        int stationId,
        string errorMessage,
        CancellationToken cancellationToken = default);

    Task<ImageJobProgress?> GetAsync(
        Guid jobId,
        CancellationToken cancellationToken = default);

    Task MarkFailedAsync(
        Guid jobId,
        CancellationToken cancellationToken = default);
}
