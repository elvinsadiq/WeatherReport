namespace Core.Options
{
    public sealed class OpenWeatherOptions
    {
        public const string SectionName = "OpenWeather";

        public string BaseUrl { get; init; } = "https://api.openweathermap.org";
        public string ApiKey { get; init; } = string.Empty;
        public int PollIntervalMinutes { get; init; } = 180;
        public int RequestTimeoutSeconds { get; init; } = 15;
        public int MaxConcurrency { get; init; } = 4;
        public int MaxRetryAttempts { get; init; } = 3;
        public int RetryDelayMilliseconds { get; init; } = 500;
        public double CircuitBreakerFailureRatio { get; init; } = 0.5;
        public int CircuitBreakerMinimumThroughput { get; init; } = 5;
        public int CircuitBreakerSamplingDurationSeconds { get; init; } = 30;
        public int CircuitBreakerBreakDurationSeconds { get; init; } = 30;
    }
}
