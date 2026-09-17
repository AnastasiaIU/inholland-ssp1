using FluentAssertions;
using InhollandSSP1.Api.Controllers;
using InhollandSSP1.Api.Models;
using InhollandSSP1.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace InhollandSSP1.Tests.Controllers;

public class WeatherControllerTests
{
    private readonly Mock<IWeatherService> _mockWeatherService;
    private readonly WeatherController _controller;

    public WeatherControllerTests()
    {
        _mockWeatherService = new Mock<IWeatherService>();
        _controller = new WeatherController(_mockWeatherService.Object);
    }

    [Fact]
    public async Task Get_WithValidStations_ReturnsOkWithStations()
    {
        // Arrange
        var stations = new List<WeatherStation>
        {
            new()
            {
                StationId = 6275,
                StationName = "Meetstation Arnhem",
                Region = "Arnhem",
                Timestamp = DateTimeOffset.Now,
                Temperature = 20.5
            },
            new()
            {
                StationId = 6280,
                StationName = "Meetstation Beek",
                Region = "Beek",
                Timestamp = DateTimeOffset.Now,
                Temperature = 19.2
            }
        };

        _mockWeatherService
            .Setup(s => s.GetStationsAsync())
            .ReturnsAsync(stations);

        // Act
        var result = await _controller.Get();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = (OkObjectResult)result;
        okResult.Value.Should().BeEquivalentTo(stations);
        okResult.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task Get_WithEmptyStations_ReturnsOkWithEmptyList()
    {
        // Arrange
        var emptyStations = new List<WeatherStation>();

        _mockWeatherService
            .Setup(s => s.GetStationsAsync())
            .ReturnsAsync(emptyStations);

        // Act
        var result = await _controller.Get();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = (OkObjectResult)result;
        var returnedStations = okResult.Value as List<WeatherStation>;
        returnedStations.Should().BeEmpty();
    }

    [Fact]
    public async Task Get_WithSingleStation_ReturnsOkWithStation()
    {
        // Arrange
        var stations = new List<WeatherStation>
        {
            new()
            {
                StationId = 6275,
                StationName = "Meetstation Arnhem",
                Region = "Arnhem",
                Timestamp = DateTimeOffset.Now,
                Temperature = 20.5
            }
        };

        _mockWeatherService
            .Setup(s => s.GetStationsAsync())
            .ReturnsAsync(stations);

        // Act
        var result = await _controller.Get();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = (OkObjectResult)result;
        var returnedStations = okResult.Value as List<WeatherStation>;
        returnedStations.Should().HaveCount(1);
    }

    [Fact]
    public async Task Get_WithManyStations_ReturnsAllStations()
    {
        // Arrange
        var stations = new List<WeatherStation>();
        for (int i = 0; i < 50; i++)
        {
            stations.Add(new WeatherStation
            {
                StationId = 6000 + i,
                StationName = $"Station {i}",
                Region = $"Region {i}",
                Timestamp = DateTimeOffset.Now,
                Temperature = 15.0 + i
            });
        }

        _mockWeatherService
            .Setup(s => s.GetStationsAsync())
            .ReturnsAsync(stations);

        // Act
        var result = await _controller.Get();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = (OkObjectResult)result;
        var returnedStations = okResult.Value as List<WeatherStation>;
        returnedStations.Should().HaveCount(50);
    }

    [Fact]
    public async Task Get_WithServiceException_ThrowsException()
    {
        // Arrange
        _mockWeatherService
            .Setup(s => s.GetStationsAsync())
            .ThrowsAsync(new HttpRequestException("API Error"));

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(() => _controller.Get());
    }

    [Fact]
    public async Task Get_CallsServiceOnce()
    {
        // Arrange
        _mockWeatherService
            .Setup(s => s.GetStationsAsync())
            .ReturnsAsync(new List<WeatherStation>());

        // Act
        await _controller.Get();

        // Assert
        _mockWeatherService.Verify(s => s.GetStationsAsync(), Times.Once);
    }

    [Fact]
    public async Task Get_WithOutOfOrderTemperatures_ReturnsUnsorted()
    {
        // Arrange
        var stations = new List<WeatherStation>
        {
            new() { StationId = 1, StationName = "A", Region = "RA", Timestamp = DateTimeOffset.Now, Temperature = 25.0 },
            new() { StationId = 2, StationName = "B", Region = "RB", Timestamp = DateTimeOffset.Now, Temperature = 10.0 },
            new() { StationId = 3, StationName = "C", Region = "RC", Timestamp = DateTimeOffset.Now, Temperature = 20.0 }
        };

        _mockWeatherService
            .Setup(s => s.GetStationsAsync())
            .ReturnsAsync(stations);

        // Act
        var result = await _controller.Get();

        // Assert
        var okResult = (OkObjectResult)result;
        var returnedStations = okResult.Value as List<WeatherStation>;
        returnedStations![0].Temperature.Should().Be(25.0);
        returnedStations![1].Temperature.Should().Be(10.0);
        returnedStations![2].Temperature.Should().Be(20.0);
    }

    [Fact]
    public async Task Get_ReturnsExactDataFromService()
    {
        // Arrange
        var stations = new List<WeatherStation>
        {
            new()
            {
                StationId = 6275,
                StationName = "Meetstation Arnhem",
                Region = "Arnhem",
                Timestamp = new DateTimeOffset(2024, 1, 1, 12, 0, 0, TimeSpan.Zero),
                Temperature = 20.5
            }
        };

        _mockWeatherService
            .Setup(s => s.GetStationsAsync())
            .ReturnsAsync(stations);

        // Act
        var result = await _controller.Get();

        // Assert
        var okResult = (OkObjectResult)result;
        var returnedStations = okResult.Value as List<WeatherStation>;
        returnedStations![0].StationId.Should().Be(6275);
        returnedStations![0].StationName.Should().Be("Meetstation Arnhem");
        returnedStations![0].Region.Should().Be("Arnhem");
        returnedStations![0].Temperature.Should().Be(20.5);
    }

    [Fact]
    public async Task Get_WithNullStationList_ReturnsNull()
    {
        // Arrange
        _mockWeatherService
            .Setup(s => s.GetStationsAsync())
            .ReturnsAsync((List<WeatherStation>)null!);

        // Act
        var result = await _controller.Get();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = (OkObjectResult)result;
        okResult.Value.Should().BeNull();
    }
}
