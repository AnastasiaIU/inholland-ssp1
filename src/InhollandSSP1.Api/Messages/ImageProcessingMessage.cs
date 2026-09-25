namespace InhollandSSP1.Api.Messages;

public record ImageProcessingMessage(
    Guid JobId,
    int StationId,
    string StationName,
    string Region,
    double Temperature,
    DateTimeOffset Timestamp);
