using Application.DistrictDetails.Queries.Request;
using Application.DistrictDetails.Queries.Response;
using Domain.IRepositories;
using MediatR;

namespace Application.DistrictDetails.Handlers.QueryHandlers
{
    public class GetByIdDistrictQueryHandler : IRequestHandler<GetByIdDistrictQueryRequest, GetByIdDistrictQueryResponse>
    {
        private readonly IDistrictRepository _repository;

        public GetByIdDistrictQueryHandler(IDistrictRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetByIdDistrictQueryResponse> Handle(GetByIdDistrictQueryRequest request, CancellationToken cancellationToken)
        {
            var district = await _repository.FirstOrDefaultAsync(p => p.Id == request.Id);

            return district != null
                ? district.ToGetByIdResponse()
                : new GetByIdDistrictQueryResponse();
        }
    }
}