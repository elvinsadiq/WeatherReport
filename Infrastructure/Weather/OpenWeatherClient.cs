using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Core.Interfaces;
using Core.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Weather
{
    public sealed class OpenWeatherClient : IWeatherProvider
    {
        private readonly HttpClient _httpClient;
        private readonly OpenWeatherOptions _options;
        private readonly ILogger<OpenWeatherClient> _logger;

        public OpenWeatherClient(
            HttpClient httpClient,
            IOptions<OpenWeatherOptions> options,
            ILogger<OpenWeatherClient> logger)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _logger = logger;
        }

        public async Task<WeatherObservation?> GetCurrentWeatherAsync(
            double latitude,
            double longitude,
            CancellationToken cancellationToken = default)
        {
            var requestUri = $"data/2.5/weather?lat={latitude}&lon={longitude}&appid={_options.ApiKey}";
            using var response = await _httpClient.GetAsync(requestUri, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "OpenWeather request failed for coordinates ({Latitude}, {Longitude}) with status {StatusCode}.",
                    latitude,
                    longitude,
                    (int)response.StatusCode);
                return null;
            }

            var payload = await response.Content.ReadFromJsonAsync<OpenWeatherResponse>(cancellationToken: cancellationToken);
            if (payload?.Weather is not { Length: > 0 } || payload.Main is null)
            {
                _logger.LogWarning(
                    "OpenWeather returned an incomplete payload for coordinates ({Latitude}, {Longitude}).",
                    latitude,
                    longitude);
                return null;
            }

            var condition = payload.Weather[0];
            return new WeatherObservation(
                WeatherId: condition.Id,
                Main: condition.Main,
                Description: condition.Description,
                Icon: condition.Icon,
                Temp: payload.Main.Temp,
                FeelsLike: payload.Main.FeelsLike,
                TempMin: payload.Main.TempMin,
                TempMax: payload.Main.TempMax,
                Pressure: payload.Main.Pressure,
                Humidity: payload.Main.Humidity,
                SeaLevel: payload.Main.SeaLevel,
                GroundLevel: payload.Main.GroundLevel,
                WindSpeed: payload.Wind?.Speed ?? 0,
                WindDegree: payload.Wind?.Deg ?? 0,
                WindGust: payload.Wind?.Gust ?? 0,
                Clouds: payload.Clouds?.All ?? 0);
        }

        private sealed class OpenWeatherResponse
        {
            public WeatherConditionDto[] Weather { get; set; } = Array.Empty<WeatherConditionDto>();
            public MainMetricsDto? Main { get; set; }
            public WindDto? Wind { get; set; }
            public CloudsDto? Clouds { get; set; }
        }

        private sealed class WeatherConditionDto
        {
            public int Id { get; set; }
            public string Main { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public string Icon { get; set; } = string.Empty;
        }

        private sealed class MainMetricsDto
        {
            public float Temp { get; set; }
            [JsonPropertyName("feels_like")]
            public float FeelsLike { get; set; }
            [JsonPropertyName("temp_min")]
            public float TempMin { get; set; }
            [JsonPropertyName("temp_max")]
            public float TempMax { get; set; }
            public float Pressure { get; set; }
            public float Humidity { get; set; }
            [JsonPropertyName("sea_level")]
            public float SeaLevel { get; set; }
            [JsonPropertyName("grnd_level")]
            public float GroundLevel { get; set; }
        }

        private sealed class WindDto
        {
            public float Speed { get; set; }
            public float Deg { get; set; }
            public float Gust { get; set; }
        }

        private sealed class CloudsDto
        {
            public int All { get; set; }
        }
    }
}
