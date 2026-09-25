namespace InhollandSSP1.Api.Messages;

public record StartImageGenerationMessage(
    Guid JobId,
    DateTimeOffset RequestedAt);
