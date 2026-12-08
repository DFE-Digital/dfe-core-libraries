using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Resolvers.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class ColumnMappingResolverTestDouble
{
    public static Mock<IColumnMappingResolver> Mock()
        => new(MockBehavior.Strict);

    public static Mock<IColumnMappingResolver> MockForResolve(Action<PredicateBuildContext>? onResolve = null)
    {
        Mock<IColumnMappingResolver> resolverMock = new(MockBehavior.Loose);

        if (onResolve is null)
        {
            resolverMock
                .Setup(r => r.Resolve(
                    It.IsAny<ParameterExpression>(),
                    It.IsAny<IReadOnlyList<PropertyInfo>>(),
                    It.IsAny<PredicateBuildContext>()))
                .Verifiable();
        }
        else
        {
            resolverMock
                .Setup(r => r.Resolve(
                    It.IsAny<ParameterExpression>(),
                    It.IsAny<IReadOnlyList<PropertyInfo>>(),
                    It.IsAny<PredicateBuildContext>()))
                .Callback(
                    (ParameterExpression _, IReadOnlyList<PropertyInfo> _, PredicateBuildContext ctx) =>
                        onResolve(ctx))
                .Verifiable();
        }

        return resolverMock;
    }

    public static Mock<IColumnMappingResolver> MockForExactResolve(
        ParameterExpression expectedParam,
        IReadOnlyList<PropertyInfo> expectedProps)
    {
        Mock<IColumnMappingResolver> resolverMock = Mock();

        resolverMock
            .Setup(r => r.Resolve(
                expectedParam,
                It.Is<IReadOnlyList<PropertyInfo>>(p => p.SequenceEqual(expectedProps)),
                It.IsAny<PredicateBuildContext>()))
            .Verifiable();

        return resolverMock;
    }
}
