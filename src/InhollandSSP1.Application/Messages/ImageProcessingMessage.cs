namespace InhollandSSP1.Application.Messages;

public record ImageProcessingMessage(
    Guid JobId,
    int StationId,
    string StationName,
    string Region,
    double? Temperature,
    DateTimeOffset Timestamp);
