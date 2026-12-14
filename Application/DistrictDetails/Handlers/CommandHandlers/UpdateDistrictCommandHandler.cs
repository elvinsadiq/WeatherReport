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
            var district = await _repository.GetAsync(x => x.Id == request.Id);
            if (district == null)
            {
                return new UpdateDistrictCommandResponse { IsSuccess = false };
            }

            request.ApplyTo(district);
            await _repository.UpdateAsync(district);

            return new UpdateDistrictCommandResponse
            {
                IsSuccess = true
            };
        }
    }
}