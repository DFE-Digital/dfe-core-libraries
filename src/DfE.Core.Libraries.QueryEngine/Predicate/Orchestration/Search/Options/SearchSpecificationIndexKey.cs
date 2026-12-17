namespace DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search.Options;

public sealed record SearchSpecificationIndexKey
{
    public SearchSpecificationIndexKey() { }

    public SearchSpecificationIndexKey(
        string searchTermKey,
        string fieldChainingPredicate,
        IReadOnlyList<SearchSpecificationIndexedField> indexedFields)
    {
        SearchTermKey = searchTermKey;
        FieldChainingPredicate = fieldChainingPredicate;
        IndexedFields = indexedFields;
    }

    public string SearchTermKey { get; init; } = string.Empty;
    public string FieldChainingPredicate { get; init; } = string.Empty;
    public IReadOnlyList<SearchSpecificationIndexedField> IndexedFields { get; init; } = [];
}
