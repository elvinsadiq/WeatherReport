using Application.WeatherReportDetails.Commands.Request;
using Application.WeatherReportDetails.Queries.Request;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WeatherReport.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeatherReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public WeatherReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreateWeatherReportCommandRequest request, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(request, cancellationToken));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] GetAllWeatherReportQueryRequest request,
            CancellationToken cancellationToken)
        {
            var weatherreports = await _mediator.Send(request, cancellationToken);
            return Ok(weatherreports);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var weatherreport = await _mediator.Send(new GetByIdWeatherReportQueryRequest { Id = id }, cancellationToken);

            return weatherreport != null
                ? Ok(weatherreport)
                : Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Weather report not found",
                    detail: $"Weather report with ID {id} was not found.");
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateWeatherReportCommandRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(request, cancellationToken);

            return result.IsSuccess
                ? Ok(result)
                : Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Weather report not found",
                    detail: $"Weather report with ID {request.Id} was not found.");
        }

        [HttpDelete()]
        public async Task<IActionResult> Delete([FromBody] DeleteWeatherReportCommandRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(request, cancellationToken);

            return result.IsSuccess
                ? Ok(result)
                : Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Weather report not found",
                    detail: $"Weather report with ID {request.Id} was not found.");
        }
    }
}