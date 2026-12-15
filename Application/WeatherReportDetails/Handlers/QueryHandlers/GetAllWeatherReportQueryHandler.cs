using Application.WeatherReportDetails.Queries.Request;
using Application.WeatherReportDetails.Queries.Response;
using Domain.IRepositories;
using MediatR;

namespace Application.WeatherReportDetails.Handlers.QueryHandlers
{
    public class GetAllWeatherReportQueryHandler : IRequestHandler<GetAllWeatherReportQueryRequest, PaginationListDto<GetAllWeatherReportQueryResponse>>
    {
        private readonly IWeatherReportRepository _repository;

        public GetAllWeatherReportQueryHandler(IWeatherReportRepository repository)
        {
            _repository = repository;
        }

        public async Task<PaginationListDto<GetAllWeatherReportQueryResponse>> Handle(
            GetAllWeatherReportQueryRequest request,
            CancellationToken cancellationToken)
        {
            PaginationDefaults.Validate(request.PageIndex, request.PageSize);

            if (request.DistrictId.HasValue && request.DistrictId.Value <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(request.DistrictId),
                    "DistrictId must be greater than zero.");
            }

            var fromUtc = request.From.HasValue ? AdminMapper.NormalizeUtc(request.From.Value) : (DateTime?)null;
            var toUtc = request.To.HasValue ? AdminMapper.NormalizeUtc(request.To.Value) : (DateTime?)null;

            if (fromUtc.HasValue && toUtc.HasValue && fromUtc.Value > toUtc.Value)
            {
                throw new ArgumentException("'from' must be earlier than or equal to 'to'.", nameof(request.From));
            }

            var filter = new WeatherReportQueryFilter(
                request.PageIndex,
                request.PageSize,
                request.DistrictId,
                fromUtc,
                toUtc);

            var paged = await _repository.QueryPagedAsync(filter, cancellationToken);
            var items = paged.Items.Select(r => r.ToGetAllResponse()).ToList();

            return new PaginationListDto<GetAllWeatherReportQueryResponse>(
                items,
                request.PageIndex,
                request.PageSize,
                paged.TotalCount);
        }
    }
}