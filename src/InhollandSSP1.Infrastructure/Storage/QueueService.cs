using System.Text.Json;
using Azure.Storage.Queues;
using InhollandSSP1.Application.Interfaces;
using InhollandSSP1.Application.Messages;

namespace InhollandSSP1.Infrastructure.Storage;

public class QueueService(QueueServiceClient queueServiceClient) : IQueueService
{
    private static readonly JsonSerializerOptions _jsonOptions =
        new(JsonSerializerDefaults.Web);

    public async Task SendAsync<T>(
        string queueName,
        T message,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(queueName);
        ArgumentNullException.ThrowIfNull(message);

        var queueClient = GetQueueClient(queueName);
        var messageJson = JsonSerializer.Serialize(message, _jsonOptions);

        await queueClient.SendMessageAsync(
            messageJson,
            cancellationToken);
    }

    public async Task<ReceivedQueueMessage<T>?> ReceiveAsync<T>(
        string queueName,
        TimeSpan visibilityTimeout,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(queueName);

        var queueClient = GetQueueClient(queueName);

        var response = await queueClient.ReceiveMessageAsync(
            visibilityTimeout,
            cancellationToken);

        var queueMessage = response.Value;

        if (queueMessage is null) return null;

        var content = JsonSerializer.Deserialize<T>(
            queueMessage.MessageText,
            _jsonOptions);

        if (content is null)
        {
            throw new InvalidOperationException(
                $"Queue message '{queueMessage.MessageId}' " +
                $"could not be deserialized as {typeof(T).Name}.");
        }

        return new ReceivedQueueMessage<T>(
            queueMessage.MessageId,
            queueMessage.PopReceipt,
            (int)queueMessage.DequeueCount,
            content);
    }

    public async Task DeleteAsync<T>(
        string queueName,
        ReceivedQueueMessage<T> message,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(queueName);
        ArgumentNullException.ThrowIfNull(message);

        var queueClient = GetQueueClient(queueName);

        await queueClient.DeleteMessageAsync(
            message.MessageId,
            message.PopReceipt,
            cancellationToken);
    }

    private QueueClient GetQueueClient(string queueName)
    {
        return queueServiceClient.GetQueueClient(queueName);
    }
}
