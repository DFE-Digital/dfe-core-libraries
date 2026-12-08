namespace DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;

public sealed record ConfiguredSpecificationCondition
{
    public string Field { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
    public string? Operator { get; init; }
    public string Behaviour { get; init; } = "exact";
}
