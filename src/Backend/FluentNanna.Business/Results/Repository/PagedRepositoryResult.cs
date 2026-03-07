using FluentNanna.Business.Entities;

namespace FluentNanna.Business.Results.Repository;

public class PagedRepositoryResult<TEntity> where TEntity : BaseEntity
{
    public IEnumerable<TEntity> Data { get; init; } = [];
    public int TotalCount { get; init; } = 0;
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasNext => PageNumber < TotalPages;
    public bool HasPrevious => PageNumber > 1;
}