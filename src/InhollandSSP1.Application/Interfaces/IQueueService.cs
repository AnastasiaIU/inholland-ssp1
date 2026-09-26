using InhollandSSP1.Application.Messages;

namespace InhollandSSP1.Application.Interfaces;

public interface IQueueService
{
    Task SendAsync<T>(
        string queueName,
        T message,
        CancellationToken cancellationToken = default);

    Task<ReceivedQueueMessage<T>?> ReceiveAsync<T>(
        string queueName,
        TimeSpan visibilityTimeout,
        CancellationToken cancellationToken = default);

    Task DeleteAsync<T>(
        string queueName,
        ReceivedQueueMessage<T> message,
        CancellationToken cancellationToken = default);
}
