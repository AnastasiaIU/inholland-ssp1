namespace InhollandSSP1.Application.Interfaces;

public interface IImageGenerationService
{
    Task<Guid> StartAsync(
        CancellationToken cancellationToken = default);
}
