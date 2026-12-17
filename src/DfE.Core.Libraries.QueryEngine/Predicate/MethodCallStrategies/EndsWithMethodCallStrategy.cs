using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;

public sealed class EndsWithMethodCallStrategy : BaseStringMethodCallStrategy
{
    public override bool CanHandle(MethodCallExpression node) =>
        node.Method.DeclaringType == typeof(string) && node.Method.Name == "EndsWith";

    protected override string FormatPattern(string escapedValue) => $"%{escapedValue}";
}
