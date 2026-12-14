using Application.WeatherReportDetails.Queries.Request;
using Application.WeatherReportDetails.Queries.Response;
using Domain.IRepositories;
using MediatR;

namespace Application.WeatherReportDetails.Handlers.QueryHandlers
{
    public class GetAllWeatherReportQueryHandler : IRequestHandler<GetAllWeatherReportQueryRequest, List<GetAllWeatherReportQueryResponse>>
    {
        private readonly IWeatherReportRepository _repository;

        public GetAllWeatherReportQueryHandler(IWeatherReportRepository repository)
        {
            _repository = repository;
        }

        public Task<List<GetAllWeatherReportQueryResponse>> Handle(GetAllWeatherReportQueryRequest request, CancellationToken cancellationToken)
        {
            var weatherreports = _repository.GetAll(x => true);

            var response = weatherreports?.AsEnumerable().Select(r => r.ToGetAllResponse()).ToList()
                ?? new List<GetAllWeatherReportQueryResponse>();

            return Task.FromResult(response);
        }
    }
}