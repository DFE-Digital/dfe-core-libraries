using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Extractors;
using Moq;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Projection.Resolvers.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class PropertyChainExtractorTestDouble
{
    public static Mock<IPropertyChainExtractor> Mock() =>
        new(MockBehavior.Strict);

    public static Mock<IPropertyChainExtractor> MockForExtract(
        MemberExpression node,
        PropertyChainResult result)
    {
        Mock<IPropertyChainExtractor> mock = Mock();
        
        mock
            .Setup(e => e.Extract(node))
            .Returns(result)
            .Verifiable();
        
        return mock;
    }
}