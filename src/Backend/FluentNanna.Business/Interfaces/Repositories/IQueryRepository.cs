using FluentNanna.Business.Entities;
using FluentNanna.Business.Interfaces.Repositories.Utils;
using FluentNanna.Business.Results.Repository;

namespace FluentNanna.Business.Interfaces.Repositories;

public interface IQueryRepository<TEntity> where TEntity : BaseEntity
{
    Task<TEntity?> GetByIdAsync(string id);
    Task<PagedRepositoryResult<TEntity>> GetAllAsync(QueryOptions options);
}