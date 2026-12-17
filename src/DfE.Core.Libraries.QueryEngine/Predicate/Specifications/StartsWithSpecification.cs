using System.Linq.Expressions;
using System.Reflection;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Specifications;

public sealed class StartsWithSpecification<TEntity> : PropertyPathSpecification<TEntity>
    where TEntity : class
{
    private static readonly MethodInfo StartsWithMethod =
        typeof(string).GetMethod(nameof(string.StartsWith), [typeof(string)])!;

    private readonly string _value;

    public StartsWithSpecification(string propertyPath, string value)
        : base(propertyPath)
    {
        _value = value ??
            throw new ArgumentNullException(nameof(value));
    }

    protected override Expression BuildExpression(Expression access) =>
        Expression.Call(access, StartsWithMethod, Expression.Constant(_value, typeof(string)));
}
