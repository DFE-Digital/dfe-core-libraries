using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Specifications;

public sealed class ExactMatchSpecification<TEntity> : PropertyPathSpecification<TEntity>
    where TEntity : class
{
    private readonly string _value;

    public ExactMatchSpecification(string propertyPath, string value)
        : base(propertyPath)
    {
        _value = value ??
            throw new ArgumentNullException(nameof(value));
    }

    protected override Expression BuildExpression(Expression access) =>
        Expression.Equal(access, Expression.Constant(_value, typeof(string)));
}
