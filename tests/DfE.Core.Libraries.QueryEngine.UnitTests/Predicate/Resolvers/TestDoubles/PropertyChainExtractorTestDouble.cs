using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Extractors;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Resolvers.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class PropertyChainExtractorTestDouble
{
    public static Mock<IPropertyChainExtractor> Mock()
        => new(MockBehavior.Strict);

    public static Mock<IPropertyChainExtractor> MockFor(
        MemberExpression node,
        PropertyChainResult result)
    {
        Mock<IPropertyChainExtractor> extractorMock = Mock();

        extractorMock
            .Setup(e => e.Extract(node))
            .Returns(result)
            .Verifiable();

        return extractorMock;
    }

    public static Mock<IPropertyChainExtractor> MockForAny(PropertyChainResult result)
    {
        Mock<IPropertyChainExtractor> extractorMock = Mock();

        extractorMock
            .Setup(e => e.Extract(It.IsAny<MemberExpression>()))
            .Returns(result)
            .Verifiable();

        return extractorMock;
    }
}
