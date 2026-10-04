using InhollandSSP1.Application.Interfaces;
using InhollandSSP1.Application.Messages;
using InhollandSSP1.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace InhollandSSP1.StartJobWorker;

public class Worker(
    IQueueService queueService,
    IWeatherService weatherService,
    IImageJobStatusService statusService,
    IOptions<AzureStorageOptions> storageOptions,
    ILogger<Worker> logger,
    IHostApplicationLifetime applicationLifetime) : BackgroundService
{
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var receivedMessage =
            await queueService.ReceiveAsync<StartImageGenerationMessage>(
                storageOptions.Value.StartQueueName,
                TimeSpan.FromMinutes(5),
                stoppingToken);

        if (receivedMessage is null)
        {
            logger.LogInformation("No start-job message was available.");
            applicationLifetime.StopApplication();
            return;
        }

        try
        {
            await ProcessAsync(
                receivedMessage.Content,
                stoppingToken);

            await queueService.DeleteAsync(
                storageOptions.Value.StartQueueName,
                receivedMessage,
                stoppingToken);
            // CA1873 suppressed: this is a low-frequency log statement in a student project.
            // Readability is prioritized over the minor performance optimization.
#pragma warning disable CA1873
            logger.LogInformation(
                "Completed job {JobId}.",
                receivedMessage.Content.JobId);
#pragma warning restore CA1873

            applicationLifetime.StopApplication();
        }
        catch (OperationCanceledException)
        when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Job execution was cancelled.");
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Failed to process job {JobId}.",
                receivedMessage.Content.JobId);

            throw;
        }
    }

    private async Task ProcessAsync(
        StartImageGenerationMessage message,
        CancellationToken cancellationToken)
    {
        var stations = await weatherService.GetStationsAsync(
            cancellationToken);

        await statusService.StartProcessingAsync(
            message.JobId,
            stations.Count,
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
