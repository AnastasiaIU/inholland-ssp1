using InhollandSSP1.Application.Interfaces;
using InhollandSSP1.Application.Messages;
using InhollandSSP1.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace InhollandSSP1.Api.Services;

public class ImageGenerationService(
    IQueueService queueService,    
    IImageJobStatusService statusService,
    IOptions<AzureStorageOptions> storageOptions
    ) : IImageGenerationService
{
    public async Task<Guid> StartAsync(
        CancellationToken cancellationToken = default)
    {
        var jobId = Guid.NewGuid();

        await statusService.CreateAsync(
            jobId,
            cancellationToken);

        var message = new StartImageGenerationMessage(
            jobId,
            DateTimeOffset.UtcNow);

        try
        {
            await queueService.SendAsync(
                storageOptions.Value.StartQueueName,
                message,
                cancellationToken);

            return jobId;
        }
        catch
        {
            await statusService.MarkFailedAsync(
                jobId,
                cancellationToken);

            throw;
        }
    }
}
