using DfE.Core.Libraries.QueryEngine.Metadata;
using Moq;
using System.Diagnostics.CodeAnalysis;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.TestDouble;

[ExcludeFromCodeCoverage]
internal static class EntityMetadataProviderTestDouble
{
    public static Mock<IEntityMetadataProvider> Mock() =>
        new(MockBehavior.Strict);
}