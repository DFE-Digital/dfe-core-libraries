using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.TestDouble;

[ExcludeFromCodeCoverage]
internal static class MemberPathResolverTestDouble
{
    public static Mock<IMemberPathResolver> Mock() =>
        new(MockBehavior.Strict);

    public static Mock<IMemberPathResolver> MockForResolve(
        string expectedMemberName,
        SqlNode nodeToSet)
    {
        Mock<IMemberPathResolver> resolverMock = Mock();

        resolverMock
            .Setup(r => r.Resolve(
                It.Is<MemberExpression>(m => m.Member.Name == expectedMemberName),
                It.IsAny<PredicateBuildContext>()))
            .Callback((MemberExpression _, PredicateBuildContext ctx) =>
            {
                ctx.CurrentNode = nodeToSet;
            })
            .Verifiable();

        return resolverMock;
    }
}
