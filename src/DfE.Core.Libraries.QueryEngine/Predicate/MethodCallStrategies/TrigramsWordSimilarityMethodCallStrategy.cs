using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;

namespace DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;

public sealed class TrigramsWordSimilarityMethodCallStrategy : IMethodCallStrategy
{
    private readonly IMemberPathResolver _memberResolver;

    public TrigramsWordSimilarityMethodCallStrategy(IMemberPathResolver memberResolver)
    {
        _memberResolver = memberResolver ?? throw new ArgumentNullException(nameof(memberResolver));
    }

    public bool CanHandle(MethodCallExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        return string.Equals(node.Method.Name, "TrigramsWordSimilarity", StringComparison.Ordinal)
            && node.Method.DeclaringType?.Name is "NpgsqlTrigramsDbFunctionsExtensions";
    }

    public void Execute(
        MethodCallExpression node,
        PredicateBuildContext context,
        Func<Expression, SqlNode?> visitAndGetNode,
        Func<Expression, object?> evaluator)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(visitAndGetNode);
        ArgumentNullException.ThrowIfNull(evaluator);

        if (node.Arguments.Count < 3)
        {
            return;
        }

        Expression columnExpression = node.Arguments[1];
        SqlNode? leftNode;

        if (columnExpression is MemberExpression memberExpr)
        {
            _memberResolver.Resolve(memberExpr, context);
            leftNode = context.CurrentNode;
        }
        else
        {
            leftNode = visitAndGetNode(columnExpression) ?? context.CurrentNode;
        }

        if (leftNode is null)
        {
            throw new InvalidOperationException(
                $"Could not resolve column expression '{columnExpression}' for TrigramsWordSimilarity.");
        }

        Expression termExpression = node.Arguments[2];
        object? termValue = evaluator(termExpression);

        int paramIndex = context.AddParameter(termValue);
        SqlNode rightNode = new SqlConstant(termValue, paramIndex);

        context.CurrentNode = new TrigramsWordSimilarityMatchNode(leftNode, rightNode);
    }
}
