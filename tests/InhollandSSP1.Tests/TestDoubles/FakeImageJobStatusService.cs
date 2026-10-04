using InhollandSSP1.Application.Interfaces;
using InhollandSSP1.Application.Models;

namespace InhollandSSP1.Tests.TestDoubles;

public class FakeImageJobStatusService : IImageJobStatusService
{
    public Guid? CreatedJobId { get; private set; }

    public Guid? FailedJobId { get; private set; }

    public ImageJobProgress? Progress { get; set; }

    public Task CreateAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        CreatedJobId = jobId;

        return Task.CompletedTask;
    }

    public Task StartProcessingAsync(
        Guid jobId,
        int totalImages,
        CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task RecordImageCompletedAsync(
        Guid jobId,
        int stationId,
        Uri imageUrl,
        CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task RecordImageFailedAsync(
        Guid jobId,
        int stationId,
        string errorMessage,
        CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task MarkFailedAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        FailedJobId = jobId;

        return Task.CompletedTask;
    }

    public Task<ImageJobProgress?> GetAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Progress);
    }
}
