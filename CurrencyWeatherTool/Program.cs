public class Program
{
    public static async Task Main()
    {
        using var httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(20)
        };

        var currencyService = new CurrencyService(httpClient);
        var weatherService = new WeatherService(httpClient);

        using var cancellationSource = new CancellationTokenSource();

        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cancellationSource.Cancel();

            Console.WriteLine("\nCancellation requested...");
        };

        bool running = true;

        while (running && !cancellationSource.IsCancellationRequested)
        {
            Console.WriteLine();
            Console.WriteLine("==================================");
            Console.WriteLine("       CURRENCY & WEATHER TOOL");
            Console.WriteLine("==================================");
            Console.WriteLine("1. Currency Converter");
            Console.WriteLine("2. Weather Checker");
            Console.WriteLine("3. Exit");
            Console.WriteLine("==================================");
            Console.Write("Choose an option: ");

            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        await ConvertCurrency(
                            currencyService,
                            cancellationSource.Token);
                        break;

                    case "2":
                        await CheckWeather(
                            weatherService,
                            cancellationSource.Token);
                        break;

                    case "3":
                        running = false;
                        Console.WriteLine("Thank you for using the tool!");
                        break;

                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation cancelled.");
                running = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private static async Task ConvertCurrency(
        CurrencyService service,
        CancellationToken token)
    {
        Console.Write("\nEnter amount: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal amount)
            || amount <= 0)
        {
            Console.WriteLine("Please enter a valid positive amount.");
            return;
        }

        Console.Write("From currency (e.g. USD): ");
        string from = Console.ReadLine() ?? "";

        Console.Write("To currency (e.g. KES): ");
        string to = Console.ReadLine() ?? "";

        Console.WriteLine("\nConverting...");

        decimal result = await service.ConvertAsync(
            amount, from, to, token);

        Console.WriteLine("\n========== RESULT ==========");
        Console.WriteLine($"{amount:N2} {from.ToUpperInvariant()}");
        Console.WriteLine($"= {result:N2} {to.ToUpperInvariant()}");
        Console.WriteLine("============================");
    }

    private static async Task CheckWeather(
        WeatherService service,
        CancellationToken token)
    {
        Console.Write("\nEnter city name: ");
        string city = Console.ReadLine() ?? "";

        Console.WriteLine("\nFetching weather...");

        var weather = await service.GetWeatherAsync(city, token);

        var current = weather.Current!;

        Console.WriteLine("\n========== WEATHER ==========");
        Console.WriteLine($"Temperature: {current.Temperature_2m} °C");
        Console.WriteLine($"Feels like: {current.Apparent_temperature} °C");
        Console.WriteLine($"Humidity: {current.Relative_humidity_2m}%");
        Console.WriteLine($"Wind speed: {current.Wind_speed_10m} km/h");
        Console.WriteLine($"Conditions: {GetWeatherDescription(current.Weather_code)}");
        Console.WriteLine($"Updated: {current.Time}");
        Console.WriteLine("=============================");
    }

    private static string GetWeatherDescription(int code)
    {
        return code switch
        {
            0 => "Clear sky",
            1 => "Mainly clear",
            2 => "Partly cloudy",
            3 => "Overcast",
            45 or 48 => "Foggy",
            51 or 53 or 55 => "Drizzle",
            61 or 63 or 65 => "Rain",
            71 or 73 or 75 => "Snow",
            80 or 81 or 82 => "Rain showers",
            95 or 96 or 99 => "Thunderstorm",
            _ => "Unknown conditions"
        };
    }
}