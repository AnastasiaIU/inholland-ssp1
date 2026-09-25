using InhollandSSP1.Api.Configuration;
using InhollandSSP1.Api.Messages;
using InhollandSSP1.Api.Services.Storage;
using Microsoft.Extensions.Options;

namespace InhollandSSP1.Api.Services;

public class ImageGenerationService(
    IQueueService queueService,
    IOptions<AzureStorageOptions> storageOptions
    ) : IImageGenerationService
{
    public async Task<Guid> StartAsync(
        CancellationToken cancellationToken = default)
    {
        var jobId = Guid.NewGuid();

        var message = new StartImageGenerationMessage(
            jobId,
            DateTimeOffset.UtcNow);

        await queueService.SendAsync(
            storageOptions.Value.StartQueueName,
            message,
            cancellationToken);

        return jobId;
    }
}
