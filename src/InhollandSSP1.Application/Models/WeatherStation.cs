namespace InhollandSSP1.Application.Models;

public class WeatherStation
{
    public int StationId { get; set; }

    public string StationName { get; set; } = string.Empty;

    public string Region { get; set; } = string.Empty;

    public DateTimeOffset Timestamp { get; set; }

    public double? Temperature { get; set; }
}
