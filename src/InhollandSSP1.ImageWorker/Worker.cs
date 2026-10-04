using InhollandSSP1.Application.Interfaces;
using InhollandSSP1.Application.Messages;
using InhollandSSP1.Application.Models;
using InhollandSSP1.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace InhollandSSP1.ImageWorker;

public class Worker(
    IQueueService queueService,
    IImageService imageService,
    IImageEditorService imageEditorService,
    IBlobStorageService blobStorageService,
    IImageJobStatusService statusService,
    IOptions<AzureStorageOptions> storageOptions,
    ILogger<Worker> logger,
    IHostApplicationLifetime applicationLifetime) : BackgroundService
{
    private const int MaximumDeliveryAttempts = 4;

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var receivedMessage =
            await queueService.ReceiveAsync<ImageProcessingMessage>(
                storageOptions.Value.ImageQueueName,
                TimeSpan.FromMinutes(5),
                stoppingToken);

        if (receivedMessage is null)
        {
            logger.LogInformation(
                "No image-processing message was available.");
            applicationLifetime.StopApplication();
            return;
        }

        try
        {
            var imageUrl = await ProcessAsync(
                receivedMessage.Content,
                stoppingToken);

            await statusService.RecordImageCompletedAsync(
                receivedMessage.Content.JobId,
                receivedMessage.Content.StationId,
                imageUrl,
                stoppingToken);

            await queueService.DeleteAsync(
                storageOptions.Value.ImageQueueName,
                receivedMessage,
                stoppingToken);

            // CA1873 suppressed: this is a low-frequency log statement in a student project.
            // Readability is prioritized over the minor performance optimization.
#pragma warning disable CA1873
            logger.LogInformation(
                "Completed image for station {StationId} and job {JobId}.",
                receivedMessage.Content.StationId,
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
            var message = receivedMessage.Content;

            logger.LogError(
                exception,
                "Failed to create image for station {StationId} " +
                "and job {JobId}. Delivery attempt {Attempt}.",
                receivedMessage.Content.StationId,
                receivedMessage.Content.JobId,
                receivedMessage.DequeueCount);

            if (receivedMessage.DequeueCount < MaximumDeliveryAttempts)
            {
                throw;
            }

            logger.LogError(
                "Image for station {StationId} has permanently failed " +
                "after {AttemptCount} delivery attempts.",
                message.StationId,
                receivedMessage.DequeueCount);

            await statusService.RecordImageFailedAsync(
                message.JobId,
                message.StationId,
                exception.Message,
                stoppingToken);

            await queueService.DeleteAsync(
                storageOptions.Value.ImageQueueName,
                receivedMessage,
                stoppingToken);

            applicationLifetime.StopApplication();
        }
    }

    private async Task<Uri> ProcessAsync(
        ImageProcessingMessage message,
        CancellationToken cancellationToken)
    {
        var sourceImage = await imageService.GetImageAsync(
            cancellationToken);

        var station = new WeatherStation
        {
            StationId = message.StationId,
            StationName = message.StationName,
            Region = message.Region,
            Temperature = message.Temperature,
            Timestamp = message.Timestamp
        };

        var generatedImage = imageEditorService.AddWeatherData(
            sourceImage,
            station);

        await using var imageStream = new MemoryStream(generatedImage);

        var blobName = $"{message.JobId}/{message.StationId}.png";

        var blobUri = await blobStorageService.UploadImageAsync(
            imageStream,
            blobName,
            cancellationToken);

        // CA1873 suppressed: this is a low-frequency log statement in a student project.
        // Readability is prioritized over the minor performance optimization.
#pragma warning disable CA1873
        logger.LogInformation(
            "Uploaded image for station {StationId} to {BlobUri}.",
            message.StationId,
            blobUri);
#pragma warning restore CA1873

        return await blobStorageService.UploadImageAsync(
            imageStream,
            blobName,
            cancellationToken);
    }
}
