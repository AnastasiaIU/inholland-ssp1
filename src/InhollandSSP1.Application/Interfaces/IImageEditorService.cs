using InhollandSSP1.Application.Models;

namespace InhollandSSP1.Application.Interfaces;

public interface IImageEditorService
{
    byte[] AddWeatherData(byte[] image, WeatherStation station);
}
