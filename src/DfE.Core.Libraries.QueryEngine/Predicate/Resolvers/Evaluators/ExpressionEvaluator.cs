using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Evaluators;

public sealed class ExpressionEvaluator : IExpressionEvaluator
{
    public object? Evaluate(Expression expr)
    {
        if (expr is ConstantExpression ce)
        {
            return ce.Value;
        }

        LambdaExpression lambda = Expression.Lambda(expr);
        Delegate compiled = lambda.Compile();
        return compiled.DynamicInvoke();
    }
}
