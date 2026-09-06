using InhollandSSP1.Models;

namespace InhollandSSP1.Services;

public interface IWeatherService
{
    Task<IReadOnlyList<WeatherStation>> GetStationsAsync();
}
