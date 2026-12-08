using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Specifications;

public abstract class PropertyPathSpecification<TEntity> : ISpecification<TEntity>
    where TEntity : class
{
    private readonly string _propertyPath;

    protected PropertyPathSpecification(string propertyPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(propertyPath);
        _propertyPath = propertyPath;
    }

    public Expression<Func<TEntity, bool>> ToExpression()
    {
        ParameterExpression parameter = Expression.Parameter(typeof(TEntity), "p");
        Expression current = parameter;

        foreach (string segment in _propertyPath
            .Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            current = Expression.PropertyOrField(current, segment);
        }

        Expression body = BuildExpression(current);
        return Expression.Lambda<Func<TEntity, bool>>(body, parameter);
    }

    public bool IsSatisfiedBy(TEntity candidate)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        return ToExpression().Compile()(candidate);
    }

    protected abstract Expression BuildExpression(Expression access);
}
