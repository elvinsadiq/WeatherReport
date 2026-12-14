using Application.WeatherReportDetails.Commands.Request;
using Application.WeatherReportDetails.Commands.Response;
using Domain.IRepositories;
using MediatR;

namespace Application.WeatherReportDetails.Handlers.CommandHandlers
{
    public class UpdateWeatherReportCommandHandler : IRequestHandler<UpdateWeatherReportCommandRequest, UpdateWeatherReportCommandResponse>
    {
        private readonly IWeatherReportRepository _repository;

        public UpdateWeatherReportCommandHandler(IWeatherReportRepository repository)
        {
            _repository = repository;
        }

        public async Task<UpdateWeatherReportCommandResponse> Handle(UpdateWeatherReportCommandRequest request, CancellationToken cancellationToken)
        {
            var weatherreport = await _repository.GetAsync(x => x.Id == request.Id);
            if (weatherreport == null)
            {
                return new UpdateWeatherReportCommandResponse { IsSuccess = false };
            }

            request.ApplyTo(weatherreport);
            await _repository.UpdateAsync(weatherreport);

            return new UpdateWeatherReportCommandResponse
            {
                IsSuccess = true
            };
        }
    }
}