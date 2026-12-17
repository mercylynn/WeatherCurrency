
using System.Net;
using System.Text;
using CurrencyWeatherTool;
using Xunit;

public class CurrencyServiceTests
{
    [Fact]
    public async Task ConvertAsync_SameCurrency_ReturnsOriginalAmount()
    {
        // Arrange
        using var httpClient = new HttpClient();

        var service = new CurrencyService(httpClient);

        decimal amount = 100m;

        // Act
        decimal result = await service.ConvertAsync(
            amount, "USD", "USD");

        // Assert
        Assert.Equal(100m, result);
    }

    [Fact]
    public async Task ConvertAsync_ValidRate_ReturnsConvertedAmount()
    {
        // Arrange
        var handler = new FakeHttpMessageHandler();

        using var httpClient = new HttpClient(handler);

        var service = new CurrencyService(httpClient);

        // Act
        decimal result = await service.ConvertAsync(
            100m, "USD", "KES");

        // Assert
        Assert.Equal(12950m, result);
    }

    [Fact]
    public async Task ConvertAsync_InvalidAmount_ThrowsException()
    {
        // Arrange
        using var httpClient = new HttpClient();

        var service = new CurrencyService(httpClient);

        // Act and Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.ConvertAsync(0m, "USD", "KES"));
    }
}

// Simulates an API response without using the internet.
public class FakeHttpMessageHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var json = """
        {
            "date": "2026-12-17",
            "base": "USD",
            "quote": "KES",
            "rate": 129.50
        }
        """;

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json")
        };

        return Task.FromResult(response);
    }
}
