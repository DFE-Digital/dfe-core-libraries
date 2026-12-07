 using System.Linq.Expressions;
using System.Reflection;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Specifications;

public sealed class ContainsSpecification<TEntity> :
    PropertyPathSpecification<TEntity>
    where TEntity : class
{
    private static readonly MethodInfo ContainsMethod =
        typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;

    private readonly string _value;

    public ContainsSpecification(string propertyPath, string value)
        : base(propertyPath)
    {
        _value = value ??
            throw new ArgumentNullException(nameof(value));
    }

    protected override Expression BuildExpression(Expression access) =>
        Expression.Call(access, ContainsMethod, Expression.Constant(_value, typeof(string)));
}