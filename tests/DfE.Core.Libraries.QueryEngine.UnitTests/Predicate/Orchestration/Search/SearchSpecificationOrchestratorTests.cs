using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search.Options;
using DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Orchestration.TestDoubles;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Orchestration.Search;

public sealed class SearchSpecificationOrchestratorTests
{
    private readonly FieldSpecificationFactoryTestDouble<TestEntity> _fieldSpecFactory = new();
    private readonly ChainingPredicateRegistryTestDouble<TestEntity> _chainingRegistry = new();
    private readonly SearchProfileOptionsTestDouble _searchConfiguration = new();

    private SearchSpecificationOrchestrator<TestEntity> CreateSut(
        SearchSpecificationProfile? profile = null)
    {
        _searchConfiguration.ReturnsProfile(profile ?? new SearchSpecificationProfile());
        return new SearchSpecificationOrchestrator<TestEntity>(
            _fieldSpecFactory.Object,
            _chainingRegistry.Object,
            _searchConfiguration.Object);
    }

    [Fact]
    public void Constructor_NullFieldSpecFactory_ThrowsArgumentNullException()
    {
        _searchConfiguration.ReturnsProfile(new SearchSpecificationProfile());

        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() =>
            new SearchSpecificationOrchestrator<TestEntity>(
                null!,
                _chainingRegistry.Object,
                _searchConfiguration.Object));

        Assert.Equal("fieldSpecFactory", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullChainingRegistry_ThrowsArgumentNullException()
    {
        _searchConfiguration.ReturnsProfile(new SearchSpecificationProfile());

        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() =>
            new SearchSpecificationOrchestrator<TestEntity>(
                _fieldSpecFactory.Object,
                null!,
                _searchConfiguration.Object));

        Assert.Equal("chainingRegistry", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullSearchConfiguration_ThrowsArgumentNullException()
    {
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() =>
            new SearchSpecificationOrchestrator<TestEntity>(
                _fieldSpecFactory.Object,
                _chainingRegistry.Object,
                null!));

        Assert.Equal("searchConfiguration", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullProfileValue_ThrowsInvalidOperationException()
    {
        _searchConfiguration.ReturnsProfile(null);

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            new SearchSpecificationOrchestrator<TestEntity>(
                _fieldSpecFactory.Object,
                _chainingRegistry.Object,
                _searchConfiguration.Object));

        Assert.Contains(nameof(SearchSpecificationProfile), exception.Message, StringComparison.Ordinal);
        _searchConfiguration.VerifyValueAccessedOnce();
    }

    [Fact]
    public void Orchestrate_NullSearchTerms_ThrowsArgumentNullException()
    {
        SearchSpecificationOrchestrator<TestEntity> sut = CreateSut();

        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() =>
            sut.Orchestrate(null!));

        Assert.Equal("searchTerms", exception.ParamName);
    }

    [Fact]
    public void Orchestrate_EmptyOrWhitespaceOnlySearchTerms_ThrowsInvalidOperationException()
    {
        SearchSpecificationOrchestrator<TestEntity> sut = CreateSut(
            new SearchSpecificationProfile(
            [
                new("q", "AND", [new("Name", "AND", [new("Contains", "AND")])])
            ]));

        SearchTerm[] terms =
        [
            null!,
            new("q", ""),
            new("q", "   ")
        ];

        Assert.Throws<InvalidOperationException>(() => sut.Orchestrate(terms));
        _fieldSpecFactory.VerifyNoCalls();
        _chainingRegistry.VerifyNoCalls();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Orchestrate_NullOrWhitespaceTermKey_ThrowsArgumentException(string? key)
    {
        SearchSpecificationOrchestrator<TestEntity> sut = CreateSut(
            new SearchSpecificationProfile(
            [
                new("q", "AND", [new("Name", "AND", [new("Contains", "AND")])])
            ]));

        Assert.ThrowsAny<ArgumentException>(() =>
            sut.Orchestrate([new(key!, "Academy")]));
    }

    [Fact]
    public void Orchestrate_UnconfiguredKey_ThrowsKeyNotFoundException()
    {
        SearchSpecificationOrchestrator<TestEntity> sut = CreateSut(
            new SearchSpecificationProfile(
            [
                new("q", "AND", [new("Name", "AND", [new("Contains", "AND")])])
            ]));

        KeyNotFoundException exception = Assert.Throws<KeyNotFoundException>(() =>
            sut.Orchestrate([new("unknownKey", "Academy")]));

        Assert.Contains("unknownKey", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Orchestrate_KeyWithNullOrEmptyIndexedFields_ThrowsInvalidOperationException()
    {
        SearchSpecificationProfile profile = new(
        [
            new("emptyFields", "AND", []),
            new("nullFields", "AND", null!)
        ]);

        SearchSpecificationOrchestrator<TestEntity> sut = CreateSut(profile);

        Assert.Throws<InvalidOperationException>(() => sut.Orchestrate([new("emptyFields", "abc")]));
        Assert.Throws<InvalidOperationException>(() => sut.Orchestrate([new("nullFields", "abc")]));
    }

    [Fact]
    public void Orchestrate_SingleTermSingleFieldSingleBehaviour_MatchesKeyCaseInsensitivelyAndChainsFromNull()
    {
        ISpecification<TestEntity> leafSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => e.Name.Contains("Academy"));
        ISpecification<TestEntity> fieldSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);
        ISpecification<TestEntity> termSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);
        ISpecification<TestEntity> rootSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);

        SearchSpecificationProfile profile = new(
        [
            new(
                "SearchTerm",
                "OR",
                [
                    new(
                        "Name",
                        "AND",
                        [
                            new("Contains", chainingPredicate: null)
                        ])
                ])
        ]);

        _fieldSpecFactory.ReturnsSpecification("Name", "Contains", "Academy", leafSpec);

        // 1. Behaviour loop: Chain(null, leafSpec, field.DefaultBehaviourChainingPredicate)
        // 2. Field aggregate: Chain(null, fieldSpec, keyConfig.FieldChainingPredicate)
        // 3. Term aggregate: Chain(null, termSpec, "AND")
        _chainingRegistry
            .ReturnsChained(null!, leafSpec, "AND", fieldSpec)
            .ReturnsChained(null!, fieldSpec, "OR", termSpec)
            .ReturnsChained(null!, termSpec, "AND", rootSpec);

        SearchSpecificationOrchestrator<TestEntity> sut = CreateSut(profile);

        ISpecification<TestEntity> result = sut.Orchestrate([new("searchterm", "Academy")]);

        Assert.Same(rootSpec, result);
        _fieldSpecFactory.VerifyCreatedOnce("Name", "Contains", "Academy");
        _chainingRegistry.VerifyChainedOnce(null!, leafSpec, "AND");
        _chainingRegistry.VerifyChainedOnce(null!, fieldSpec, "OR");
        _chainingRegistry.VerifyChainedOnce(null!, termSpec, "AND");
        _chainingRegistry.VerifyNoCalls();
    }

    [Fact]
    public void Orchestrate_MultipleBehavioursAndFields_UsesBehaviourOverrideOrFieldDefaultAndChainingPredicates()
    {
        ISpecification<TestEntity> nameContainsLeaf =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);
        ISpecification<TestEntity> nameStartsWithLeaf =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);
        ISpecification<TestEntity> nameAfterFirstBehaviour =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);
        ISpecification<TestEntity> builtNameFieldSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);

        ISpecification<TestEntity> postcodeExactLeaf =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);
        ISpecification<TestEntity> builtPostcodeFieldSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);

        ISpecification<TestEntity> combinedFieldsSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);
        ISpecification<TestEntity> rootSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);

        SearchSpecificationProfile profile = new(
        [
            new(
            "q",
            "OR",
            [
                new(
                    "Name",
                    "AND",
                    [
                        new("Contains", "AND"),
                        new("StartsWith", "OR")
                    ]),
                new(
                    "Postcode",
                    "AND",
                    [
                        new("Exact", null)
                    ])
            ])
        ]);

        _fieldSpecFactory
            .ReturnsSpecification("Name", "Contains", "NE1", nameContainsLeaf)
            .ReturnsSpecification("Name", "StartsWith", "NE1", nameStartsWithLeaf)
            .ReturnsSpecification("Postcode", "Exact", "NE1", postcodeExactLeaf);

        _chainingRegistry
            .ReturnsChained(null!, nameContainsLeaf, "AND", nameAfterFirstBehaviour)
            .ReturnsChained(nameAfterFirstBehaviour, nameStartsWithLeaf, "OR", builtNameFieldSpec)
            .ReturnsChained(null!, postcodeExactLeaf, "AND", builtPostcodeFieldSpec)
            .ReturnsChained(null!, builtNameFieldSpec, "OR", combinedFieldsSpec)
            .ReturnsChained(combinedFieldsSpec, builtPostcodeFieldSpec, "OR", combinedFieldsSpec)
            .ReturnsChained(null!, combinedFieldsSpec, "AND", rootSpec);

        SearchSpecificationOrchestrator<TestEntity> sut = CreateSut(profile);

        ISpecification<TestEntity> result = sut.Orchestrate([new("q", "NE1")]);

        Assert.Same(rootSpec, result);
        _chainingRegistry.VerifyChainedOnce(null!, nameContainsLeaf, "AND");
        _chainingRegistry.VerifyChainedOnce(nameAfterFirstBehaviour, nameStartsWithLeaf, "OR");
        _chainingRegistry.VerifyChainedOnce(null!, postcodeExactLeaf, "AND");
        _chainingRegistry.VerifyChainedOnce(null!, builtNameFieldSpec, "OR");
        _chainingRegistry.VerifyChainedOnce(combinedFieldsSpec, builtPostcodeFieldSpec, "OR");
        _chainingRegistry.VerifyChainedOnce(null!, combinedFieldsSpec, "AND");
        _chainingRegistry.VerifyNoCalls();
    }

    [Fact]
    public void Orchestrate_MultipleSearchTerms_ChainsTermsWithAndOperator()
    {
        ISpecification<TestEntity> firstLeaf =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);
        ISpecification<TestEntity> firstFieldSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);
        ISpecification<TestEntity> firstTermSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);

        ISpecification<TestEntity> secondLeaf =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);
        ISpecification<TestEntity> secondFieldSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);
        ISpecification<TestEntity> secondTermSpec =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);

        ISpecification<TestEntity> afterFirstTerm =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);
        ISpecification<TestEntity> afterSecondTerm =
            SpecificationTestDouble<TestEntity>.FromPredicate(e => true);

        SearchSpecificationProfile profile = new(
        [
            new("name", "OR", [new("Name", "AND", [new("Contains", "AND")])]),
        new("town", "AND", [new("Town", "OR", [new("Equals", "AND")])])
        ]);

        _fieldSpecFactory
            .ReturnsSpecification("Name", "Contains", "College", firstLeaf)
            .ReturnsSpecification("Town", "Equals", "Newcastle", secondLeaf);

        _chainingRegistry
            .ReturnsChained(null!, firstLeaf, "AND", firstFieldSpec)
            .ReturnsChained(null!, firstFieldSpec, "OR", firstTermSpec)
            .ReturnsChained(null!, firstTermSpec, "AND", afterFirstTerm)
            .ReturnsChained(null!, secondLeaf, "AND", secondFieldSpec)
            .ReturnsChained(null!, secondFieldSpec, "AND", secondTermSpec)
            .ReturnsChained(afterFirstTerm, secondTermSpec, "AND", afterSecondTerm);

        SearchSpecificationOrchestrator<TestEntity> sut = CreateSut(profile);

        ISpecification<TestEntity> result = sut.Orchestrate(
            [
                new("name", "College"),
            new("town", "Newcastle")
            ]);

        Assert.Same(afterSecondTerm, result);
        _chainingRegistry.VerifyChainedOnce(null!, firstLeaf, "AND");
        _chainingRegistry.VerifyChainedOnce(null!, firstFieldSpec, "OR");
        _chainingRegistry.VerifyChainedOnce(null!, firstTermSpec, "AND");
        _chainingRegistry.VerifyChainedOnce(null!, secondLeaf, "AND");
        _chainingRegistry.VerifyChainedOnce(null!, secondFieldSpec, "AND");
        _chainingRegistry.VerifyChainedOnce(afterFirstTerm, secondTermSpec, "AND");
        _chainingRegistry.VerifyNoCalls();
    }

    public sealed class TestEntity
    {
        public string Name { get; init; } = string.Empty;
        public string Town { get; init; } = string.Empty;
        public string Postcode { get; init; } = string.Empty;
    }
}
