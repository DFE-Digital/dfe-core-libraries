using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Evaluators;

public interface IExpressionEvaluator
{
    object? Evaluate(Expression expr);
}
