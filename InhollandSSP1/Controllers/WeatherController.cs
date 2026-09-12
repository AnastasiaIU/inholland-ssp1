using Microsoft.AspNetCore.Mvc;
using InhollandSSP1.Services;

namespace InhollandSSP1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController(
    IWeatherService weatherService
    ) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var stations = await weatherService.GetStationsAsync();

        return Ok(stations);
    }
}
