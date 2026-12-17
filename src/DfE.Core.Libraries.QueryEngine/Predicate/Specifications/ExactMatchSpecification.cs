using System.Globalization;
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

    protected override Expression BuildExpression(Expression access)
    {
        if (access.Type == typeof(string))
        {
            return Expression.Equal(access, Expression.Constant(_value, typeof(string)));
        }

        object? convertedValue = ConvertValue(_value, access.Type);
        Expression right = Expression.Constant(convertedValue, access.Type);

        return Expression.Equal(access, right);
    }

    private static object? ConvertValue(string rawValue, Type targetType)
    {
        Type underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

        if (string.IsNullOrWhiteSpace(rawValue))
        {
            if (Nullable.GetUnderlyingType(targetType) is not null || targetType == typeof(string))
            {
                return null;
            }

            throw new FormatException($"Cannot convert empty value '{rawValue}' to non-nullable type '{targetType.Name}'.");
        }

        if (underlyingType.IsEnum)
        {
            return Enum.Parse(underlyingType, rawValue, ignoreCase: true);
        }

        return Convert.ChangeType(rawValue, underlyingType, CultureInfo.InvariantCulture);
    }
}
