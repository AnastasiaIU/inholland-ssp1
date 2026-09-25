namespace InhollandSSP1.Api.Services;

public interface IImageGenerationService
{
    Task<Guid> StartAsync(
        CancellationToken cancellationToken = default);
}
