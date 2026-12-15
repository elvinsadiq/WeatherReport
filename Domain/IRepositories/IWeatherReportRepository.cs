using Domain.Common;
using Domain.Entities;

namespace Domain.IRepositories
{
    public sealed record WeatherReportQueryFilter(
        int PageIndex = 1,
        int PageSize = 20,
        int? DistrictId = null,
        DateTime? FromUtc = null,
        DateTime? ToUtc = null);

    public interface IWeatherReportRepository : IRepository<WeatherReport>
    {
        Task<PagedResult<WeatherReport>> QueryPagedAsync(
            WeatherReportQueryFilter filter,
            CancellationToken cancellationToken = default);
    }
}