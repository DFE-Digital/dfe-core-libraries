using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Evaluators;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class ExpressionEvaluatorTestDouble
{
    public static Mock<IExpressionEvaluator> Mock() =>
        new(MockBehavior.Strict);

    public static Mock<IExpressionEvaluator> MockReturning(object? result)
    {
        Mock<IExpressionEvaluator> evaluatorMock = Mock();

        evaluatorMock
            .Setup(evaluator => evaluator.Evaluate(It.IsAny<Expression>()))
            .Returns(result);

        return evaluatorMock;
    }
}
