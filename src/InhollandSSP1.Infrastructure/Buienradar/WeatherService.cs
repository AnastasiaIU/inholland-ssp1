using System.Text.Json;
using InhollandSSP1.Infrastructure.Buienradar.Dtos;
using InhollandSSP1.Application.Models;
using InhollandSSP1.Application.Interfaces;

namespace InhollandSSP1.Infrastructure.Buienradar;

public class WeatherService(HttpClient httpClient) : IWeatherService
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<IReadOnlyList<WeatherStation>> GetStationsAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            "feed/json",
            cancellationToken);

        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(
            cancellationToken);

        var weatherData = await JsonSerializer
            .DeserializeAsync<BuienradarResponse>(
                stream,
                _jsonOptions,
                cancellationToken)
            ?? throw new InvalidOperationException(
                "Unable to retrieve weather data.");

        return weatherData.ActualWeather.StationMeasurements
            .Select(station => new WeatherStation
            {
                StationId = station.StationId,
                StationName = station.StationName,
                Region = station.Region,
                Timestamp = station.Timestamp,
                Temperature = station.Temperature
            })
            .Take(50)
            .ToList();
    }
}
