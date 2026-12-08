using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;

public sealed class StartsWithMethodCallStrategy : BaseStringMethodCallStrategy
{
    public override bool CanHandle(MethodCallExpression node) =>
        node.Method.DeclaringType == typeof(string) && node.Method.Name == "StartsWith";

    protected override string FormatPattern(string escapedValue) => $"{escapedValue}%";
}
