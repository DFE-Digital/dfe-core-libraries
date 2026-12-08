using System.Linq.Expressions;
using System.Reflection;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;

namespace DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters.Emitters;

public sealed class SqlBinaryEmitter : SqlNodeEmitter<SqlBinary>
{
    private static readonly MethodInfo ContainsMethod =
        typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;

    private static readonly MethodInfo StartsWithMethod =
        typeof(string).GetMethod(nameof(string.StartsWith), [typeof(string)])!;

    private static readonly MethodInfo EndsWithMethod =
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
            _ => Expression.MakeBinary(ToExpressionType(binary.Operator), left, right)
        };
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
            (true, true, > 0) => Expression.Call(left, ContainsMethod, Expression.Constant(trimmed)),
            (false, true, > 0) => Expression.Call(left, StartsWithMethod, Expression.Constant(trimmed)),
            (true, false, > 0) => Expression.Call(left, EndsWithMethod, Expression.Constant(trimmed)),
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
