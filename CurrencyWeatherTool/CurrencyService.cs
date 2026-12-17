using System.Net.Http.Json;

public class CurrencyService
{
    private readonly HttpClient _httpClient;

    public CurrencyService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<decimal> ConvertAsync(
        decimal amount,
        string fromCurrency,
        string toCurrency,
        CancellationToken cancellationToken = default)
    {
        if (amount <= 0)
            throw new ArgumentException(
                "Amount must be greater than zero.");

        fromCurrency = fromCurrency.Trim().ToUpperInvariant();
        toCurrency = toCurrency.Trim().ToUpperInvariant();

        if (fromCurrency == toCurrency)
            return amount;

        string url =
            $"https://api.frankfurter.dev/v2/rate/{Uri.EscapeDataString(fromCurrency)}/{Uri.EscapeDataString(toCurrency)}";

        try
        {
            var result = await _httpClient.GetFromJsonAsync<CurrencyRate>(
                url, cancellationToken);

            if (result == null)
                throw new InvalidOperationException(
                    "No exchange rate was returned.");

            return amount * result.Rate;
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException(
                "Unable to retrieve exchange rates. Check your internet connection.",
                ex);
        }
        catch (TaskCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException(
                "Currency request timed out.");
        }
    }
}