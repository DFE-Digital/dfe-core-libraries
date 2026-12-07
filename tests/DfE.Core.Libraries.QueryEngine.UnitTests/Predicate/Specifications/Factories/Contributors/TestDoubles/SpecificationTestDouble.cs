using DfE.Core.Libraries.DesignPatterns.Specification;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications.Factories.Contributors.TestDoubles;

[ExcludeFromCodeCoverage]
internal sealed class SpecificationTestDouble<TEntity>(
    Expression<Func<TEntity, bool>>? expression = null) : ISpecification<TEntity>
    where TEntity : class
{
    private readonly Expression<Func<TEntity, bool>> _expression = expression ?? (_ => true);

    public Expression<Func<TEntity, bool>> ToExpression() => _expression;

    public bool IsSatisfiedBy(TEntity candidate) => _expression.Compile()(candidate);

    public static SpecificationTestDouble<TEntity> Stub(
        Expression<Func<TEntity, bool>>? expression = null) => new(expression);
}
