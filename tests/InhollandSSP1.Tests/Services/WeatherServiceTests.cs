using System.Net;
using System.Text.Json;
using FluentAssertions;
using InhollandSSP1.Api.Dtos;
using InhollandSSP1.Api.Services;
using Moq;
using Moq.Protected;

namespace InhollandSSP1.Tests.Services;

public class WeatherServiceTests
{
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly HttpClient _httpClient;

    public WeatherServiceTests()
    {
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_mockHttpMessageHandler.Object)
        {
            BaseAddress = new Uri("https://example.nl/")
        };
    }

    [Fact]
    public async Task GetStationsAsync_WithValidResponse_ReturnsWeatherStations()
    {
        // Arrange
        var mockResponse = new BuienradarResponse
        {
            ActualWeather = new ActualWeather
            {
                StationMeasurements = new List<StationMeasurement>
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
                }
            }
        };

        var jsonResponse = JsonSerializer.Serialize(mockResponse);

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(jsonResponse, System.Text.Encoding.UTF8, "application/json")
            });

        var service = new WeatherService(_httpClient);

        // Act
        var result = await service.GetStationsAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result[0].StationName.Should().Be("Meetstation Arnhem");
        result[0].Temperature.Should().Be(20.5);
        result[1].StationName.Should().Be("Meetstation Beek");
        result[1].Temperature.Should().Be(19.2);
    }

    [Fact]
    public async Task GetStationsAsync_WithMoreThan50Stations_Returns50Stations()
    {
        // Arrange
        var measurements = new List<StationMeasurement>();
        for (int i = 0; i < 75; i++)
        {
            measurements.Add(new StationMeasurement
            {
                StationId = 6000 + i,
                StationName = $"Station {i}",
                Region = $"Region {i}",
                Timestamp = DateTimeOffset.Now,
                Temperature = i
            });
        }

        var mockResponse = new BuienradarResponse
        {
            ActualWeather = new ActualWeather
            {
                StationMeasurements = measurements
            }
        };

        var jsonResponse = JsonSerializer.Serialize(mockResponse);

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(jsonResponse, System.Text.Encoding.UTF8, "application/json")
            });

        var service = new WeatherService(_httpClient);

        // Act
        var result = await service.GetStationsAsync();

        // Assert
        result.Should().HaveCount(50);
    }

    [Fact]
    public async Task GetStationsAsync_WithEmptyStations_ReturnsEmptyList()
    {
        // Arrange
        var mockResponse = new BuienradarResponse
        {
            ActualWeather = new ActualWeather
            {
                StationMeasurements = []
            }
        };

        var jsonResponse = JsonSerializer.Serialize(mockResponse);

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(jsonResponse, System.Text.Encoding.UTF8, "application/json")
            });

        var service = new WeatherService(_httpClient);

        // Act
        var result = await service.GetStationsAsync();

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetStationsAsync_WithHttpError_ThrowsException()
    {
        // Arrange
        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.InternalServerError
            });

        var service = new WeatherService(_httpClient);

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(() => service.GetStationsAsync());
    }

    [Fact]
    public async Task GetStationsAsync_WithInvalidJson_ThrowsJsonException()
    {
        // Arrange
        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("invalid json", System.Text.Encoding.UTF8, "application/json")
            });

        var service = new WeatherService(_httpClient);

        // Act & Assert
        await Assert.ThrowsAsync<JsonException>(() => service.GetStationsAsync());
    }

    [Fact]
    public async Task GetStationsAsync_WithNullResponse_ThrowsException()
    {
        // Arrange
        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("null", System.Text.Encoding.UTF8, "application/json")
            });

        var service = new WeatherService(_httpClient);

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => service.GetStationsAsync());
    }

    [Fact]
    public async Task GetStationsAsync_WithCasInsensitiveJson_ReturnsWeatherStations()
    {
        // Arrange
        var jsonResponse = @"{
            ""ACTUAL"": {
                ""STATIONMEASUREMENTS"": [
                    {
                        ""STATIONID"": 6275,
                        ""STATIONNAME"": ""Meetstation Arnhem"",
                        ""REGIO"": ""Arnhem"",
                        ""TIMESTAMP"": ""2024-01-01T12:00:00Z"",
                        ""TEMPERATURE"": 20.5
                    }
                ]
            }
        }";

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(jsonResponse, System.Text.Encoding.UTF8, "application/json")
            });

        var service = new WeatherService(_httpClient);

        // Act
        var result = await service.GetStationsAsync();

        // Assert
        result.Should().NotBeEmpty();
        result[0].StationName.Should().Be("Meetstation Arnhem");
    }
}
