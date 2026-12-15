using Application.WeatherReportDetails.Commands.Request;
using Application.WeatherReportDetails.Commands.Response;
using Domain.IRepositories;
using MediatR;

namespace Application.WeatherReportDetails.Handlers.CommandHandlers
{
    public class CreateWeatherReportCommandHandler : IRequestHandler<CreateWeatherReportCommandRequest, CreateWeatherReportCommandResponse>
    {
        private readonly IWeatherReportRepository _repository;

        public CreateWeatherReportCommandHandler(IWeatherReportRepository repository)
        {
            _repository = repository;
        }

        public async Task<CreateWeatherReportCommandResponse> Handle(CreateWeatherReportCommandRequest request, CancellationToken cancellationToken)
        {
            var weatherReport = request.ToEntity();

            await _repository.AddAsync(weatherReport, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return new CreateWeatherReportCommandResponse
            {
                Id = weatherReport.Id,
                IsSuccess = true,
            };
        }
    }
}