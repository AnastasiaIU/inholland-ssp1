using Microsoft.AspNetCore.Mvc;
using InhollandSSP1.Services;

namespace InhollandSSP1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly IWeatherService _weatherService;

    public WeatherController(IWeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var stations = await _weatherService.GetStationsAsync();

        return Ok(stations);
    }
}
