using InhollandSSP1.Application.Interfaces;
using InhollandSSP1.Application.Messages;
using InhollandSSP1.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace InhollandSSP1.StartJobWorker;

public class Worker(
    IQueueService queueService,
    IWeatherService weatherService,
    IOptions<AzureStorageOptions> storageOptions,
    ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var startMessage =
                await queueService.ReceiveAsync<StartImageGenerationMessage>(
                    storageOptions.Value.StartQueueName,
                    TimeSpan.FromMinutes(5),
                    stoppingToken);

            if (startMessage is null)
            {
                await Task.Delay(
                    TimeSpan.FromSeconds(5),
                    stoppingToken);

                continue;
            }

            try
            {
                await ProcessAsync(
                    startMessage.Content,
                    stoppingToken);

                await queueService.DeleteAsync(
                    storageOptions.Value.StartQueueName,
                    startMessage,
                    stoppingToken);
            }
            catch (OperationCanceledException) when (
                stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(
                    exception,
                    "Failed to process image generation job {JobId}.",
                    startMessage.Content.JobId);

                // Do not delete the message.
                // It becomes visible again after the visibility timeout.
            }
        }
    }

    private async Task ProcessAsync(
        StartImageGenerationMessage message,
        CancellationToken cancellationToken)
    {
        var stations = await weatherService.GetStationsAsync(
            cancellationToken);

        foreach (var station in stations)
        {
            var imageMessage = new ImageProcessingMessage(
                message.JobId,
                station.StationId,
                station.StationName,
                station.Region,
                station.Temperature,
                station.Timestamp);

            await queueService.SendAsync(
                storageOptions.Value.ImageQueueName,
                imageMessage,
                cancellationToken);
        }

        // CA1873 suppressed: this is a low-frequency log statement in a student project.
        // Readability is prioritized over the minor performance optimization.
#pragma warning disable CA1873
        logger.LogInformation(
            "Created {MessageCount} image jobs for job {JobId}.",
            stations.Count,
            message.JobId);
#pragma warning restore CA1873
    }
}
