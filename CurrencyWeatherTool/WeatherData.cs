public class WeatherData
{
    public CurrentWeather? Current { get; set; }
}

public class CurrentWeather
{
    public string Time { get; set; } = "";

    public double Temperature_2m { get; set; }

    public double Relative_humidity_2m { get; set; }

    public double Apparent_temperature { get; set; }

    public int Weather_code { get; set; }

    public double Wind_speed_10m { get; set; }
}

public class GeocodingResponse
{
    public List<CityResult>? Results { get; set; }
}

public class CityResult
{
    public string Name { get; set; } = "";

    public string Country { get; set; } = "";

    public double Latitude { get; set; }

    public double Longitude { get; set; }
}