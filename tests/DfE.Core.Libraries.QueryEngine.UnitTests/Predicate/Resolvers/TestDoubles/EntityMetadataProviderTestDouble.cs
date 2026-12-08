using System.Diagnostics.CodeAnalysis;
using DfE.Core.Libraries.QueryEngine.Metadata;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Resolvers.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class EntityMetadataProviderTestDouble
{
    public static Mock<IEntityMetadataProvider> Mock()
        => new(MockBehavior.Strict);

    public static Mock<IEntityMetadataProvider> MockFor(EntityMetadata entityMetadata)
    {
        Mock<IEntityMetadataProvider> entityMetadataProviderMock = Mock();

        entityMetadataProviderMock
            .Setup(e => e.Get(It.IsAny<Type>()))
            .Returns(entityMetadata)
            .Verifiable();

        return entityMetadataProviderMock;
    }

    public static Mock<IEntityMetadataProvider> MockForJoins(
        EntityMetadata entityMetadata,
        IReadOnlyList<JoinDescriptor> joinDescriptors,
        IReadOnlyList<Type>? expectedNavigationChain = null)
    {
        Mock<IEntityMetadataProvider> entityMetadataProviderMock = new(MockBehavior.Loose);

        entityMetadataProviderMock
            .Setup(e => e.Get(It.IsAny<Type>()))
            .Returns(entityMetadata)
            .Verifiable();

        if (expectedNavigationChain is null)
        {
            entityMetadataProviderMock
                .Setup(m =>
                    m.GetJoinsForNavigationChain(It.IsAny<IReadOnlyList<Type>>()))
                .Returns(joinDescriptors)
                .Verifiable();
        }
        else
        {
            IReadOnlyList<Type> expectedChain = expectedNavigationChain;

            entityMetadataProviderMock
                .Setup(m => m.GetJoinsForNavigationChain(
                    It.Is<IReadOnlyList<Type>>(chain =>
                        chain != null && chain.SequenceEqual(expectedChain))))
                .Returns(joinDescriptors)
                .Verifiable();
        }

        return entityMetadataProviderMock;
    }
}
