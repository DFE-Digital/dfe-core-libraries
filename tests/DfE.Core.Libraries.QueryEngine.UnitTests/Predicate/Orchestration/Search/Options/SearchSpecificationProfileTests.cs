using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search.Options;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Orchestration.Search.Options;

public sealed class SearchSpecificationProfileTests
{
    [Fact]
    public void ParameterlessConstructor_DefaultsKeysToNull()
    {
        // act
        SearchSpecificationProfile profile = new();

        // assert
        Assert.Null(profile.Keys);
    }

    [Fact]
    public void ParameterizedConstructor_WithKeys_AssignsKeys()
    {
        // arrange
        IReadOnlyList<SearchSpecificationIndexKey> keys =
        [
            new("query", "And", [new("ProviderName", "And", [new("Contains", "And")])])
        ];

        // act
        SearchSpecificationProfile profile = new(keys);

        // assert
        Assert.Same(keys, profile.Keys);
    }

    [Fact]
    public void ParameterizedConstructor_WithNullKeys_AssignsNull()
    {
        // act
        SearchSpecificationProfile profile = new(null);

        // assert
        Assert.Null(profile.Keys);
    }

    [Fact]
    public void InitProperty_AssignsSpecifiedKeys()
    {
        // arrange
        IReadOnlyList<SearchSpecificationIndexKey> keys =
        [
            new("searchTerm", "Or", [])
        ];

        // act
        SearchSpecificationProfile profile = new()
        {
            Keys = keys
        };

        // assert
        Assert.Same(keys, profile.Keys);
    }

    [Fact]
    public void Equality_SameKeysReference_AreEqualWithMatchingHashCode()
    {
        // arrange
        IReadOnlyList<SearchSpecificationIndexKey> keys =
        [
            new("query", "And", [new("ProviderName", "And", [new("Contains", "And")])])
        ];

        SearchSpecificationProfile fromConstructor = new(keys);
        SearchSpecificationProfile fromInit = new() { Keys = keys };

        // assert
        Assert.Equal(fromConstructor, fromInit);
        Assert.True(fromConstructor == fromInit);
        Assert.False(fromConstructor != fromInit);
        Assert.Equal(fromConstructor.GetHashCode(), fromInit.GetHashCode());
    }

    [Fact]
    public void Equality_DifferentKeysInstancesWithEqualElements_AreNotEqualByReference()
    {
        // arrange
        SearchSpecificationIndexKey key = new("query", "And", [new("ProviderName", "And", [new("Contains", "And")])]);

        SearchSpecificationProfile first = new([key]);
        SearchSpecificationProfile second = new([key]);

        // assert
        Assert.NotEqual(first, second);
        Assert.True(first != second);
    }

    [Fact]
    public void Equality_NullVsEmptyKeys_AreNotEqual()
    {
        // arrange
        SearchSpecificationProfile withNull = new();
        SearchSpecificationProfile withEmpty = new([]);

        // assert
        Assert.NotEqual(withNull, withEmpty);
    }

    [Fact]
    public void WithExpression_MutatesKeysWithoutModifyingOriginal()
    {
        // arrange
        IReadOnlyList<SearchSpecificationIndexKey> initialKeys =
        [
            new("query", "And", [])
        ];
        IReadOnlyList<SearchSpecificationIndexKey> updatedKeys =
        [
            new("term", "Or", [])
        ];

        SearchSpecificationProfile original = new(initialKeys);

        // act
        SearchSpecificationProfile updated = original with { Keys = updatedKeys };

        // assert
        Assert.Same(initialKeys, original.Keys);
        Assert.Same(updatedKeys, updated.Keys);
    }
}
