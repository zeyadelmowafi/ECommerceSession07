using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Common;
using ECommerce.InfraStructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using ECommerce.Domain.Specifications;

namespace ECommerce.InfraStructure.Repositories;

internal sealed class GenericRepository<TEntity, TKey>(StoreDbContext dbContext)
    : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey> where TKey : notnull
{
    public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default, params Expression<Func<TEntity, object>>[] includes)
    {
        IQueryable<TEntity> query = dbContext.Set<TEntity>().AsNoTracking();
        foreach (var include in includes) query = query.Include(include);
        return await query.ToListAsync(ct);
    }

    public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default, params Expression<Func<TEntity, object>>[] includes)
    {
        IQueryable<TEntity> query = dbContext.Set<TEntity>().AsNoTracking();
        foreach (var include in includes) query = query.Include(include);
        return await query.FirstOrDefaultAsync(entity => entity.Id.Equals(id), ct);
    }

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecification<TEntity> specification, CancellationToken ct = default)
    {
        IQueryable<TEntity> query = ApplySpecification(specification);
        return await query.ToListAsync(ct);
    }

    public Task<TEntity?> GetBySpecificationAsync(ISpecification<TEntity> specification, CancellationToken ct = default) =>
        ApplySpecification(specification).FirstOrDefaultAsync(ct);

    private IQueryable<TEntity> ApplySpecification(ISpecification<TEntity> specification)
    {
        IQueryable<TEntity> query = dbContext.Set<TEntity>().AsNoTracking();
        if (specification.Criteria is not null) query = query.Where(specification.Criteria);
        foreach (var include in specification.Includes) query = query.Include(include);
        if (specification.OrderByDescending is not null) query = query.OrderByDescending(specification.OrderByDescending);
        return query;
    }

    public void Add(TEntity entity) => dbContext.Set<TEntity>().Add(entity);
    public void Update(TEntity entity) => dbContext.Set<TEntity>().Update(entity);
    public void Remove(TEntity entity) => dbContext.Set<TEntity>().Remove(entity);
}
