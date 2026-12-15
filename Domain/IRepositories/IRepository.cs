using Domain.Common;
using Domain.Entities;

namespace Domain.IRepositories
{
    public interface IReadRepository<TEntity> where TEntity : BaseEntity
    {
        Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<PagedResult<TEntity>> GetPagedAsync(
            int pageIndex,
            int pageSize,
            CancellationToken cancellationToken = default);
    }

    public interface IWriteRepository<TEntity> where TEntity : BaseEntity
    {
        Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);
        void Remove(TEntity entity);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }

    public interface IRepository<TEntity> : IReadRepository<TEntity>, IWriteRepository<TEntity>
        where TEntity : BaseEntity
    {
    }
}
