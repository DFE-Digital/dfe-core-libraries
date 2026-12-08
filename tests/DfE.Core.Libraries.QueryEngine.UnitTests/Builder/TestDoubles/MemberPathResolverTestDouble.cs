using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class MemberPathResolverTestDouble
{
    public static Mock<IMemberPathResolver> Mock() =>
        new(MockBehavior.Strict);

    public static Mock<IMemberPathResolver> MockWithAction(
        Action<MemberExpression, PredicateBuildContext> onResolve)
    {
        ArgumentNullException.ThrowIfNull(onResolve);

        Mock<IMemberPathResolver> resolverMock = Mock();

        resolverMock
            .Setup(resolver => resolver.Resolve(
                It.IsAny<MemberExpression>(),
                It.IsAny<PredicateBuildContext>()))
            .Callback(onResolve);

        return resolverMock;
    }
}
