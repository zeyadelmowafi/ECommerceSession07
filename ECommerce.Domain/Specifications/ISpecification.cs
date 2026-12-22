using System.Linq.Expressions;

namespace ECommerce.Domain.Specifications;

public interface ISpecification<TEntity>
{
    Expression<Func<TEntity, bool>>? Criteria { get; }
    IReadOnlyList<Expression<Func<TEntity, object>>> Includes { get; }
    Expression<Func<TEntity, object>>? OrderByDescending { get; }
}

public abstract class BaseSpecification<TEntity>(Expression<Func<TEntity, bool>>? criteria = null) : ISpecification<TEntity>
{
    public Expression<Func<TEntity, bool>>? Criteria { get; } = criteria;
    public List<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = new();
    public Expression<Func<TEntity, object>>? OrderByDescending { get; protected set; }
    public IReadOnlyList<Expression<Func<TEntity, object>>> Includes => IncludeExpressions;
    protected void AddInclude(Expression<Func<TEntity, object>> include) => IncludeExpressions.Add(include);
}
