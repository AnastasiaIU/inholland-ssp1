using Azure;
using Azure.Data.Tables;
using InhollandSSP1.Application.Models;
using InhollandSSP1.Application.Interfaces;

namespace InhollandSSP1.Infrastructure.Storage;

public class ImageJobStatusService(
    TableClient tableClient) : IImageJobStatusService
{
    private const string JobRowKey = "job";
    private const int MaximumUpdateAttempts = 5;

    private static string GetPartitionKey(Guid jobId)
    {
        return jobId.ToString();
    }

    private static string GetImageRowKey(int stationId)
    {
        return $"image-{stationId}";
    }

    public async Task CreateAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;

        var entity = new ImageJobEntity
        {
            PartitionKey = GetPartitionKey(jobId),
            RowKey = JobRowKey,
            Status = ImageJobStatus.Pending.ToString(),
            TotalImages = 0,
            CompletedImages = 0,
            FailedImages = 0,
            CreatedAt = now,
            UpdatedAt = now
        };

        await tableClient.AddEntityAsync(
            entity,
            cancellationToken);
    }

    public Task StartProcessingAsync(
        Guid jobId,
        int totalImages,
        CancellationToken cancellationToken = default)
    {
        return UpdateAsync(
            jobId,
            entity =>
        {
            entity.Status = totalImages == 0
                ? ImageJobStatus.Completed.ToString()
                : ImageJobStatus.Processing.ToString();

            entity.TotalImages = totalImages;
        },
        cancellationToken);
    }

    public Task RecordImageCompletedAsync(
        Guid jobId,
        int stationId,
        Uri imageUrl,
        CancellationToken cancellationToken = default)
    {
        return RecordImageResultAsync(
            jobId,
            stationId,
            result: "Completed",
            imageUrl: imageUrl.ToString(),
            errorMessage: null,
            cancellationToken);
    }

    public Task RecordImageFailedAsync(
        Guid jobId,
        int stationId,
        string errorMessage,
        CancellationToken cancellationToken = default)
    {
        return RecordImageResultAsync(
            jobId,
            stationId,
            result: "Failed",
            imageUrl: null,
            errorMessage: errorMessage,
            cancellationToken);
    }

    public async Task<ImageJobProgress?> GetAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        var response = await tableClient.GetEntityIfExistsAsync<ImageJobEntity>(
            GetPartitionKey(jobId),
            JobRowKey,
            cancellationToken: cancellationToken);

        if (!response.HasValue) return null;

        var entity = response.Value;

        return new ImageJobProgress(
            jobId,
            Enum.Parse<ImageJobStatus>(entity.Status),
            entity.TotalImages,
            entity.CompletedImages,
            entity.FailedImages,
            entity.CreatedAt,
            entity.UpdatedAt);
    }

    private async Task UpdateAsync(
        Guid jobId,
        Action<ImageJobEntity> update,
        CancellationToken cancellationToken)
    {
        for (var attempt = 1;
            attempt <= MaximumUpdateAttempts;
            attempt++)
        {
            var response =
                await tableClient.GetEntityIfExistsAsync<ImageJobEntity>(
                    GetPartitionKey(jobId),
                    JobRowKey,
                    cancellationToken: cancellationToken);

            if (!response.HasValue)
            {
                throw new InvalidOperationException(
                    $"Image job '{jobId}' does not exist.");
            }

            var entity = response.Value;

            update(entity);
            entity.UpdatedAt = DateTimeOffset.UtcNow;

            try
            {
                await tableClient.UpdateEntityAsync(
                    entity,
                    entity.ETag,
                    TableUpdateMode.Replace,
                    cancellationToken);

                return;
            }
            catch (RequestFailedException exception)
            when (exception.Status == 412 &&
                attempt < MaximumUpdateAttempts)
            {
                await Task.Delay(
                    TimeSpan.FromMilliseconds(100 * attempt),
                    cancellationToken);
            }
        }

        throw new InvalidOperationException(
            $"Could not update image job '{jobId}' because of concurrent updates.");
    }

    private static void UpdateFinalStatus(
        ImageJobEntity entity)
    {
        var processedImages =
            entity.CompletedImages + entity.FailedImages;

        if (processedImages < entity.TotalImages)
        {
            entity.Status = ImageJobStatus.Processing.ToString();

            return;
        }

        entity.Status = entity.FailedImages == 0
            ? ImageJobStatus.Completed.ToString()
            : ImageJobStatus.CompletedWithErrors.ToString();
    }

    public Task MarkFailedAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        return UpdateAsync(
            jobId,
            entity =>
            {
                entity.Status =
                    ImageJobStatus.Failed.ToString();
            },
            cancellationToken);
    }

    private async Task RecordImageResultAsync(
        Guid jobId,
        int stationId,
        string result,
        string? imageUrl,
        string? errorMessage,
        CancellationToken cancellationToken)
    {
        var partitionKey = GetPartitionKey(jobId);
        var resultRowKey = GetImageRowKey(stationId);

        for (var attempt = 1;
             attempt <= MaximumUpdateAttempts;
             attempt++)
        {
            var existingResult =
                await tableClient.GetEntityIfExistsAsync<ImageResultEntity>(
                    partitionKey,
                    resultRowKey,
                    cancellationToken: cancellationToken);

            if (existingResult.HasValue) return;

            var jobResponse =
                await tableClient.GetEntityIfExistsAsync<ImageJobEntity>(
                    partitionKey,
                    JobRowKey,
                    cancellationToken: cancellationToken);

            if (!jobResponse.HasValue)
            {
                throw new InvalidOperationException(
                    $"Image job '{jobId}' does not exist.");
            }

            var job = jobResponse.Value;

            var imageResult = new ImageResultEntity
            {
                PartitionKey = partitionKey,
                RowKey = resultRowKey,
                StationId = stationId,
                Result = result,
                ImageUrl = imageUrl,
                ErrorMessage = errorMessage,
                ProcessedAt = DateTimeOffset.UtcNow
            };

            if (result == "Completed")
            {
                job.CompletedImages++;
            }
            else
            {
                job.FailedImages++;
            }

            job.UpdatedAt = DateTimeOffset.UtcNow;

            UpdateFinalStatus(job);

            var actions = new List<TableTransactionAction>
            {
                new(
                    TableTransactionActionType.Add,
                    imageResult),
                
                new(
                    TableTransactionActionType.UpdateReplace,
                    job,
                    job.ETag)
            };

            try
            {
                await tableClient.SubmitTransactionAsync(
                    actions,
                    cancellationToken);

                return;
            }
            catch (RequestFailedException exception)
                when ((exception.Status == 409 ||
                       exception.Status == 412) &&
                      attempt < MaximumUpdateAttempts)
            {
                await Task.Delay(
                    TimeSpan.FromMilliseconds(100 * attempt),
                    cancellationToken);
            }
        }

        throw new InvalidOperationException(
            $"Could not record the result for station " +
            $"'{stationId}' in job '{jobId}'.");
    }
}
