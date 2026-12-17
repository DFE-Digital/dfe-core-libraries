using System.Diagnostics.CodeAnalysis;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Predicate;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Resolvers.TestDoubles;

[ExcludeFromCodeCoverage]
public static class StubPredicateBuildContext
{
    public static PredicateBuildContext CreateContext()
    {
        Mock<IEntityMetadataProvider> metadataMock = new(MockBehavior.Strict);
        AliasAllocator allocator = new();
        return new PredicateBuildContext(metadataMock.Object, allocator);
    }
}
