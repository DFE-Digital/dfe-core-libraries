using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Orchestration.Configured.Options;

public sealed class ConfiguredSpecificationConditionTests
{
    [Fact]
    public void DefaultConstructor_SetsExpectedDefaults()
    {
        // act
        ConfiguredSpecificationCondition condition = new();

        // assert
        Assert.Equal(string.Empty, condition.Field);
        Assert.Equal(string.Empty, condition.Value);
        Assert.Null(condition.Operator);
        Assert.Equal("exact", condition.Behaviour);
    }

    [Fact]
    public void InitProperties_AssignsSpecifiedValues()
    {
        // act
        ConfiguredSpecificationCondition condition = new()
        {
            Field = "ProviderName",
            Value = "Academy",
            Operator = "Contains",
            Behaviour = "case-insensitive"
        };

        // assert
        Assert.Equal("ProviderName", condition.Field);
        Assert.Equal("Academy", condition.Value);
        Assert.Equal("Contains", condition.Operator);
        Assert.Equal("case-insensitive", condition.Behaviour);
    }

    [Fact]
    public void Equality_SamePropertyValues_AreEqualWithMatchingHashCode()
    {
        // arrange
        ConfiguredSpecificationCondition first = new()
        {
            Field = "ProviderName",
            Value = "Academy",
            Operator = "Equals",
            Behaviour = "exact"
        };

        ConfiguredSpecificationCondition second = new()
        {
            Field = "ProviderName",
            Value = "Academy",
            Operator = "Equals",
            Behaviour = "exact"
        };

        // assert
        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.False(first != second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Equality_DifferentPropertyValues_AreNotEqual()
    {
        // arrange
        ConfiguredSpecificationCondition baseline = new()
        {
            Field = "ProviderName",
            Value = "Academy",
            Operator = "Equals",
            Behaviour = "exact"
        };

        ConfiguredSpecificationCondition differentField = baseline with { Field = "Ukprn" };
        ConfiguredSpecificationCondition differentValue = baseline with { Value = "Other" };
        ConfiguredSpecificationCondition differentOperator = baseline with { Operator = null };
        ConfiguredSpecificationCondition differentBehaviour = baseline with { Behaviour = "wildcard" };

        // assert
        Assert.NotEqual(baseline, differentField);
        Assert.NotEqual(baseline, differentValue);
        Assert.NotEqual(baseline, differentOperator);
        Assert.NotEqual(baseline, differentBehaviour);
        Assert.True(baseline != differentValue);
    }

    [Fact]
    public void WithExpression_MutatesTargetPropertyWithoutModifyingOriginal()
    {
        // arrange
        ConfiguredSpecificationCondition original = new()
        {
            Field = "ProviderName",
            Value = "Academy",
            Operator = "Equals",
            Behaviour = "exact"
        };

        // act
        ConfiguredSpecificationCondition updated = original with { Value = "College" };

        // assert
        Assert.Equal("Academy", original.Value);
        Assert.Equal("College", updated.Value);
        Assert.Equal(original.Field, updated.Field);
        Assert.Equal(original.Operator, updated.Operator);
        Assert.Equal(original.Behaviour, updated.Behaviour);
    }
}
