using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;
using DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Orchestration.TestDoubles;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Orchestration.Configured;

public sealed class ConfiguredSpecificationOrchestratorTests
{
    private readonly FieldSpecificationFactoryTestDouble<TestEntity> _fieldSpecFactory = new();
    private readonly ChainingPredicateRegistryTestDouble<TestEntity> _chainingRegistry = new();
    private readonly ProfileOptionsMonitorTestDouble _profileOptions = new();

    private ConfiguredSpecificationOrchestrator<TestEntity> CreateSut() =>
        new(
            _fieldSpecFactory.Object,
            _chainingRegistry.Object,
            _profileOptions.Object);

    [Fact]
    public void Constructor_NullFieldSpecFactory_ThrowsArgumentNullException()
    {
        // act & assert
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() =>
                new ConfiguredSpecificationOrchestrator<TestEntity>(
                    null!,
                    _chainingRegistry.Object,
                    _profileOptions.Object));

        Assert.Equal("fieldSpecFactory", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullChainingRegistry_ThrowsArgumentNullException()
    {
        // act & assert
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() =>
                new ConfiguredSpecificationOrchestrator<TestEntity>(
                    _fieldSpecFactory.Object,
                    null!,
                    _profileOptions.Object));

        Assert.Equal("chainingRegistry", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullProfileOptions_ThrowsArgumentNullException()
    {
        // act & assert
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() =>
                new ConfiguredSpecificationOrchestrator<TestEntity>(
                    _fieldSpecFactory.Object,
                    _chainingRegistry.Object,
                    null!));

        Assert.Equal("profileOptions", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Orchestrate_ByName_NullOrWhitespaceProfileName_ThrowsArgumentException(string? profileName)
    {
        // arrange
        ConfiguredSpecificationOrchestrator<TestEntity> sut = CreateSut();

        // act & assert
        Assert.ThrowsAny<ArgumentException>(() => sut.Orchestrate(profileName!));
        _profileOptions.VerifyNeverRequestedAnyProfile();
    }

    [Fact]
    public void Orchestrate_ByName_NullProfileReturned_ThrowsInvalidOperationException()
    {
        // arrange
        const string profileName = "missing-profile";
        _profileOptions.ReturnsProfile(profileName, null);

        ConfiguredSpecificationOrchestrator<TestEntity> sut = CreateSut();

        // act & assert
        InvalidOperationException exception =
            Assert.Throws<InvalidOperationException>(() =>
                sut.Orchestrate(profileName));

        Assert.Contains(profileName, exception.Message, StringComparison.Ordinal);
        _profileOptions.VerifyProfileRequestedOnce(profileName);
    }

    [Fact]
    public void Orchestrate_ByName_EmptyGroups_ThrowsInvalidOperationException()
    {
        // arrange
        const string profileName = "empty-groups-profile";
        ConfiguredSpecificationProfile profile = new() { SpecificationGroups = [] };
        _profileOptions.ReturnsProfile(profileName, profile);

        ConfiguredSpecificationOrchestrator<TestEntity> sut = CreateSut();

        // act & assert
        InvalidOperationException exception =
            Assert.Throws<InvalidOperationException>(() =>
                sut.Orchestrate(profileName));

        Assert.Contains(profileName, exception.Message, StringComparison.Ordinal);
        _profileOptions.VerifyProfileRequestedOnce(profileName);
    }

    [Fact]
    public void Orchestrate_ByName_ValidProfile_DelegatesToNamedOptionsAndBuildsSpecification()
    {
        // arrange
        const string profileName = "school-export";
        ISpecification<TestEntity> expectedSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => e.IsActive);

        ConfiguredSpecificationProfile profile = new()
        {
            SpecificationGroups =
            [
                new()
                {
                    GroupOperator = "AND",
                    Conditions =
                    [
                        new()
                        {
                            Field = "IsActive",
                            Behaviour = "exact",
                            Value = "true",
                            Operator = "AND"
                        }
                    ]
                }
            ]
        };

        _profileOptions.ReturnsProfile(profileName, profile);
        _fieldSpecFactory.ReturnsSpecification("IsActive", "exact", "true", expectedSpec);

        ConfiguredSpecificationOrchestrator<TestEntity> sut = CreateSut();

        // act
        ISpecification<TestEntity> actualSpec = sut.Orchestrate(profileName);

        // assert
        Assert.Same(expectedSpec, actualSpec);
        _profileOptions.VerifyProfileRequestedOnce(profileName);
        _fieldSpecFactory.VerifyCreatedOnce("IsActive", "exact", "true");
        _chainingRegistry.VerifyNoCalls();
    }

    [Fact]
    public void Orchestrate_NullProfile_ThrowsArgumentNullException()
    {
        // arrange
        ConfiguredSpecificationOrchestrator<TestEntity> sut = CreateSut();

        // act & assert
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() =>
            sut.Orchestrate((ConfiguredSpecificationProfile)null!));

        Assert.Equal("profile", exception.ParamName);
    }

    [Fact]
    public void Orchestrate_ProfileWithEmptyGroups_ThrowsInvalidOperationException()
    {
        // arrange
        ConfiguredSpecificationOrchestrator<TestEntity> sut = CreateSut();
        ConfiguredSpecificationProfile profile = new() { SpecificationGroups = [] };

        // act & assert
        Assert.Throws<InvalidOperationException>(() => sut.Orchestrate(profile));
    }

    [Fact]
    public void Orchestrate_ProfileWithOnlyEmptyConditionGroups_ThrowsInvalidOperationException()
    {
        // arrange
        ConfiguredSpecificationOrchestrator<TestEntity> sut = CreateSut();
        ConfiguredSpecificationProfile profile = new()
        {
            SpecificationGroups =
            [
                new() { GroupOperator = "AND", Conditions = [] },
                null!
            ]
        };

        // act & assert
        Assert.Throws<InvalidOperationException>(() => sut.Orchestrate(profile));
        _fieldSpecFactory.VerifyNoCalls();
        _chainingRegistry.VerifyNoCalls();
    }

    [Fact]
    public void Orchestrate_SingleConditionWithNullOperator_SeedsWithoutChaining()
    {
        // arrange
        ISpecification<TestEntity> expectedSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => e.Name == "Academy");
        ConfiguredSpecificationCondition condition = new()
        {
            Field = "Name",
            Behaviour = "exact",
            Value = "Academy",
            Operator = null
        };

        ConfiguredSpecificationProfile profile = new()
        {
            SpecificationGroups =
            [
                new()
                {
                    GroupOperator = null,
                    Conditions = [condition]
                }
            ]
        };

        _fieldSpecFactory.ReturnsSpecification("Name", "exact", "Academy", expectedSpec);

        ConfiguredSpecificationOrchestrator<TestEntity> sut = CreateSut();

        // act
        ISpecification<TestEntity> result = sut.Orchestrate(profile);

        // assert
        Assert.Same(expectedSpec, result);
        _fieldSpecFactory.VerifyCreatedOnce("Name", "exact", "Academy");
        _chainingRegistry.VerifyNoCalls();
    }

    [Fact]
    public void Orchestrate_MultipleConditionsInGroup_ChainsWithConditionOperatorOrDefaultAnd()
    {
        // arrange
        ISpecification<TestEntity> firstSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => e.IsActive);
        ISpecification<TestEntity> secondSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => e.Name == "Alpha");
        ISpecification<TestEntity> thirdSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => e.Name == "Beta");
        ISpecification<TestEntity> firstTwoCombined =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);
        ISpecification<TestEntity> allThreeCombined =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);

        _fieldSpecFactory
            .ReturnsSpecification("IsActive", "exact", "true", firstSpec)
            .ReturnsSpecification("Name", "exact", "Alpha", secondSpec)
            .ReturnsSpecification("Name", "exact", "Beta", thirdSpec);

        _chainingRegistry
            .ReturnsChained(firstSpec, secondSpec, "AND", firstTwoCombined)
            .ReturnsChained(firstTwoCombined, thirdSpec, "AND", allThreeCombined);

        ConfiguredSpecificationProfile profile = new()
        {
            SpecificationGroups =
            [
                new()
                {
                    GroupOperator = "AND",
                    Conditions =
                    [
                        new() { Field = "IsActive", Behaviour = "exact", Value = "true", Operator = "OR" },
                        new() { Field = "Name", Behaviour = "exact", Value = "Alpha", Operator = null },
                        new() { Field = "Name", Behaviour = "exact", Value = "Beta", Operator = "AND" }
                    ]
                }
            ]
        };

        ConfiguredSpecificationOrchestrator<TestEntity> sut = CreateSut();

        // act
        ISpecification<TestEntity> result = sut.Orchestrate(profile);

        // assert
        Assert.Same(allThreeCombined, result);
        _chainingRegistry.VerifyChainedOnce(firstSpec, secondSpec, "AND");
        _chainingRegistry.VerifyChainedOnce(firstTwoCombined, thirdSpec, "AND");
        _chainingRegistry.VerifyNoCalls();
    }

    [Fact]
    public void Orchestrate_MultipleGroups_ChainsGroupSpecsUsingGroupOperatorOrDefaultAnd()
    {
        // arrange
        ISpecification<TestEntity> groupOneSpecA =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => e.IsActive);
        ISpecification<TestEntity> groupOneSpecB =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => e.Name == "One");
        ISpecification<TestEntity> builtGroupOne =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);

        ISpecification<TestEntity> groupTwoSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => e.Name == "Two");
        ISpecification<TestEntity> groupThreeSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => e.Name == "Three");

        ISpecification<TestEntity> combinedGroupOneAndTwo =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);
        ISpecification<TestEntity> finalRootSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);

        _fieldSpecFactory
            .ReturnsSpecification("IsActive", "exact", "true", groupOneSpecA)
            .ReturnsSpecification("Name", "exact", "One", groupOneSpecB)
            .ReturnsSpecification("Name", "exact", "Two", groupTwoSpec)
            .ReturnsSpecification("Name", "exact", "Three", groupThreeSpec);

        _chainingRegistry
            .ReturnsChained(groupOneSpecA, groupOneSpecB, "OR", builtGroupOne)
            .ReturnsChained(builtGroupOne, groupTwoSpec, "AND", combinedGroupOneAndTwo)
            .ReturnsChained(combinedGroupOneAndTwo, groupThreeSpec, "AND", finalRootSpec);

        ConfiguredSpecificationProfile profile = new()
        {
            SpecificationGroups =
            [
                new()
                {
                    GroupOperator = "OR",
                    Conditions =
                    [
                        new() { Field = "IsActive", Behaviour = "exact", Value = "true", Operator = null },
                        new() { Field = "Name", Behaviour = "exact", Value = "One", Operator = "OR" }
                    ]
                },
                new()
                {
                    GroupOperator = null,
                    Conditions =
                    [
                        new() { Field = "Name", Behaviour = "exact", Value = "Two", Operator = null }
                    ]
                },
                new()
                {
                    GroupOperator = "AND",
                    Conditions =
                    [
                        new() { Field = "Name", Behaviour = "exact", Value = "Three", Operator = null }
                    ]
                }
            ]
        };

        ConfiguredSpecificationOrchestrator<TestEntity> sut = CreateSut();

        // act
        ISpecification<TestEntity> result = sut.Orchestrate(profile);

        // assert
        Assert.Same(finalRootSpec, result);
        _chainingRegistry.VerifyChainedOnce(groupOneSpecA, groupOneSpecB, "OR");
        _chainingRegistry.VerifyChainedOnce(builtGroupOne, groupTwoSpec, "AND");
        _chainingRegistry.VerifyChainedOnce(combinedGroupOneAndTwo, groupThreeSpec, "AND");
        _chainingRegistry.VerifyNoCalls();
    }

    [Fact]
    public void Orchestrate_NullConditionInGroup_ThrowsArgumentNullException()
    {
        // arrange
        ConfiguredSpecificationOrchestrator<TestEntity> sut = CreateSut();
        ConfiguredSpecificationProfile profile = new()
        {
            SpecificationGroups =
            [
                new()
                {
                    GroupOperator = "AND",
                    Conditions = [null!]
                }
            ]
        };

        // act & assert
        Assert.Throws<ArgumentNullException>(() => sut.Orchestrate(profile));
    }

    public sealed class TestEntity
    {
        public string Name { get; init; } = string.Empty;
        public bool IsActive { get; init; }
    }
}
