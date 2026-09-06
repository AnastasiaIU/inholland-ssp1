using System.Text.Json;
using InhollandSSP1.Dtos.Buienradar;
using InhollandSSP1.Models;
using InhollandSSP1.Configuration;
using Microsoft.Extensions.Options;

namespace InhollandSSP1.Services;

public class WeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly BuienradarOptions _options;

    public WeatherService(
        HttpClient httpClient,
        IOptions<BuienradarOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<IReadOnlyList<WeatherStation>> GetStationsAsync()
    {
        var response = await _httpClient.GetAsync(_options.BaseUrl);

        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync();

        var weatherData = await JsonSerializer.DeserializeAsync<BuienradarResponse>(
            stream,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (weatherData is null)
        {
            return Array.Empty<WeatherStation>();
        }

        return weatherData.Actual.StationMeasurements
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
