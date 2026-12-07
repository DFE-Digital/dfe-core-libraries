using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Predicate;
using Moq;
using System.Diagnostics.CodeAnalysis;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.TestDouble;

[ExcludeFromCodeCoverage]
internal static class PredicateBuildContextTestDouble
{
    public static PredicateBuildContext Create(
        out Mock<IEntityMetadataProvider> metadataMock,
        out AliasAllocator allocator,
        SqlNode? initialNode = null)
    {
        metadataMock = new(MockBehavior.Strict);
        allocator = new();

        return new PredicateBuildContext(metadataMock.Object, allocator)
        {
            CurrentNode = initialNode
        };
    }

    public static PredicateBuildContext CreateDefault(SqlNode? initialNode = null) =>
        Create(out _, out _, initialNode);
}
