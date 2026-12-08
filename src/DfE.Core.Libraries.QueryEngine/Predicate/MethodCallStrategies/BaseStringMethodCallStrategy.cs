using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;

namespace DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;

public abstract class BaseStringMethodCallStrategy : IMethodCallStrategy
{
    public abstract bool CanHandle(MethodCallExpression node);
    protected abstract string FormatPattern(string escapedValue);

    public void Execute(
        MethodCallExpression node,
        PredicateBuildContext context,
        Func<Expression, SqlNode?> visitAndGetNode,
        Func<Expression, object?> evaluator)
    {
        visitAndGetNode(node.Object!);
        SqlNode targetNode = context.CurrentNode ??
            throw new InvalidOperationException("Target node missing.");

        object? arg = evaluator(node.Arguments[0]);
        string value = arg?.ToString() ?? string.Empty;

        string likeValue = FormatPattern(EscapeLike(value));
        int paramIndex = context.AddParameter(likeValue);

        context.CurrentNode = new SqlBinary(targetNode, "LIKE", new SqlConstant(likeValue, paramIndex));
    }

    private static string EscapeLike(string s) =>
        s.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
}
