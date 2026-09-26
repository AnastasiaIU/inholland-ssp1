using FluentAssertions;
using InhollandSSP1.Infrastructure.Buienradar;
using InhollandSSP1.Tests.TestDoubles;
using System.Net;
using System.Text;
using System.Text.Json;

namespace InhollandSSP1.Tests.Infrastructure.Buienradar;

public class WeatherServiceTests
{

    [Fact]
    public async Task GetStationsAsync_WhenTemperatureExists_ReturnsTemperature()
    {
        const string json = """
        {
          "actual": {
            "stationmeasurements": [
              {
                "stationid": 6275,
                "stationname": "Meetstation Arnhem",
                "regio": "Arnhem",
                "timestamp": "2026-09-26T16:40:00",
                "temperature": 18.5
              }
            ]
          }
        }
        """;

        var service = CreateService(json);

        var stations = await service.GetStationsAsync();

        var station = Assert.Single(stations);
        Assert.Equal(18.5, station.Temperature);
    }

    [Fact]
    public async Task GetStationsAsync_WhenTemperatureIsNegative_ReturnsNegativeTemperature()
    {
        const string json = """
        {
          "actual": {
            "stationmeasurements": [
              {
                "stationid": 6275,
                "stationname": "Meetstation Arnhem",
                "regio": "Arnhem",
                "timestamp": "2026-09-26T16:40:00",
                "temperature": -6.4
              }
            ]
          }
        }
        """;

        var service = CreateService(json);

        var stations = await service.GetStationsAsync();

        var station = Assert.Single(stations);
        Assert.Equal(-6.4, station.Temperature);
    }

    [Fact]
    public async Task GetStationsAsync_WhenTemperatureIsMissing_ReturnsNull()
    {
        const string json = """
        {
          "actual": {
            "stationmeasurements": [
              {
                "stationid": 6343,
                "stationname": "Meetstation Rotterdam Geulhaven",
                "regio": "Rotterdam Haven",
                "timestamp": "2026-09-26T16:40:00"
              }
            ]
          }
        }
        """;

        var service = CreateService(json);

        var stations = await service.GetStationsAsync();

        var station = Assert.Single(stations);
        Assert.Null(station.Temperature);
    }

    [Fact]
    public async Task GetStationsAsync_WhenMoreThan50StationsExist_ReturnsOnly50()
    {
        var measurements = Enumerable
            .Range(1, 60)
            .Select(index => $$"""
              {
                "stationid": {{index}},
                "stationname": "Station {{index}}",
                "regio": "Region {{index}}",
                "timestamp": "2026-09-26T16:40:00",
                "temperature": {{index}}
              }
            """);

        var json = $$"""
          {
            "actual": {
              "stationmeasurements": [
                {{string.Join(",", measurements)}}
              ]
            }
          }
        """;

        var service = CreateService(json);

        var stations = await service.GetStationsAsync();

        Assert.Equal(50, stations.Count);
        Assert.Equal(1, stations[0].StationId);
        Assert.Equal(50, stations[^1].StationId);
    }

    [Fact]
    public async Task GetStationsAsync_WithValidResponse_ReturnsWeatherStations()
    {
        // Arrange
        const string json = """
          {
            "actual": {
              "stationmeasurements": [
                {
                  "stationid": 6275,
                  "stationname": "Meetstation Arnhem",
                  "regio": "Arnhem",
                  "timestamp": "2026-09-26T16:40:00",
                  "temperature": 20.5
                },
                {
                  "stationid": 6280,
                  "stationname": "Meetstation Beek",
                  "regio": "Beek",
                  "timestamp": "2026-09-26T16:40:00",
                  "temperature": 19.2
                }
              ]
            }
          }
        """;

        var service = CreateService(json);

        // Act
        var result = await service.GetStationsAsync();

        // Assert
        result.Should().HaveCount(2);

        result[0].StationId.Should().Be(6275);
        result[0].StationName.Should().Be("Meetstation Arnhem");
        result[0].Region.Should().Be("Arnhem");
        result[0].Temperature.Should().Be(20.5);

        result[1].StationId.Should().Be(6280);
        result[1].StationName.Should().Be("Meetstation Beek");
        result[1].Region.Should().Be("Beek");
        result[1].Temperature.Should().Be(19.2);
    }

    [Fact]
    public async Task GetStationsAsync_WithEmptyStations_ReturnsEmptyList()
    {
        // Arrange
        const string json = """
          {
            "actual": {
              "stationmeasurements": []
            }
          }
        """;

        var service = CreateService(json);

        // Act
        var result = await service.GetStationsAsync();

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetStationsAsync_WithHttpError_ThrowsHttpRequestException()
    {
        // Arrange
        var service = CreateService(
            """{"error":"Internal server error"}""",
            HttpStatusCode.InternalServerError);

        // Act
        var action = () => service.GetStationsAsync();

        // Assert
        await action.Should()
            .ThrowAsync<HttpRequestException>();
    }

    [Fact]
    public async Task GetStationsAsync_WithInvalidJson_ThrowsJsonException()
    {
        // Arrange
        var service = CreateService("invalid json");

        // Act
        var action = () => service.GetStationsAsync();

        // Assert
        await action.Should()
            .ThrowAsync<JsonException>();
    }

    [Fact]
    public async Task GetStationsAsync_WithNullResponse_ThrowsInvalidOperationException()
    {
        // Arrange
        var service = CreateService("null");

        // Act
        var action = () => service.GetStationsAsync();

        // Assert
        await action.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Unable to retrieve weather data.");
    }

    private static WeatherService CreateService(
        string content,
        HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        var response = new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(
                content,
                Encoding.UTF8,
                "application/json")
        };

        var handler = new FakeHttpMessageHandler(response);

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://example.test/")
        };

        return new WeatherService(httpClient);
    }
}
