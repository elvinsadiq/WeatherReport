using Domain.Common;
using Domain.Entities;
using Domain.IRepositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class WeatherReportRepository : Repository<WeatherReport>, IWeatherReportRepository
    {
        public WeatherReportRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<PagedResult<WeatherReport>> QueryPagedAsync(
            WeatherReportQueryFilter filter,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(filter);
            ArgumentOutOfRangeException.ThrowIfLessThan(filter.PageIndex, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(filter.PageSize, 1);

            IQueryable<WeatherReport> query = Context.WeatherReports.AsNoTracking();

            if (filter.DistrictId.HasValue)
            {
                query = query.Where(r => r.DistrictId == filter.DistrictId.Value);
            }

            if (filter.FromUtc.HasValue)
            {
                query = query.Where(r => r.RecordedAtUtc >= filter.FromUtc.Value);
            }

            if (filter.ToUtc.HasValue)
            {
                query = query.Where(r => r.RecordedAtUtc <= filter.ToUtc.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(r => r.RecordedAtUtc)
                .ThenByDescending(r => r.Id)
                .Skip((filter.PageIndex - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<WeatherReport>(items, totalCount);
        }
    }
}