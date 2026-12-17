namespace DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;

public sealed record ConfiguredSpecificationGroup
{
    public string? GroupOperator { get; init; }
    public IReadOnlyList<ConfiguredSpecificationCondition> Conditions { get; init; } = [];
}
