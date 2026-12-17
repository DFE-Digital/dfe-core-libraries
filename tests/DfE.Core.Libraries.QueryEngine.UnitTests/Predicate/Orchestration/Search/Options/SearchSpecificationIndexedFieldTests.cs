using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search.Options;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Orchestration.Search.Options;

public sealed class SearchSpecificationIndexedFieldTests
{
    [Fact]
    public void ParameterlessConstructor_SetsExpectedDefaults()
    {
        // act
        SearchSpecificationIndexedField indexedField = new();

        // assert
        Assert.Equal(string.Empty, indexedField.FieldName);
        Assert.Equal(string.Empty, indexedField.DefaultBehaviourChainingPredicate);
        Assert.NotNull(indexedField.SearchBehaviours);
        Assert.Empty(indexedField.SearchBehaviours);
    }

    [Fact]
    public void ParameterizedConstructor_AssignsSpecifiedValues()
    {
        // arrange
        IReadOnlyList<SearchSpecificationBehaviour> behaviours =
        [
            new("Contains", "And"),
            new("StartsWith", "Or")
        ];

        // act
        SearchSpecificationIndexedField indexedField = new(
            "ProviderName",
            "And",
            behaviours);

        // assert
        Assert.Equal("ProviderName", indexedField.FieldName);
        Assert.Equal("And", indexedField.DefaultBehaviourChainingPredicate);
        Assert.Same(behaviours, indexedField.SearchBehaviours);
    }

    [Fact]
    public void InitProperties_AssignsSpecifiedValues()
    {
        // arrange
        IReadOnlyList<SearchSpecificationBehaviour> behaviours =
        [
            new("Exact")
        ];

        // act
        SearchSpecificationIndexedField indexedField = new()
        {
            FieldName = "Ukprn",
            DefaultBehaviourChainingPredicate = "Or",
            SearchBehaviours = behaviours
        };

        // assert
        Assert.Equal("Ukprn", indexedField.FieldName);
        Assert.Equal("Or", indexedField.DefaultBehaviourChainingPredicate);
        Assert.Same(behaviours, indexedField.SearchBehaviours);
    }

    [Fact]
    public void Equality_SameCollectionReferenceAndPropertyValues_AreEqualWithMatchingHashCode()
    {
        // arrange
        IReadOnlyList<SearchSpecificationBehaviour> behaviours =
        [
            new("Contains", "And")
        ];

        SearchSpecificationIndexedField fromConstructor = new(
            "ProviderName",
            "And",
            behaviours);

        SearchSpecificationIndexedField fromInit = new()
        {
            FieldName = "ProviderName",
            DefaultBehaviourChainingPredicate = "And",
            SearchBehaviours = behaviours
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
        IReadOnlyList<SearchSpecificationBehaviour> behaviours =
        [
            new("Contains", "And")
        ];

        SearchSpecificationIndexedField baseline = new(
            "ProviderName",
            "And",
            behaviours);

        SearchSpecificationIndexedField differentFieldName = baseline with { FieldName = "Postcode" };
        SearchSpecificationIndexedField differentDefaultPredicate = baseline with { DefaultBehaviourChainingPredicate = "Or" };

        // assert
        Assert.NotEqual(baseline, differentFieldName);
        Assert.NotEqual(baseline, differentDefaultPredicate);
        Assert.True(baseline != differentFieldName);
    }

    [Fact]
    public void Equality_DifferentSearchBehavioursInstancesWithEqualElements_AreNotEqualByReference()
    {
        // arrange
        SearchSpecificationBehaviour behaviour = new("Contains", "And");

        SearchSpecificationIndexedField first = new(
            "ProviderName",
            "And",
            [behaviour]);

        SearchSpecificationIndexedField second = new(
            "ProviderName",
            "And",
            [behaviour]);

        // assert
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void WithExpression_MutatesTargetPropertyWithoutModifyingOriginal()
    {
        // arrange
        IReadOnlyList<SearchSpecificationBehaviour> initialBehaviours = [new("Contains", "And")];
        IReadOnlyList<SearchSpecificationBehaviour> updatedBehaviours = [new("StartsWith", "Or")];

        SearchSpecificationIndexedField original = new(
            "ProviderName",
            "And",
            initialBehaviours);

        // act
        SearchSpecificationIndexedField updated = original with { SearchBehaviours = updatedBehaviours };

        // assert
        Assert.Equal("ProviderName", original.FieldName);
        Assert.Equal("And", original.DefaultBehaviourChainingPredicate);
        Assert.Same(initialBehaviours, original.SearchBehaviours);
        Assert.Same(updatedBehaviours, updated.SearchBehaviours);
    }
}
