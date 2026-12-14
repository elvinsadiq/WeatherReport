using Application.WeatherReportDetails.Queries.Request;
using Application.WeatherReportDetails.Queries.Response;
using Domain.IRepositories;
using MediatR;

namespace Application.WeatherReportDetails.Handlers.QueryHandlers
{
    public class GetByIdWeatherReportQueryHandler : IRequestHandler<GetByIdWeatherReportQueryRequest, GetByIdWeatherReportQueryResponse>
    {
        private readonly IWeatherReportRepository _repository;

        public GetByIdWeatherReportQueryHandler(IWeatherReportRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetByIdWeatherReportQueryResponse> Handle(GetByIdWeatherReportQueryRequest request, CancellationToken cancellationToken)
        {
            var weatherreport = await _repository.FirstOrDefaultAsync(p => p.Id == request.Id);

            return weatherreport != null
                ? weatherreport.ToGetByIdResponse()
                : new GetByIdWeatherReportQueryResponse();
        }
    }
}