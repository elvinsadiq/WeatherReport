using Domain.Entities;

namespace Core.Interfaces
{
    public interface IWeatherProvider
    {
        Task<WeatherObservation?> GetCurrentWeatherAsync(
            double latitude,
            double longitude,
            CancellationToken cancellationToken = default);
    }

    public sealed record WeatherObservation(
        int WeatherId,
        string Main,
        string Description,
        string Icon,
        float Temp,
        float FeelsLike,
        float TempMin,
        float TempMax,
        float Pressure,
        float Humidity,
        float SeaLevel,
        float GroundLevel,
        float WindSpeed,
        float WindDegree,
        float WindGust,
        float Clouds)
    {
        public WeatherReport ToEntity(int districtId, DateTime? recordedAtUtc = null) => new()
        {
            DistrictId = districtId,
            WeatherId = WeatherId,
            Main = Main,
            Description = Description,
            Icon = Icon,
            Temp = Temp,
            FeelsLike = FeelsLike,
            TempMin = TempMin,
            TempMax = TempMax,
            Pressure = Pressure,
            Humidity = Humidity,
            SeaLevel = SeaLevel,
            GroundLevel = GroundLevel,
            WindSpeed = WindSpeed,
            WindDegree = WindDegree,
            WindGust = WindGust,
            Clouds = Clouds,
            RecordedAtUtc = recordedAtUtc ?? DateTime.UtcNow
        };
    }
}
