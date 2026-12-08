using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Evaluators;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Resolvers.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class ExpressionEvaluatorTestDouble
{
    public static Mock<IExpressionEvaluator> Mock()
        => new(MockBehavior.Strict);

    public static Mock<IExpressionEvaluator> MockFor(
        Expression expression,
        object? evaluatedValue)
    {
        Mock<IExpressionEvaluator> evaluatorMock = Mock();

        evaluatorMock
            .Setup(e => e.Evaluate(expression))
            .Returns(evaluatedValue)
            .Verifiable();

        return evaluatorMock;
    }

    public static Mock<IExpressionEvaluator> MockForAny(object? evaluatedValue)
    {
        Mock<IExpressionEvaluator> evaluatorMock = Mock();

        evaluatorMock
            .Setup(e => e.Evaluate(It.IsAny<Expression>()))
            .Returns(evaluatedValue)
            .Verifiable();

        return evaluatorMock;
    }
}
