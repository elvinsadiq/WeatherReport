using System.Collections.Concurrent;
using System.Globalization;
using Core.Interfaces;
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
        private readonly OpenWeatherOptions _options;
        private readonly ILogger<WeatherReportService> _logger;

        public WeatherReportService(
            IServiceScopeFactory scopeFactory,
            IOptions<OpenWeatherOptions> options,
            ILogger<WeatherReportService> logger)
        {
            _scopeFactory = scopeFactory;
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
            var weatherProvider = scope.ServiceProvider.GetRequiredService<IWeatherProvider>();

            var districts = await districtRepository.GetAllAsync(cancellationToken);
            if (districts.Count == 0)
            {
                return;
            }

            var maxConcurrency = _options.MaxConcurrency > 0 ? Math.Min(_options.MaxConcurrency, 32) : 4;
            ConcurrentBag<WeatherReport> reports = new();

            await Parallel.ForEachAsync(
                districts,
                new ParallelOptions
                {
                    MaxDegreeOfParallelism = maxConcurrency,
                    CancellationToken = cancellationToken
                },
                async (district, ct) =>
                {
                    if (!double.TryParse(district.Latitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var latitude) ||
                        !double.TryParse(district.Longitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var longitude))
                    {
                        _logger.LogWarning(
                            "Skipping district {DistrictId} ({DistrictTitle}) due to invalid coordinates.",
                            district.Id,
                            district.Title);
                        return;
                    }

                    try
                    {
                        var observation = await weatherProvider.GetCurrentWeatherAsync(latitude, longitude, ct);
                        if (observation is not null)
                        {
                            reports.Add(observation.ToEntity(district.Id));
                        }
                    }
                    catch (OperationCanceledException) when (ct.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(
                            ex,
                            "Failed to poll weather for district {DistrictId} ({DistrictTitle}).",
                            district.Id,
                            district.Title);
                    }
                });

            if (reports.IsEmpty)
            {
                return;
            }

            // EF Core DbContext is not thread-safe; stage and persist collected entities sequentially.
            foreach (var report in reports)
            {
                await weatherReportRepository.AddAsync(report, cancellationToken);
            }

            await weatherReportRepository.SaveChangesAsync(cancellationToken);
        }
    }
}
