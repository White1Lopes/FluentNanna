using FluentNanna.Business.Entities;

namespace FluentNanna.Business.Interfaces.Repositories;

public interface IPersistenceRepository<TEntity> where TEntity : BaseEntity
{
    Task<TEntity?> AddAsync(TEntity entity);
    Task<TEntity?> UpdateAsync(TEntity entity);
    Task DeleteAsync(string id);
}