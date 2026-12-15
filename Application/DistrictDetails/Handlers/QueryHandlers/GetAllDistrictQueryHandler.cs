using Application.DistrictDetails.Queries.Request;
using Application.DistrictDetails.Queries.Response;
using Domain.IRepositories;
using MediatR;

namespace Application.DistrictDetails.Handlers.QueryHandlers
{
    public class GetAllDistrictQueryHandler : IRequestHandler<GetAllDistrictQueryRequest, List<GetAllDistrictQueryResponse>>
    {
        private readonly IDistrictRepository _repository;

        public GetAllDistrictQueryHandler(IDistrictRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetAllDistrictQueryResponse>> Handle(GetAllDistrictQueryRequest request, CancellationToken cancellationToken)
        {
            var districts = await _repository.GetAllAsync(cancellationToken);

            return districts.Select(d => d.ToGetAllResponse()).ToList();
        }
    }
}