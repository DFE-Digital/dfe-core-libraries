using System.Diagnostics.CodeAnalysis;
using DfE.Core.Libraries.QueryEngine.Metadata;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.TestDouble;

[ExcludeFromCodeCoverage]
internal static class EntityMetadataProviderTestDouble
{
    public static Mock<IEntityMetadataProvider> Mock() =>
        new(MockBehavior.Strict);
}
