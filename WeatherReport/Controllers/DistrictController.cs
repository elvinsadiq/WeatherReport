using Application.DistrictDetails.Commands.Request;
using Application.DistrictDetails.Queries.Request;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WeatherReport.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DistrictController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DistrictController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreateDistrictCommandRequest request, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(request, cancellationToken));
        }

        [HttpPost("upload")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> Upload([FromForm] UploadDistrictCommandRequest request, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(request, cancellationToken));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] GetAllDistrictQueryRequest request,
            CancellationToken cancellationToken)
        {
            var districts = await _mediator.Send(request, cancellationToken);
            return Ok(districts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var district = await _mediator.Send(new GetByIdDistrictQueryRequest { Id = id }, cancellationToken);

            return district != null
                ? Ok(district)
                : Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "District not found",
                    detail: $"District with ID {id} was not found.");
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateDistrictCommandRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(request, cancellationToken);

            return result.IsSuccess
                ? Ok(result)
                : Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "District not found",
                    detail: $"District with ID {request.Id} was not found.");
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] DeleteDistrictCommandRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(request, cancellationToken);

            return result.IsSuccess
                ? Ok(result)
                : Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "District not found",
                    detail: $"District with ID {request.Id} was not found.");
        }
    }
}