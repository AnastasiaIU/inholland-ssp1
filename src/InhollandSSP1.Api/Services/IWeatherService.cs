using InhollandSSP1.Api.Models;

namespace InhollandSSP1.Api.Services;

public interface IWeatherService
{
    Task<IReadOnlyList<WeatherStation>> GetStationsAsync();
}
