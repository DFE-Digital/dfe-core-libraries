using System.Diagnostics.CodeAnalysis;
using DfE.Core.Libraries.QueryEngine.Metadata;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Projection.Resolvers.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class EntityMetadataProviderTestDouble
{
    public static Mock<IEntityMetadataProvider> Mock() =>
        new(MockBehavior.Strict);

    public static Mock<IEntityMetadataProvider> MockForGet(
        Type entityType,
        EntityMetadata metadata)
    {
        Mock<IEntityMetadataProvider> mock = Mock();

        mock
            .Setup(m => m.Get(entityType))
            .Returns(metadata)
            .Verifiable();

        return mock;
    }
}
