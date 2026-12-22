using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Common;
using ECommerce.InfraStructure.Data;

namespace ECommerce.InfraStructure.Repositories;

internal sealed class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork
{
    private readonly Dictionary<string, object> _repositories = new();

    public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>()
        where TEntity : BaseEntity<TKey>
        where TKey : notnull
    {
        var typeName = typeof(TEntity).Name;
        if (_repositories.TryGetValue(typeName, out var existing))
            return (IGenericRepository<TEntity, TKey>)existing;

        var repository = new GenericRepository<TEntity, TKey>(dbContext);
        _repositories[typeName] = repository;
        return repository;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => dbContext.SaveChangesAsync(ct);
}
