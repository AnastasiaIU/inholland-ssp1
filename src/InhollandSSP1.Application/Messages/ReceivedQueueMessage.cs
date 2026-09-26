namespace InhollandSSP1.Application.Messages;

public record ReceivedQueueMessage<T>(
    string MessageId,
    string PopReceipt,
    int DequeueCount,
    T Content);
