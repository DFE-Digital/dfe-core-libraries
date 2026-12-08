using System.Diagnostics.CodeAnalysis;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles.Stubs;

[ExcludeFromCodeCoverage]
public sealed class StubMultiColumnProjection
{
    public string ProviderName { get; init; } = string.Empty;

    public long Ukprn { get; init; }

    public bool IsActive { get; init; }
}
