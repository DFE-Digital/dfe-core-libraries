using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;

public sealed class ContainsMethodCallStrategy : BaseStringMethodCallStrategy
{
    public override bool CanHandle(MethodCallExpression node) =>
        node.Method.DeclaringType == typeof(string) && node.Method.Name == "Contains";

    protected override string FormatPattern(string escapedValue) => $"%{escapedValue}%";
}
