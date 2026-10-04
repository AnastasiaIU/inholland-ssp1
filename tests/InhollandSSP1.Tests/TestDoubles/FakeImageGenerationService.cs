using InhollandSSP1.Application.Interfaces;

namespace InhollandSSP1.Tests.TestDoubles;

public class FakeImageGenerationService : IImageGenerationService
{
    public Guid JobId { get; set; } = Guid.NewGuid();

    public Task<Guid> StartAsync(
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(JobId);
    }
}
