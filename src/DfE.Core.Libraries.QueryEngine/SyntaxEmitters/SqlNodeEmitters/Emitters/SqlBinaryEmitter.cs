using System.Linq.Expressions;
using System.Reflection;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;

namespace DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters.Emitters;

public sealed class SqlBinaryEmitter : SqlNodeEmitter<SqlBinary>
{
    private static readonly MethodInfo _containsMethod =
        typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;

    private static readonly MethodInfo _startsWithMethod =
        typeof(string).GetMethod(nameof(string.StartsWith), [typeof(string)])!;

    private static readonly MethodInfo _endsWithMethod =
        typeof(string).GetMethod(nameof(string.EndsWith), [typeof(string)])!;

    protected override Expression EmitTyped(SqlBinary binary, SqlNodeEmitterContext context)
    {
        ArgumentNullException.ThrowIfNull(binary);
        ArgumentNullException.ThrowIfNull(context);

        Expression left = context.EmitNode(binary.Left);
        Expression right = context.EmitNode(binary.Right);

        return binary.Operator switch
        {
            "AND" => Expression.AndAlso(left, right),
            "OR" => Expression.OrElse(left, right),
            "LIKE" => EmitLike(left, right),
            _ => EmitComparison(ToExpressionType(binary.Operator), left, right)
        };
    }

    private static BinaryExpression EmitComparison(ExpressionType expressionType, Expression left, Expression right)
    {
        (Expression normalizedLeft, Expression normalizedRight) = AlignNullableOperands(left, right);
        return Expression.MakeBinary(expressionType, normalizedLeft, normalizedRight);
    }

    private static (Expression Left, Expression Right) AlignNullableOperands(Expression left, Expression right)
    {
        if (left.Type == right.Type)
        {
            return (left, right);
        }

        Type? leftUnderlying = Nullable.GetUnderlyingType(left.Type);
        Type? rightUnderlying = Nullable.GetUnderlyingType(right.Type);

        if (leftUnderlying is not null && rightUnderlying is null && right.Type == leftUnderlying)
        {
            return (left, ConvertToType(right, left.Type));
        }

        if (rightUnderlying is not null && leftUnderlying is null && left.Type == rightUnderlying)
        {
            return (ConvertToType(left, right.Type), right);
        }

        return (left, right);
    }

    private static Expression ConvertToType(Expression expression, Type targetType)
    {
        if (expression is ConstantExpression constant)
        {
            return Expression.Constant(constant.Value, targetType);
        }

        return Expression.Convert(expression, targetType);
    }

    private static Expression EmitLike(Expression left, Expression right)
    {
        if (right is not ConstantExpression { Value: string pattern })
        {
            throw new NotSupportedException("LIKE requires a constant string.");
        }

        bool startsWith = pattern.StartsWith('%');
        bool endsWith = pattern.EndsWith('%');
        string trimmed = pattern.Trim('%');

        return (startsWith, endsWith, trimmed.Length) switch
        {
            (true, true, > 0) => Expression.Call(left, _containsMethod, Expression.Constant(trimmed)),
            (false, true, > 0) => Expression.Call(left, _startsWithMethod, Expression.Constant(trimmed)),
            (true, false, > 0) => Expression.Call(left, _endsWithMethod, Expression.Constant(trimmed)),
            _ => throw new NotSupportedException($"LIKE pattern not supported: '{pattern}'.")
        };
    }

    private static ExpressionType ToExpressionType(string op) => op switch
    {
        "=" => ExpressionType.Equal,
        "<>" => ExpressionType.NotEqual,
        ">" => ExpressionType.GreaterThan,
        ">=" => ExpressionType.GreaterThanOrEqual,
        "<" => ExpressionType.LessThan,
        "<=" => ExpressionType.LessThanOrEqual,
        _ => throw new NotSupportedException($"Unsupported operator: '{op}'.")
    };
}
