using System.Diagnostics.CodeAnalysis;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles.Stubs;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class EntityMetadataProviderTestDouble
{
    public static Mock<IEntityMetadataProvider> Mock() =>
        new(MockBehavior.Strict);

    public static IEntityMetadataProvider CreateDefaultProvider(
        string schema = "core",
        string table = "search_aggregate",
        string columnName = "provider_name")
    {
        EntityMetadata providerMeta = new()
        {
            Schema = schema,
            Table = table,
            PropertyToColumn = new Dictionary<string, string>
            {
                [nameof(StubProvider.ProviderName)] = columnName
            }
        };

        return CreateFor(
            new Dictionary<Type, EntityMetadata>
            {
                [typeof(StubProvider)] = providerMeta
            });
    }

    public static IEntityMetadataProvider CreateFor(IReadOnlyDictionary<Type, EntityMetadata> entities)
    {
        ArgumentNullException.ThrowIfNull(entities);

        Mock<IEntityMetadataProvider> providerMock = Mock();

        providerMock
            .Setup(provider => provider.Get(It.IsAny<Type>()))
            .Returns<Type>(clrType => entities[clrType]);

        providerMock
            .Setup(provider => provider.GetJoinsForNavigationChain(It.IsAny<IReadOnlyList<Type>>()))
            .Returns([]);

        return providerMock.Object;
    }
}
