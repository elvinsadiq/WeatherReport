using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Core.Options;
using Domain.Entities;
using Domain.IRepositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Core.Helpers
{
    public sealed class WeatherReportService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly OpenWeatherOptions _options;
        private readonly ILogger<WeatherReportService> _logger;

        public WeatherReportService(
            IServiceScopeFactory scopeFactory,
            IHttpClientFactory httpClientFactory,
            IOptions<OpenWeatherOptions> options,
            ILogger<WeatherReportService> logger)
        {
            _scopeFactory = scopeFactory;
            _httpClientFactory = httpClientFactory;
            _options = options.Value;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (string.IsNullOrWhiteSpace(_options.ApiKey))
            {
                _logger.LogWarning("OpenWeather API key is not configured; background polling is disabled.");
                return;
            }

            var intervalMinutes = _options.PollIntervalMinutes > 0 ? _options.PollIntervalMinutes : 180;
            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(intervalMinutes));

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    if (!await timer.WaitForNextTickAsync(stoppingToken))
                    {
                        break;
                    }

                    await PollDistrictsAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Weather polling cycle failed.");
                }
            }
        }

        private async Task PollDistrictsAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var districtRepository = scope.ServiceProvider.GetRequiredService<IDistrictRepository>();
            var weatherReportRepository = scope.ServiceProvider.GetRequiredService<IWeatherReportRepository>();

            var districts = districtRepository.GetAll(_ => true).ToList();
            if (districts.Count == 0)
            {
                return;
            }

            var client = _httpClientFactory.CreateClient(nameof(WeatherReportService));
            client.Timeout = TimeSpan.FromSeconds(_options.RequestTimeoutSeconds > 0 ? _options.RequestTimeoutSeconds : 15);
            var baseUrl = _options.BaseUrl.TrimEnd('/');

            foreach (var district in districts)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var url = $"{baseUrl}/data/2.5/weather?lat={district.Latitude}&lon={district.Longitude}&appid={_options.ApiKey}";
                using var response = await client.GetAsync(url, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning(
                        "OpenWeather request failed for district {DistrictId} ({DistrictTitle}) with status {StatusCode}.",
                        district.Id,
                        district.Title,
                        (int)response.StatusCode);
                    continue;
                }

                var weatherData = await response.Content.ReadFromJsonAsync<WeatherApiDto>(cancellationToken: cancellationToken);
                if (weatherData?.Weather is not { Length: > 0 } || weatherData.Main is null)
                {
                    _logger.LogWarning("OpenWeather returned an incomplete payload for district {DistrictId}.", district.Id);
                    continue;
                }

                var condition = weatherData.Weather[0];
                var weatherReport = new WeatherReport
                {
                    DistrictId = district.Id,
                    WeatherId = condition.Id,
                    Main = condition.Main,
                    Description = condition.Description,
                    Icon = condition.Icon,
                    Temp = weatherData.Main.Temp,
                    FeelsLike = weatherData.Main.FeelsLike,
                    TempMin = weatherData.Main.TempMin,
                    TempMax = weatherData.Main.TempMax,
                    Pressure = weatherData.Main.Pressure,
                    Humidity = weatherData.Main.Humidity,
                    SeaLevel = weatherData.Main.SeaLevel,
                    GroundLevel = weatherData.Main.GroundLevel,
                    WindSpeed = weatherData.Wind?.Speed ?? 0,
                    WindDegree = weatherData.Wind?.Deg ?? 0,
                    WindGust = weatherData.Wind?.Gust ?? 0,
                    Clouds = weatherData.Clouds?.All ?? 0
                };

                await weatherReportRepository.AddAsync(weatherReport);
                await weatherReportRepository.CommitAsync();
            }
        }
    }

    public sealed class WeatherApiDto
    {
        public Coord? Coord { get; set; }
        public Weather[] Weather { get; set; } = Array.Empty<Weather>();
        public string Base { get; set; } = string.Empty;
        public Main? Main { get; set; }
        public int Visibility { get; set; }
        public Wind? Wind { get; set; }
        public Clouds? Clouds { get; set; }
        public long Dt { get; set; }
        public Sys? Sys { get; set; }
        public int Timezone { get; set; }
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Cod { get; set; }
    }

    public sealed class Coord
    {
        public float Lon { get; set; }
        public float Lat { get; set; }
    }

    public sealed class Weather
    {
        public int Id { get; set; }
        public string Main { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
    }

    public sealed class Main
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

    public sealed class Wind
    {
        public float Speed { get; set; }
        public float Deg { get; set; }
        public float Gust { get; set; }
    }

    public sealed class Clouds
    {
        public int All { get; set; }
    }

    public sealed class Sys
    {
        public string Country { get; set; } = string.Empty;
        public long Sunrise { get; set; }
        public long Sunset { get; set; }
    }
}
