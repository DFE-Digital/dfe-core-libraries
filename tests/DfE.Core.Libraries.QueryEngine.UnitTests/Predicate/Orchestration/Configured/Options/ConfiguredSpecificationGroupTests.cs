using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Orchestration.Configured.Options;

public sealed class ConfiguredSpecificationGroupTests
{
    [Fact]
    public void DefaultConstructor_SetsExpectedDefaults()
    {
        // act
        ConfiguredSpecificationGroup group = new();

        // assert
        Assert.Null(group.GroupOperator);
        Assert.NotNull(group.Conditions);
        Assert.Empty(group.Conditions);
    }

    [Fact]
    public void InitProperties_AssignsSpecifiedValues()
    {
        // arrange
        IReadOnlyList<ConfiguredSpecificationCondition> conditions =
        [
            new()
            {
                Field = "ProviderName",
                Value = "Academy",
                Operator = "Contains",
                Behaviour = "exact"
            }
        ];

        // act
        ConfiguredSpecificationGroup group = new()
        {
            GroupOperator = "And",
            Conditions = conditions
        };

        // assert
        Assert.Equal("And", group.GroupOperator);
        Assert.Same(conditions, group.Conditions);
    }

    [Fact]
    public void Equality_SameReferences_AreEqualWithMatchingHashCode()
    {
        // arrange
        IReadOnlyList<ConfiguredSpecificationCondition> conditions =
        [
            new()
            {
                Field = "Ukprn",
                Value = "10000001",
                Operator = "Equals",
                Behaviour = "exact"
            }
        ];

        ConfiguredSpecificationGroup first = new()
        {
            GroupOperator = "Or",
            Conditions = conditions
        };

        ConfiguredSpecificationGroup second = new()
        {
            GroupOperator = "Or",
            Conditions = conditions
        };

        // assert
        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.False(first != second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Equality_DifferentGroupOperator_AreNotEqual()
    {
        // arrange
        ConfiguredSpecificationGroup first = new() { GroupOperator = "And" };
        ConfiguredSpecificationGroup second = new() { GroupOperator = "Or" };

        // assert
        Assert.NotEqual(first, second);
        Assert.True(first != second);
    }

    [Fact]
    public void Equality_DifferentConditionListInstancesWithEqualElements_AreNotEqualByReference()
    {
        // arrange
        ConfiguredSpecificationCondition condition = new()
        {
            Field = "ProviderName",
            Value = "Academy",
            Operator = "Equals",
            Behaviour = "exact"
        };

        ConfiguredSpecificationGroup first = new()
        {
            GroupOperator = "And",
            Conditions = [condition]
        };

        ConfiguredSpecificationGroup second = new()
        {
            GroupOperator = "And",
            Conditions = [condition]
        };

        // assert
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void WithExpression_MutatesTargetPropertyWithoutModifyingOriginal()
    {
        // arrange
        ConfiguredSpecificationCondition condition = new()
        {
            Field = "ProviderName",
            Value = "Academy",
            Operator = "Equals",
            Behaviour = "exact"
        };

        ConfiguredSpecificationGroup original = new()
        {
            GroupOperator = "And",
            Conditions = [condition]
        };

        // act
        ConfiguredSpecificationGroup updated = original with { GroupOperator = "Or" };

        // assert
        Assert.Equal("And", original.GroupOperator);
        Assert.Equal("Or", updated.GroupOperator);
        Assert.Same(original.Conditions, updated.Conditions);
    }
}
