using System.Diagnostics.CodeAnalysis;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles.Stubs;

[ExcludeFromCodeCoverage]
public sealed class StubSecondaryProjection
{
    public string Code { get; init; } = string.Empty;
}
