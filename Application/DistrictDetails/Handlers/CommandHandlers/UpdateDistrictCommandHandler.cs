using Application.DistrictDetails.Commands.Request;
using Application.DistrictDetails.Commands.Response;
using Domain.IRepositories;
using MediatR;

namespace Application.DistrictDetails.Handlers.CommandHandlers
{
    public class UpdateDistrictCommandHandler : IRequestHandler<UpdateDistrictCommandRequest, UpdateDistrictCommandResponse>
    {
        private readonly IDistrictRepository _repository;

        public UpdateDistrictCommandHandler(IDistrictRepository repository)
        {
            _repository = repository;
        }

        public async Task<UpdateDistrictCommandResponse> Handle(UpdateDistrictCommandRequest request, CancellationToken cancellationToken)
        {
            var district = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (district == null)
            {
                return new UpdateDistrictCommandResponse { IsSuccess = false };
            }

            request.ApplyTo(district);
            await _repository.UpdateAsync(district, cancellationToken);

            return new UpdateDistrictCommandResponse
            {
                IsSuccess = true
            };
        }
    }
}