using System.Collections.Frozen;
using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.Predicate.OperatorMap;

public sealed class SqlOperatorMapper : ISqlOperatorMapper
{
    private static readonly FrozenDictionary<ExpressionType, string> Operators =
        new Dictionary<ExpressionType, string>
        {
            [ExpressionType.Equal] = "=",
            [ExpressionType.NotEqual] = "<>",
            [ExpressionType.GreaterThan] = ">",
            [ExpressionType.GreaterThanOrEqual] = ">=",
            [ExpressionType.LessThan] = "<",
            [ExpressionType.LessThanOrEqual] = "<=",
            [ExpressionType.AndAlso] = "AND",
            [ExpressionType.OrElse] = "OR"
        }
        .ToFrozenDictionary();

    public string GetSqlOperator(ExpressionType type) =>
        Operators.TryGetValue(type, out string? sqlOperator) ?
            sqlOperator :
            throw new NotSupportedException(
                $"Expression operator '{type}' is not supported.");
}
