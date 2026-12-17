using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications.TestDoubles;

[ExcludeFromCodeCoverage]
internal sealed class TestPropertyPathSpecification<TEntity>(
    string propertyPath,
    Func<Expression, Expression> buildBody)
    : PropertyPathSpecification<TEntity>(propertyPath)
    where TEntity : class
{
    public Expression? LastAccessReceived { get; private set; }

    protected override Expression BuildExpression(Expression access)
    {
        LastAccessReceived = access;
        return buildBody(access);
    }
}
