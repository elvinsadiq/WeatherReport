using Application.WeatherReportDetails.Queries.Response;
using MediatR;

namespace Application.WeatherReportDetails.Queries.Request
{
    public class GetAllWeatherReportQueryRequest : IRequest<PaginationListDto<GetAllWeatherReportQueryResponse>>
    {
        public int PageIndex { get; set; } = PaginationDefaults.DefaultPageIndex;
        public int PageSize { get; set; } = PaginationDefaults.DefaultPageSize;
        public int? DistrictId { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }
}