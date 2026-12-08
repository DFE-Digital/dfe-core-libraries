using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles;

[ExcludeFromCodeCoverage]
public sealed class NullExpressionSpecification<T> : ISpecification<T>
{
    public Expression<Func<T, bool>> ToExpression() => null!;

    public bool IsSatisfiedBy(T candidate) => false;
}
