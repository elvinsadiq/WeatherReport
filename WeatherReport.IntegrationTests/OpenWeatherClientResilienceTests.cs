using System.Net;
using System.Text;
using Core.Interfaces;
using Infrastructure.Weather;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly.CircuitBreaker;

namespace WeatherReport.IntegrationTests;

public sealed class OpenWeatherClientResilienceTests
{
    private const string ValidPayload = """
        {
          "weather": [{ "id": 800, "main": "Clear", "description": "clear sky", "icon": "01d" }],
          "main": { "temp": 295.15, "feels_like": 294.5, "temp_min": 293.0, "temp_max": 297.0, "pressure": 1013, "humidity": 52, "sea_level": 1013, "grnd_level": 1010 },
          "wind": { "speed": 3.2, "deg": 180, "gust": 5.1 },
          "clouds": { "all": 10 }
        }
        """;

    [Fact]
    public async Task Retries_transient_503_and_returns_observation_on_recovery()
    {
        var attempts = 0;
        var handler = new StubHttpMessageHandler((_, _) =>
        {
            attempts++;
            if (attempts < 3)
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
            }

            return Task.FromResult(CreateJsonResponse(ValidPayload));
        });

        using var provider = BuildServiceProvider(handler, maxRetryAttempts: 3);
        var client = provider.GetRequiredService<IWeatherProvider>();

        var observation = await client.GetCurrentWeatherAsync(40.4093, 49.8671, TestContext.Current.CancellationToken);

        Assert.Equal(3, attempts);
        Assert.NotNull(observation);
        Assert.Equal(800, observation.WeatherId);
        Assert.Equal("Clear", observation.Main);
        Assert.Equal(295.15f, observation.Temp);
    }

    [Fact]
    public async Task Does_not_retry_permanent_400_response()
    {
        var attempts = 0;
        var handler = new StubHttpMessageHandler((_, _) =>
        {
            attempts++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest));
        });

        using var provider = BuildServiceProvider(handler, maxRetryAttempts: 3);
        var client = provider.GetRequiredService<IWeatherProvider>();

        var observation = await client.GetCurrentWeatherAsync(40.4093, 49.8671, TestContext.Current.CancellationToken);

        Assert.Equal(1, attempts);
        Assert.Null(observation);
    }

    [Fact]
    public async Task Opens_circuit_after_consecutive_server_errors()
    {
        var attempts = 0;
        var handler = new StubHttpMessageHandler((_, _) =>
        {
            attempts++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError));
        });

        using var provider = BuildServiceProvider(handler, maxRetryAttempts: 1, minimumThroughput: 2, failureRatio: 1.0);
        var client = provider.GetRequiredService<IWeatherProvider>();

        var firstResult = await client.GetCurrentWeatherAsync(40.4093, 49.8671, TestContext.Current.CancellationToken);
        var attemptsAfterTrip = attempts;

        Assert.Null(firstResult);
        Assert.Equal(2, attemptsAfterTrip);

        await Assert.ThrowsAsync<BrokenCircuitException>(() =>
            client.GetCurrentWeatherAsync(40.4093, 49.8671, TestContext.Current.CancellationToken));
        Assert.Equal(attemptsAfterTrip, attempts);
    }

    private static ServiceProvider BuildServiceProvider(
        HttpMessageHandler handler,
        int maxRetryAttempts,
        int minimumThroughput = 5,
        double failureRatio = 0.5)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["OpenWeather:BaseUrl"] = "https://weather.test",
                ["OpenWeather:ApiKey"] = "test-key",
                ["OpenWeather:RequestTimeoutSeconds"] = "2",
                ["OpenWeather:MaxRetryAttempts"] = maxRetryAttempts.ToString(),
                ["OpenWeather:RetryDelayMilliseconds"] = "10",
                ["OpenWeather:CircuitBreakerFailureRatio"] = failureRatio.ToString(System.Globalization.CultureInfo.InvariantCulture),
                ["OpenWeather:CircuitBreakerMinimumThroughput"] = minimumThroughput.ToString(),
                ["OpenWeather:CircuitBreakerSamplingDurationSeconds"] = "5",
                ["OpenWeather:CircuitBreakerBreakDurationSeconds"] = "5"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddOpenWeatherClient(config)
            .ConfigurePrimaryHttpMessageHandler(() => handler);

        return services.BuildServiceProvider();
    }

    private static HttpResponseMessage CreateJsonResponse(string json) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

    private sealed class StubHttpMessageHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            handler(request, cancellationToken);
    }
}
