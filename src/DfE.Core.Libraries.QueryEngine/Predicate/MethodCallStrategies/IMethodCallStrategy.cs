using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;

namespace DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;

public interface IMethodCallStrategy
{
    bool CanHandle(MethodCallExpression node);
    void Execute(
        MethodCallExpression node,
        PredicateBuildContext context,
        Func<Expression, SqlNode?> visitAndGetNode,
        Func<Expression, object?> evaluator);
}
