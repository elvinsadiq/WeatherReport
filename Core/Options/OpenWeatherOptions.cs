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
    }
}
