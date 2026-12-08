namespace DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;

public sealed record ConfiguredSpecificationProfile
{
    public IReadOnlyList<string> SelectedColumns { get; init; } = [];
    public IReadOnlyList<ConfiguredSpecificationGroup> Groups { get; init; } = [];
}
