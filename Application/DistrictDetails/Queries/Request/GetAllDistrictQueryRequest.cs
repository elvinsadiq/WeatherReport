using Application.DistrictDetails.Queries.Response;
using MediatR;

namespace Application.DistrictDetails.Queries.Request
{
    public class GetAllDistrictQueryRequest : IRequest<PaginationListDto<GetAllDistrictQueryResponse>>
    {
        public int PageIndex { get; set; } = PaginationDefaults.DefaultPageIndex;
        public int PageSize { get; set; } = PaginationDefaults.DefaultPageSize;
    }
}