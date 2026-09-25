namespace InhollandSSP1.Api.Services.Storage;

public record ReceivedQueueMessage<T>(
    string MessageId,
    string PopReceipt,
    int DequeueCount,
    T Content);
