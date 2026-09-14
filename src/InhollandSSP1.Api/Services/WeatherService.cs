using System.Text.Json;
using InhollandSSP1.Api.Dtos;
using InhollandSSP1.Api.Models;

namespace InhollandSSP1.Api.Services;

public class WeatherService(HttpClient httpClient) : IWeatherService
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<IReadOnlyList<WeatherStation>> GetStationsAsync()
    {
        var response = await httpClient.GetAsync("feed/json");

        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync();

        var weatherData = await JsonSerializer
            .DeserializeAsync<BuienradarResponse>(stream, _jsonOptions)
            ?? throw new Exception("Unable to retrieve weather data.");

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
