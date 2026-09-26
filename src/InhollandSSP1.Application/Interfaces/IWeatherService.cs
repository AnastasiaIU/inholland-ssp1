using InhollandSSP1.Application.Models;

namespace InhollandSSP1.Application.Interfaces;

public interface IWeatherService
{
    Task<IReadOnlyList<WeatherStation>> GetStationsAsync(
        CancellationToken cancellationToken = default);
}
