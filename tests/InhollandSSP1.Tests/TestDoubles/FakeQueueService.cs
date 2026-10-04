using InhollandSSP1.Application.Interfaces;
using InhollandSSP1.Application.Messages;

namespace InhollandSSP1.Tests.TestDoubles;

public class FakeQueueService : IQueueService
{
    public string? SentQueueName { get; private set; }

    public object? SentMessage { get; private set; }

    public Exception? SendException { get; set; }

    public Task SendAsync<T>(
        string queueName,
        T message,
        CancellationToken cancellationToken = default)
    {
        if (SendException is not null) throw SendException;

        SentQueueName = queueName;
        SentMessage = message;

        return Task.CompletedTask;
    }

    public Task<ReceivedQueueMessage<T>?> ReceiveAsync<T>(
        string queueName,
        TimeSpan visibilityTimeout,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<ReceivedQueueMessage<T>?>(null);
    }

    public Task DeleteAsync<T>(
        string queueName,
        ReceivedQueueMessage<T> message,
        CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
