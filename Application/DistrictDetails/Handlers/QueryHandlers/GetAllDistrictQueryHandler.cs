using Application.DistrictDetails.Queries.Request;
using Application.DistrictDetails.Queries.Response;
using Domain.IRepositories;
using MediatR;

namespace Application.DistrictDetails.Handlers.QueryHandlers
{
    public class GetAllDistrictQueryHandler : IRequestHandler<GetAllDistrictQueryRequest, PaginationListDto<GetAllDistrictQueryResponse>>
    {
        private readonly IDistrictRepository _repository;

        public GetAllDistrictQueryHandler(IDistrictRepository repository)
        {
            _repository = repository;
        }

        public async Task<PaginationListDto<GetAllDistrictQueryResponse>> Handle(
            GetAllDistrictQueryRequest request,
            CancellationToken cancellationToken)
        {
            PaginationDefaults.Validate(request.PageIndex, request.PageSize);

            var paged = await _repository.GetPagedAsync(request.PageIndex, request.PageSize, cancellationToken);
            var items = paged.Items.Select(d => d.ToGetAllResponse()).ToList();

            return new PaginationListDto<GetAllDistrictQueryResponse>(
                items,
                request.PageIndex,
                request.PageSize,
                paged.TotalCount);
        }
    }
}