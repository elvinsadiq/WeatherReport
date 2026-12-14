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

        public Task<List<GetAllDistrictQueryResponse>> Handle(GetAllDistrictQueryRequest request, CancellationToken cancellationToken)
        {
            var districts = _repository.GetAll(x => true);

            var response = districts?.AsEnumerable().Select(d => d.ToGetAllResponse()).ToList()
                ?? new List<GetAllDistrictQueryResponse>();

            return Task.FromResult(response);
        }
    }
}