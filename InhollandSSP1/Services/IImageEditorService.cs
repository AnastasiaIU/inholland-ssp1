using InhollandSSP1.Models;

namespace InhollandSSP1.Services;

public interface IImageEditorService
{
    Task<byte[]> AddWeatherDataAsync(byte[] image, WeatherStation station);
}
