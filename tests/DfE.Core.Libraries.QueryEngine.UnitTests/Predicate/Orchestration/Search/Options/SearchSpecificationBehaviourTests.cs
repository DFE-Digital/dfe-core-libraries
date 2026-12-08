using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search.Options;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Orchestration.Search.Options;

public sealed class SearchSpecificationBehaviourTests
{
    [Fact]
    public void ParameterlessConstructor_SetsExpectedDefaults()
    {
        // act
        SearchSpecificationBehaviour behaviour = new();

        // assert
        Assert.Equal(string.Empty, behaviour.Name);
        Assert.Null(behaviour.ChainingPredicate);
    }

    [Fact]
    public void ParameterizedConstructor_WithChainingPredicate_SetsNameAndChainingPredicate()
    {
        // act
        SearchSpecificationBehaviour behaviour = new("Contains", "And");

        // assert
        Assert.Equal("Contains", behaviour.Name);
        Assert.Equal("And", behaviour.ChainingPredicate);
    }

    [Fact]
    public void ParameterizedConstructor_WithoutChainingPredicate_DefaultsChainingPredicateToNull()
    {
        // act
        SearchSpecificationBehaviour behaviour = new("Exact");

        // assert
        Assert.Equal("Exact", behaviour.Name);
        Assert.Null(behaviour.ChainingPredicate);
    }

    [Fact]
    public void InitProperties_AssignsSpecifiedValues()
    {
        // act
        SearchSpecificationBehaviour behaviour = new()
        {
            Name = "StartsWith",
            ChainingPredicate = "Or"
        };

        // assert
        Assert.Equal("StartsWith", behaviour.Name);
        Assert.Equal("Or", behaviour.ChainingPredicate);
    }

    [Fact]
    public void Equality_SamePropertyValues_AreEqualWithMatchingHashCode()
    {
        // arrange
        SearchSpecificationBehaviour fromConstructor = new("Contains", "And");
        SearchSpecificationBehaviour fromInit = new()
        {
            Name = "Contains",
            ChainingPredicate = "And"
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
        SearchSpecificationBehaviour baseline = new("Contains", "And");
        SearchSpecificationBehaviour differentName = baseline with { Name = "EndsWith" };
        SearchSpecificationBehaviour differentPredicate = baseline with { ChainingPredicate = "Or" };
        SearchSpecificationBehaviour nullPredicate = baseline with { ChainingPredicate = null };

        // assert
        Assert.NotEqual(baseline, differentName);
        Assert.NotEqual(baseline, differentPredicate);
        Assert.NotEqual(baseline, nullPredicate);
        Assert.True(baseline != differentName);
    }

    [Fact]
    public void WithExpression_MutatesTargetPropertyWithoutModifyingOriginal()
    {
        // arrange
        SearchSpecificationBehaviour original = new("Contains", "And");

        // act
        SearchSpecificationBehaviour updated = original with { ChainingPredicate = "Or" };

        // assert
        Assert.Equal("Contains", original.Name);
        Assert.Equal("And", original.ChainingPredicate);
        Assert.Equal("Contains", updated.Name);
        Assert.Equal("Or", updated.ChainingPredicate);
    }
}
