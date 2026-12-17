using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Orchestration.Configured.Options;

public sealed class ConfiguredSpecificationProfileTests
{
    [Fact]
    public void DefaultConstructor_SetsExpectedDefaults()
    {
        // act
        ConfiguredSpecificationProfile profile = new();

        // assert
        Assert.NotNull(profile.SelectedColumns);
        Assert.Empty(profile.SelectedColumns);
        Assert.NotNull(profile.SpecificationGroups);
        Assert.Empty(profile.SpecificationGroups);
    }

    [Fact]
    public void InitProperties_AssignsSpecifiedValues()
    {
        // arrange
        IReadOnlyList<string> selectedColumns = ["ProviderName", "Ukprn"];
        IReadOnlyList<ConfiguredSpecificationGroup> groups =
        [
            new()
            {
                GroupOperator = "And",
                Conditions =
                [
                    new()
                    {
                        Field = "ProviderName",
                        Value = "Academy",
                        Operator = "Contains",
                        Behaviour = "exact"
                    }
                ]
            }
        ];

        // act
        ConfiguredSpecificationProfile profile = new()
        {
            SelectedColumns = selectedColumns,
            SpecificationGroups = groups
        };

        // assert
        Assert.Same(selectedColumns, profile.SelectedColumns);
        Assert.Same(groups, profile.SpecificationGroups);
    }

    [Fact]
    public void Equality_SameCollectionReferences_AreEqualWithMatchingHashCode()
    {
        // arrange
        IReadOnlyList<string> selectedColumns = ["ProviderName"];
        IReadOnlyList<ConfiguredSpecificationGroup> groups =
        [
            new() { GroupOperator = "And" }
        ];

        ConfiguredSpecificationProfile first = new()
        {
            SelectedColumns = selectedColumns,
            SpecificationGroups = groups
        };

        ConfiguredSpecificationProfile second = new()
        {
            SelectedColumns = selectedColumns,
            SpecificationGroups = groups
        };

        // assert
        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.False(first != second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Equality_DifferentCollectionInstancesWithEqualElements_AreNotEqualByReference()
    {
        // arrange
        ConfiguredSpecificationGroup group = new() { GroupOperator = "And" };

        ConfiguredSpecificationProfile first = new()
        {
            SelectedColumns = ["ProviderName"],
            SpecificationGroups = [group]
        };

        ConfiguredSpecificationProfile second = new()
        {
            SelectedColumns = ["ProviderName"],
            SpecificationGroups = [group]
        };

        // assert
        Assert.NotEqual(first, second);
        Assert.True(first != second);
    }

    [Fact]
    public void WithExpression_MutatesTargetPropertyWithoutModifyingOriginal()
    {
        // arrange
        IReadOnlyList<string> initialColumns = ["ProviderName"];
        IReadOnlyList<string> updatedColumns = ["ProviderName", "Postcode"];
        IReadOnlyList<ConfiguredSpecificationGroup> groups =
        [
            new() { GroupOperator = "Or" }
        ];

        ConfiguredSpecificationProfile original = new()
        {
            SelectedColumns = initialColumns,
            SpecificationGroups = groups
        };

        // act
        ConfiguredSpecificationProfile updated = original with { SelectedColumns = updatedColumns };

        // assert
        Assert.Same(initialColumns, original.SelectedColumns);
        Assert.Same(updatedColumns, updated.SelectedColumns);
        Assert.Same(groups, updated.SpecificationGroups);
    }
}
