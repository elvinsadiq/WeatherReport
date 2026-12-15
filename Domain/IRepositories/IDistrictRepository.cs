using Domain.Entities;

namespace Domain.IRepositories
{
    public interface IDistrictRepository : IRepository<District>
    {
        Task<Dictionary<int, District>> GetTrackedByIdsAsync(
            IReadOnlyCollection<int> ids,
            CancellationToken cancellationToken = default);
    }
}