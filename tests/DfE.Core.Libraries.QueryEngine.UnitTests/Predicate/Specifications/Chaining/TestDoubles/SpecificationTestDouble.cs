using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications.Chaining.TestDoubles;

[ExcludeFromCodeCoverage]
public sealed class SpecificationTestDouble<TEntity>(
    Expression<Func<TEntity, bool>> expression,
    Action? onToExpression = null) : ISpecification<TEntity>
    where TEntity : class
{
    public int ToExpressionCallCount { get; private set; }

    public Expression<Func<TEntity, bool>> ToExpression()
    {
        ToExpressionCallCount++;
        onToExpression?.Invoke();
        return expression;
    }

    public bool IsSatisfiedBy(TEntity candidate) =>
        expression.Compile()(candidate);

    public static SpecificationTestDouble<TEntity> For(
        Expression<Func<TEntity, bool>> expression) => new(expression);
}
