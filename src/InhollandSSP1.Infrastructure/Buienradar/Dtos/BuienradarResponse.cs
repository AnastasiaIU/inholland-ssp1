using System.Text.Json.Serialization;

namespace InhollandSSP1.Infrastructure.Buienradar.Dtos;

public class BuienradarResponse
{
    [JsonPropertyName("actual")]
    public ActualWeather ActualWeather { get; set; } = new();
}

public class ActualWeather
{
    [JsonPropertyName("stationmeasurements")]
    public List<StationMeasurement> StationMeasurements { get; set; } = [];
}

public class StationMeasurement
{
    [JsonPropertyName("stationid")]
    public int StationId { get; set; }

    [JsonPropertyName("stationname")]
    public string StationName { get; set; } = string.Empty;

    [JsonPropertyName("regio")]
    public string Region { get; set; } = string.Empty;

    [JsonPropertyName("timestamp")]
    public DateTimeOffset Timestamp { get; set; }

    [JsonPropertyName("temperature")]
    public double? Temperature { get; set; }
}
