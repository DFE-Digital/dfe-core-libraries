namespace DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search.Options;

public sealed record SearchSpecificationIndexedField
{
    public SearchSpecificationIndexedField() { }

    public SearchSpecificationIndexedField(
        string fieldName,
        string defaultBehaviourChainingPredicate,
        IReadOnlyList<SearchSpecificationBehaviour> searchBehaviours)
    {
        FieldName = fieldName;
        DefaultBehaviourChainingPredicate = defaultBehaviourChainingPredicate;
        SearchBehaviours = searchBehaviours;
    }

    public string FieldName { get; init; } = string.Empty;
    public string DefaultBehaviourChainingPredicate { get; init; } = string.Empty;
    public IReadOnlyList<SearchSpecificationBehaviour> SearchBehaviours { get; init; } = [];
}
