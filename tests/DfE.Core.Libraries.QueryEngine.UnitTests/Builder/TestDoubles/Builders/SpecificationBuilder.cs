using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles.Builders;

[ExcludeFromCodeCoverage]
public sealed class SpecificationBuilder<T>
{
    private Expression<Func<T, bool>>? _predicate;
    private bool _returnNullExpression;

    public SpecificationBuilder<T> Where(Expression<Func<T, bool>> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        _returnNullExpression = false;
        _predicate = predicate;
        return this;
    }

    public SpecificationBuilder<T> ReturningNullExpression()
    {
        _returnNullExpression = true;
        _predicate = null;
        return this;
    }

    public ISpecification<T> Build()
    {
        if (_returnNullExpression)
        {
            return new NullExpressionSpecification<T>();
        }

        Expression<Func<T, bool>> expression = _predicate ?? (_ => true);
        return new FakeSpecification<T>(expression);
    }
}
