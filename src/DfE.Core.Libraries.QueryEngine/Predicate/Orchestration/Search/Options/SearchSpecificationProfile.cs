namespace DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search.Options;

public sealed record SearchSpecificationProfile
{
    public SearchSpecificationProfile() { }

    public SearchSpecificationProfile(IReadOnlyList<SearchSpecificationIndexKey>? keys)
    {
        Keys = keys;
    }

    public IReadOnlyList<SearchSpecificationIndexKey>? Keys { get; init; }
}
