using Core.Interfaces;
using Core.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;

namespace Infrastructure.Weather
{
    public static class OpenWeatherServiceCollectionExtensions
    {
        public static IHttpClientBuilder AddOpenWeatherClient(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<OpenWeatherOptions>(
                configuration.GetSection(OpenWeatherOptions.SectionName));

            var clientBuilder = services
                .AddHttpClient<IWeatherProvider, OpenWeatherClient>((sp, client) =>
                {
                    var options = sp.GetRequiredService<IOptions<OpenWeatherOptions>>().Value;
                    var baseUrl = string.IsNullOrWhiteSpace(options.BaseUrl)
                        ? "https://api.openweathermap.org"
                        : options.BaseUrl;
                    client.BaseAddress = new Uri($"{baseUrl.TrimEnd('/')}/");
                    // Let the resilience pipeline enforce per-attempt timeouts instead of HttpClient.
                    client.Timeout = Timeout.InfiniteTimeSpan;
                });

            clientBuilder.AddResilienceHandler("openweather", (pipeline, context) =>
                {
                    var options = context.ServiceProvider
                        .GetRequiredService<IOptions<OpenWeatherOptions>>()
                        .Value;

                    var maxRetryAttempts = options.MaxRetryAttempts >= 0 ? options.MaxRetryAttempts : 3;
                    var retryDelayMs = options.RetryDelayMilliseconds > 0 ? options.RetryDelayMilliseconds : 500;
                    var failureRatio = options.CircuitBreakerFailureRatio is > 0 and <= 1
                        ? options.CircuitBreakerFailureRatio
                        : 0.5;
                    var minimumThroughput = options.CircuitBreakerMinimumThroughput >= 2
                        ? options.CircuitBreakerMinimumThroughput
                        : 5;
                    var samplingDurationSeconds = options.CircuitBreakerSamplingDurationSeconds > 0
                        ? options.CircuitBreakerSamplingDurationSeconds
                        : 30;
                    var breakDurationSeconds = options.CircuitBreakerBreakDurationSeconds > 0
                        ? options.CircuitBreakerBreakDurationSeconds
                        : 30;
                    var requestTimeoutSeconds = options.RequestTimeoutSeconds > 0
                        ? options.RequestTimeoutSeconds
                        : 15;

                    if (maxRetryAttempts > 0)
                    {
                        pipeline.AddRetry(new HttpRetryStrategyOptions
                        {
                            MaxRetryAttempts = maxRetryAttempts,
                            Delay = TimeSpan.FromMilliseconds(retryDelayMs),
                            BackoffType = DelayBackoffType.Exponential,
                            UseJitter = true
                        });
                    }

                    pipeline.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
                    {
                        FailureRatio = failureRatio,
                        MinimumThroughput = minimumThroughput,
                        SamplingDuration = TimeSpan.FromSeconds(samplingDurationSeconds),
                        BreakDuration = TimeSpan.FromSeconds(breakDurationSeconds)
                    });

                    pipeline.AddTimeout(new HttpTimeoutStrategyOptions
                    {
                        Timeout = TimeSpan.FromSeconds(requestTimeoutSeconds)
                    });
                });

            return clientBuilder;
        }
    }
}
