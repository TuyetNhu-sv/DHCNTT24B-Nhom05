namespace CafeHub.Application.Common.Interfaces;

/// <summary>
/// Read/write access to the persistence store without leaking EF Core types into Application.
/// Query handlers must project directly to DTOs and use no-tracking reads in the implementation.
/// </summary>
public interface IApplicationDbContext
{
    IQueryable<TEntity> Query<TEntity>()
        where TEntity : class;

    void Add<TEntity>(TEntity entity)
        where TEntity : class;

    void Update<TEntity>(TEntity entity)
        where TEntity : class;

    void Remove<TEntity>(TEntity entity)
        where TEntity : class;
}
