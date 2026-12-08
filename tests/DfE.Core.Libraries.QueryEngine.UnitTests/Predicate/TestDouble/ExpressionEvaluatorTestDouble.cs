using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Evaluators;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.TestDouble;

[ExcludeFromCodeCoverage]
internal static class ExpressionEvaluatorTestDouble
{
    public static Mock<IExpressionEvaluator> Mock() =>
        new(MockBehavior.Strict);

    public static Mock<IExpressionEvaluator> MockForEvaluate(
        Expression expectedExpression,
        object? returnValue)
    {
        Mock<IExpressionEvaluator> evaluatorMock = Mock();

        evaluatorMock
            .Setup(e => e.Evaluate(expectedExpression))
            .Returns(returnValue)
            .Verifiable();

        return evaluatorMock;
    }
}
