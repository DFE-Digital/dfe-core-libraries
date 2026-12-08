namespace DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search.Options;

public sealed record SearchSpecificationBehaviour
{
    public SearchSpecificationBehaviour() { }

    public SearchSpecificationBehaviour(string name, string? chainingPredicate = null)
    {
        Name = name;
        ChainingPredicate = chainingPredicate;
    }

    public string Name { get; init; } = string.Empty;
    public string? ChainingPredicate { get; init; }
}
