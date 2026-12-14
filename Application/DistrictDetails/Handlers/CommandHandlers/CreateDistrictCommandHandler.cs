using Application.DistrictDetails.Commands.Request;
using Application.DistrictDetails.Commands.Response;
using Domain.IRepositories;
using MediatR;

namespace Application.DistrictDetails.Handlers.CommandHandlers
{
    public class CreateDistrictCommandHandler : IRequestHandler<CreateDistrictCommandRequest, CreateDistrictCommandResponse>
    {
        private readonly IDistrictRepository _repository;

        public CreateDistrictCommandHandler(IDistrictRepository repository)
        {
            _repository = repository;
        }

        public async Task<CreateDistrictCommandResponse> Handle(CreateDistrictCommandRequest request, CancellationToken cancellationToken)
        {
            var district = request.ToEntity();

            await _repository.AddAsync(district);
            await _repository.CommitAsync();

            return new CreateDistrictCommandResponse
            {
                IsSuccess = true,
            };
        }

    }
}