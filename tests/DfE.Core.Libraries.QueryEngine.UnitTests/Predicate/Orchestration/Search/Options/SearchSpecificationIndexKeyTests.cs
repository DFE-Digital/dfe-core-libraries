using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search.Options;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Orchestration.Search.Options;

public sealed class SearchSpecificationIndexKeyTests
{
    [Fact]
    public void ParameterlessConstructor_SetsExpectedDefaults()
    {
        // act
        SearchSpecificationIndexKey indexKey = new();

        // assert
        Assert.Equal(string.Empty, indexKey.SearchTermKey);
        Assert.Equal(string.Empty, indexKey.FieldChainingPredicate);
        Assert.NotNull(indexKey.IndexedFields);
        Assert.Empty(indexKey.IndexedFields);
    }

    [Fact]
    public void ParameterizedConstructor_AssignsSpecifiedValues()
    {
        // arrange
        IReadOnlyList<SearchSpecificationIndexedField> indexedFields =
        [
            new("ProviderName", "And", [new("Contains", "And")]),
            new("Ukprn", "Or", [new("Exact")])
        ];

        // act
        SearchSpecificationIndexKey indexKey = new(
            "query",
            "Or",
            indexedFields);

        // assert
        Assert.Equal("query", indexKey.SearchTermKey);
        Assert.Equal("Or", indexKey.FieldChainingPredicate);
        Assert.Same(indexedFields, indexKey.IndexedFields);
    }

    [Fact]
    public void InitProperties_AssignsSpecifiedValues()
    {
        // arrange
        IReadOnlyList<SearchSpecificationIndexedField> indexedFields =
        [
            new("EstablishmentName", "And", [new("StartsWith", "And")])
        ];

        // act
        SearchSpecificationIndexKey indexKey = new()
        {
            SearchTermKey = "searchTerm",
            FieldChainingPredicate = "And",
            IndexedFields = indexedFields
        };

        // assert
        Assert.Equal("searchTerm", indexKey.SearchTermKey);
        Assert.Equal("And", indexKey.FieldChainingPredicate);
        Assert.Same(indexedFields, indexKey.IndexedFields);
    }

    [Fact]
    public void Equality_SameCollectionReferenceAndPropertyValues_AreEqualWithMatchingHashCode()
    {
        // arrange
        IReadOnlyList<SearchSpecificationIndexedField> indexedFields =
        [
            new("ProviderName", "And", [new("Contains", "And")])
        ];

        SearchSpecificationIndexKey fromConstructor = new(
            "query",
            "And",
            indexedFields);

        SearchSpecificationIndexKey fromInit = new()
        {
            SearchTermKey = "query",
            FieldChainingPredicate = "And",
            IndexedFields = indexedFields
        };

        // assert
        Assert.Equal(fromConstructor, fromInit);
        Assert.True(fromConstructor == fromInit);
        Assert.False(fromConstructor != fromInit);
        Assert.Equal(fromConstructor.GetHashCode(), fromInit.GetHashCode());
    }

    [Fact]
    public void Equality_DifferentPropertyValues_AreNotEqual()
    {
        // arrange
        IReadOnlyList<SearchSpecificationIndexedField> indexedFields =
        [
            new("ProviderName", "And", [new("Contains", "And")])
        ];

        SearchSpecificationIndexKey baseline = new(
            "query",
            "And",
            indexedFields);

        SearchSpecificationIndexKey differentSearchTermKey = baseline with { SearchTermKey = "term" };
        SearchSpecificationIndexKey differentFieldChainingPredicate = baseline with { FieldChainingPredicate = "Or" };

        // assert
        Assert.NotEqual(baseline, differentSearchTermKey);
        Assert.NotEqual(baseline, differentFieldChainingPredicate);
        Assert.True(baseline != differentSearchTermKey);
    }

    [Fact]
    public void Equality_DifferentIndexedFieldsInstancesWithEqualElements_AreNotEqualByReference()
    {
        // arrange
        SearchSpecificationIndexedField field = new("ProviderName", "And", [new("Contains", "And")]);

        SearchSpecificationIndexKey first = new(
            "query",
            "And",
            [field]);

        SearchSpecificationIndexKey second = new(
            "query",
            "And",
            [field]);

        // assert
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void WithExpression_MutatesTargetPropertyWithoutModifyingOriginal()
    {
        // arrange
        IReadOnlyList<SearchSpecificationIndexedField> initialFields =
        [
            new("ProviderName", "And", [new("Contains", "And")])
        ];
        IReadOnlyList<SearchSpecificationIndexedField> updatedFields =
        [
            new("Postcode", "Or", [new("Exact")])
        ];

        SearchSpecificationIndexKey original = new(
            "query",
            "And",
            initialFields);

        // act
        SearchSpecificationIndexKey updated = original with { IndexedFields = updatedFields };

        // assert
        Assert.Equal("query", original.SearchTermKey);
        Assert.Equal("And", original.FieldChainingPredicate);
        Assert.Same(initialFields, original.IndexedFields);
        Assert.Same(updatedFields, updated.IndexedFields);
    }
}
