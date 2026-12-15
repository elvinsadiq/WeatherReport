using Application.DistrictDetails.Commands.Request;
using Application.DistrictDetails.Queries.Response;
using Application.WeatherReportDetails.Commands.Request;
using Application.WeatherReportDetails.Queries.Response;
using Domain.Entities;

namespace Application
{
    public static class AdminMapper
    {
        public static District ToEntity(this CreateDistrictCommandRequest request) => new()
        {
            Title = request.Title,
            Latitude = request.Latitude,
            Longitude = request.Longitude
        };

        public static void ApplyTo(this UpdateDistrictCommandRequest request, District destination)
        {
            destination.Title = request.Title;
            destination.Latitude = request.Latitude;
            destination.Longitude = request.Longitude;
        }

        public static GetAllDistrictQueryResponse ToGetAllResponse(this District district) => new()
        {
            Id = district.Id,
            Title = district.Title,
            Latitude = district.Latitude,
            Longitude = district.Longitude
        };

        public static GetByIdDistrictQueryResponse ToGetByIdResponse(this District district) => new()
        {
            Id = district.Id,
            Title = district.Title,
            Latitude = district.Latitude,
            Longitude = district.Longitude
        };

        public static WeatherReport ToEntity(this CreateWeatherReportCommandRequest request) => new()
        {
            DistrictId = request.DistrictId,
            WeatherId = request.WeatherId,
            Main = request.Main,
            Description = request.Description,
            Icon = request.Icon,
            Temp = request.Temp,
            FeelsLike = request.FeelsLike,
            TempMin = request.TempMin,
            TempMax = request.TempMax,
            Pressure = request.Pressure,
            Humidity = request.Humidity,
            SeaLevel = request.SeaLevel,
            GroundLevel = request.GroundLevel,
            WindSpeed = request.WindSpeed,
            WindDegree = request.WindDegree,
            WindGust = request.WindGust,
            Clouds = request.Clouds,
            RecordedAtUtc = request.RecordedAtUtc.HasValue
                ? NormalizeUtc(request.RecordedAtUtc.Value)
                : DateTime.UtcNow
        };

        public static void ApplyTo(this UpdateWeatherReportCommandRequest request, WeatherReport destination)
        {
            destination.DistrictId = request.DistrictId;
            destination.WeatherId = request.WeatherId;
            destination.Main = request.Main;
            destination.Description = request.Description;
            destination.Icon = request.Icon;
            destination.Temp = request.Temp;
            destination.FeelsLike = request.FeelsLike;
            destination.TempMin = request.TempMin;
            destination.TempMax = request.TempMax;
            destination.Pressure = request.Pressure;
            destination.Humidity = request.Humidity;
            destination.SeaLevel = request.SeaLevel;
            destination.GroundLevel = request.GroundLevel;
            destination.WindSpeed = request.WindSpeed;
            destination.WindDegree = request.WindDegree;
            destination.WindGust = request.WindGust;
            destination.Clouds = request.Clouds;
        }

        public static GetAllWeatherReportQueryResponse ToGetAllResponse(this WeatherReport report) => new()
        {
            Id = report.Id,
            DistrictId = report.DistrictId,
            WeatherId = report.WeatherId,
            Main = report.Main,
            Description = report.Description,
            Icon = report.Icon,
            Temp = report.Temp,
            FeelsLike = report.FeelsLike,
            TempMin = report.TempMin,
            TempMax = report.TempMax,
            Pressure = report.Pressure,
            Humidity = report.Humidity,
            SeaLevel = report.SeaLevel,
            GroundLevel = report.GroundLevel,
            WindSpeed = report.WindSpeed,
            WindDegree = report.WindDegree,
            WindGust = report.WindGust,
            Clouds = report.Clouds,
            RecordedAtUtc = DateTime.SpecifyKind(report.RecordedAtUtc, DateTimeKind.Utc)
        };

        public static GetByIdWeatherReportQueryResponse ToGetByIdResponse(this WeatherReport report) => new()
        {
            Id = report.Id,
            DistrictId = report.DistrictId,
            WeatherId = report.WeatherId,
            Main = report.Main,
            Description = report.Description,
            Icon = report.Icon,
            Temp = report.Temp,
            FeelsLike = report.FeelsLike,
            TempMin = report.TempMin,
            TempMax = report.TempMax,
            Pressure = report.Pressure,
            Humidity = report.Humidity,
            SeaLevel = report.SeaLevel,
            GroundLevel = report.GroundLevel,
            WindSpeed = report.WindSpeed,
            WindDegree = report.WindDegree,
            WindGust = report.WindGust,
            Clouds = report.Clouds,
            RecordedAtUtc = DateTime.SpecifyKind(report.RecordedAtUtc, DateTimeKind.Utc)
        };

        public static DateTime NormalizeUtc(DateTime value) => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
}