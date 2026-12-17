
using System.Net;
using Xunit;

public class WeatherServiceTests
{
    [Fact]
    public async Task GetWeatherAsync_ValidCity_ReturnsWeatherData()
    {
        // Arrange
        var handler = new FakeWeatherHttpHandler();

        using var httpClient = new HttpClient(handler);

        var service = new WeatherService(httpClient);

        // Act
        var result = await service.GetWeatherAsync("Nairobi");

        // Assert
        Assert.NotNull(result.Current);
        Assert.Equal(24.5, result.Current.Temperature_2m);
        Assert.Equal(65, result.Current.Relative_humidity_2m);
    }

    [Fact]
    public async Task GetWeatherAsync_EmptyCity_ThrowsArgumentException()
    {
        // Arrange
        using var httpClient = new HttpClient();

        var service = new WeatherService(httpClient);

        // Act and Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetWeatherAsync(""));
    }

    [Fact]
    public async Task GetWeatherAsync_UnknownCity_ThrowsInvalidOperationException()
    {
        // Arrange
        var handler = new FakeWeatherHttpHandler
        {
            ReturnEmptyCity = true
        };

        using var httpClient = new HttpClient(handler);

        var service = new WeatherService(httpClient);

        // Act and Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetWeatherAsync("UnknownCity"));
    }

    [Fact]
    public async Task GetWeatherAsync_NetworkFailure_ThrowsInvalidOperationException()
    {
        // Arrange
        var handler = new FakeWeatherHttpHandler
        {
            SimulateNetworkFailure = true
        };

        using var httpClient = new HttpClient(handler);

        var service = new WeatherService(httpClient);

        // Act and Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetWeatherAsync("Nairobi"));

        Assert.Contains("Unable to connect", exception.Message);
    }

    [Fact]
    public async Task GetWeatherAsync_MissingWeatherData_ThrowsInvalidOperationException()
    {
        // Arrange
        var handler = new FakeWeatherHttpHandler
        {
            ReturnMissingWeather = true
        };

        using var httpClient = new HttpClient(handler);

        var service = new WeatherService(httpClient);

        // Act and Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetWeatherAsync("Nairobi"));
    }

    [Fact]
    public async Task GetWeatherAsync_CancelledRequest_ThrowsOperationCanceledException()
    {
        // Arrange
        var handler = new FakeWeatherHttpHandler
        {
            SimulateCancellation = true
        };

        using var httpClient = new HttpClient(handler);

        var service = new WeatherService(httpClient);

        using var cancellationSource = new CancellationTokenSource();

        // Act
        var request = service.GetWeatherAsync(
            "Nairobi", cancellationSource.Token);

        cancellationSource.Cancel();

        // Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => request);
    }
}

public class FakeWeatherHttpHandler : HttpMessageHandler
{
    public bool ReturnEmptyCity { get; set; }

    public bool SimulateNetworkFailure { get; set; }

    public bool ReturnMissingWeather { get; set; }

    public bool SimulateCancellation { get; set; }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (SimulateCancellation)
        {
            await Task.Delay(
                Timeout.Infinite,
                cancellationToken);
        }

        if (SimulateNetworkFailure)
        {
            throw new HttpRequestException("Simulated network failure.");
        }

        string url = request.RequestUri!.ToString();

        if (url.Contains("geocoding-api"))
        {
            string json = ReturnEmptyCity
                ? """{"results":[]}"""
                : """
                {
                    "results": [
                        {
                            "name": "Nairobi",
                            "country": "Kenya",
                            "latitude": -1.2864,
                            "longitude": 36.8172
                        }
                    ]
                }
                """;

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json)
            };
        }

        string weatherJson = ReturnMissingWeather
            ? "{}"
            : """
            {
                "current": {
                    "time": "2026-12-17T09:00",
                    "temperature_2m": 24.5,
                    "relative_humidity_2m": 65,
                    "apparent_temperature": 25.1,
                    "weather_code": 1,
                    "wind_speed_10m": 12.3
                }
            }
            """;

        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(weatherJson)
        };
    }
}
