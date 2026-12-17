using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters.Emitters;

public static class PropertyPathExpressionBuilder
{
    public static MemberExpression BuildPropertyAccess(Expression root, string propertyPath)
    {
        ArgumentNullException.ThrowIfNull(root);

        if (string.IsNullOrWhiteSpace(propertyPath))
        {
            throw new ArgumentException(
                "Property path cannot be null or whitespace.", nameof(propertyPath));
        }

        string[] segments = propertyPath.Split('.');
        Expression current = root;

        foreach (string segment in segments)
        {
            if (string.IsNullOrWhiteSpace(segment))
            {
                throw new InvalidOperationException(
                    $"Property path '{propertyPath}' contains an empty segment.");
            }

            current = Expression.Property(current, segment);
        }

        if (current is not MemberExpression memberExpression)
        {
            throw new InvalidOperationException(
                $"Property path '{propertyPath}' did not produce a member expression.");
        }

        return memberExpression;
    }

    public static Expression EnsureTargetType(Expression expression, Type targetType)
    {
        ArgumentNullException.ThrowIfNull(expression);
        ArgumentNullException.ThrowIfNull(targetType);

        if (expression.Type == targetType)
        {
            return expression;
        }

        Type? nonNullableTarget = Nullable.GetUnderlyingType(targetType);
        Type? nonNullableSource = Nullable.GetUnderlyingType(expression.Type);

        if (nonNullableSource == targetType ||
            expression.Type == nonNullableTarget ||
            (nonNullableSource is not null &&
             nonNullableTarget is not null &&
             nonNullableSource == nonNullableTarget) ||
            targetType.IsAssignableFrom(expression.Type))
        {
            return Expression.Convert(expression, targetType);
        }

        throw new InvalidOperationException(
            $"Cannot convert expression of type '{expression.Type.Name}' to target property type '{targetType.Name}'.");
    }
}
