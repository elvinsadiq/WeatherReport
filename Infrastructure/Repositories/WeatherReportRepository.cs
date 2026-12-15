using Domain.Entities;
using Domain.IRepositories;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories
{
    public class WeatherReportRepository : Repository<WeatherReport>, IWeatherReportRepository
    {
        public WeatherReportRepository(AppDbContext context) : base(context)
        {
        }
    }
}