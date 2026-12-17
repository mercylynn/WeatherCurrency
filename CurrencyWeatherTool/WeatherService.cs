using System.Net.Http.Json;

public class WeatherService
{
    private readonly HttpClient _httpClient;

    public WeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<WeatherData> GetWeatherAsync(
        string city,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be empty.");

        try
        {
            string cityUrl =
                $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(city)}&count=1&language=en&format=json";

            var location =
                await _httpClient.GetFromJsonAsync<GeocodingResponse>(
                    cityUrl, cancellationToken);

            var cityResult = location?.Results?.FirstOrDefault();

            if (cityResult == null)
                throw new InvalidOperationException(
                    "City not found. Please check the city name.");

            string weatherUrl =
                $"https://api.open-meteo.com/v1/forecast?latitude={cityResult.Latitude}&longitude={cityResult.Longitude}&current=temperature_2m,relative_humidity_2m,apparent_temperature,weather_code,wind_speed_10m&timezone=auto";

            var weather =
                await _httpClient.GetFromJsonAsync<WeatherData>(
                    weatherUrl, cancellationToken);

            if (weather?.Current == null)
                throw new InvalidOperationException(
                    "Weather information is unavailable.");

            return weather;
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException(
                "Unable to connect to the weather service.",
                ex);
        }
        catch (TaskCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException(
                "Weather request timed out.");
        }
    }
}