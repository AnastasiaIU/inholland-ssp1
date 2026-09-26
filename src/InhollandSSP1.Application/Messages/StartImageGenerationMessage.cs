namespace InhollandSSP1.Application.Messages;

public record StartImageGenerationMessage(
    Guid JobId,
    DateTimeOffset RequestedAt);
