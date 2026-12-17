using System.Diagnostics.CodeAnalysis;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles.Stubs;

[ExcludeFromCodeCoverage]
public sealed class StubProjection
{
    public string ProviderName { get; init; } = string.Empty;
}
