using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;

namespace DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;

public sealed class MethodCallStrategyRegistry
{
    private readonly IEnumerable<IMethodCallStrategy> _strategies;

    public MethodCallStrategyRegistry(IEnumerable<IMethodCallStrategy> strategies)
    {
        _strategies = strategies;
    }

    public void Execute(
        MethodCallExpression node,
        PredicateBuildContext context,
        Func<Expression, SqlNode?> visitAndGetNode,
        Func<Expression, object?> evaluator)
    {
        IMethodCallStrategy strategy =
            _strategies.FirstOrDefault(strategy =>
                strategy.CanHandle(node))
                ?? throw new NotSupportedException($"Method not supported: {node.Method.Name}");

        strategy.Execute(node, context, visitAndGetNode, evaluator);
    }
}
