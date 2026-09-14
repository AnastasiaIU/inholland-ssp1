using InhollandSSP1.Api.Models;

namespace InhollandSSP1.Api.Services;

public interface IImageEditorService
{
    Task<byte[]> AddWeatherDataAsync(byte[] image, WeatherStation station);
}
