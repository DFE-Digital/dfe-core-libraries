using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles;

[ExcludeFromCodeCoverage]
public sealed class FakeSpecification<T>(Expression<Func<T, bool>> expression) : ISpecification<T>
{
    private readonly Expression<Func<T, bool>> _expression =
        expression ?? throw new ArgumentNullException(nameof(expression));

    public Expression<Func<T, bool>> ToExpression() => _expression;

    public bool IsSatisfiedBy(T candidate) => _expression.Compile()(candidate);
}
