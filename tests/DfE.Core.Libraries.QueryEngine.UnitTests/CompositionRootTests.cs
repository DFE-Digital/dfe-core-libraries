using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Factories;
using DfE.Core.Libraries.QueryEngine.UnitTests.TestDoubles;
using static DfE.Core.Libraries.QueryEngine.UnitTests.TestDoubles.FieldSpecificationFactoryTestDouble;


namespace DfE.Core.Libraries.QueryEngine.UnitTests;

public sealed class FieldSpecificationFactoryTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WhenFieldNameIsNullOrWhitespace_ThrowsArgumentException(string? fieldName)
    {
        // arrange
        FieldSpecificationFactory<GiasEstablishment> factory = new();

        // act/assert
        ArgumentException ex = Assert.ThrowsAny<ArgumentException>(() =>
            factory.Create(fieldName!, "exact", "Gosforth Academy"));

        Assert.Equal("fieldName", ex.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WhenBehaviourNameIsNullOrWhitespace_ThrowsArgumentException(string? behaviourName)
    {
        // arrange
        FieldSpecificationFactory<GiasEstablishment> factory = new();

        // act/assert
        ArgumentException ex = Assert.ThrowsAny<ArgumentException>(() =>
            factory.Create(nameof(GiasEstablishment.EstablishmentName), behaviourName!, "Gosforth Academy"));

        Assert.Equal("behaviourName", ex.ParamName);
    }

    [Fact]
    public void Create_WhenValueIsNull_ThrowsArgumentNullException()
    {
        // arrange
        FieldSpecificationFactory<GiasEstablishment> factory = new();
        string? nullValue = null;

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            factory.Create(nameof(GiasEstablishment.EstablishmentName), "exact", nullValue!));

        Assert.Equal("value", ex.ParamName);
    }

    [Theory]
    [InlineData("exact", typeof(ExactMatchSpecification<GiasEstablishment>))]
    [InlineData("EXACT", typeof(ExactMatchSpecification<GiasEstablishment>))]
    [InlineData("startswith", typeof(StartsWithSpecification<GiasEstablishment>))]
    [InlineData("StartsWith", typeof(StartsWithSpecification<GiasEstablishment>))]
    [InlineData("contains", typeof(ContainsSpecification<GiasEstablishment>))]
    [InlineData("CONTAINS", typeof(ContainsSpecification<GiasEstablishment>))]
    public void Create_BuiltInStringBehaviours_ReturnsExpectedSpecificationTypeCaseInsensitively(
        string behaviourName,
        Type expectedSpecificationType)
    {
        // arrange
        FieldSpecificationFactory<GiasEstablishment> factory = new();
        string fieldName = nameof(GiasEstablishment.EstablishmentName);
        string searchValue = "Academy";

        // act
        ISpecification<GiasEstablishment> specification =
            factory.Create(fieldName, behaviourName, searchValue);

        // assert
        Assert.NotNull(specification);
        Assert.IsType(expectedSpecificationType, specification);
    }

    [Theory]
    [InlineData("fuzzy")]
    [InlineData("FUZZY")]
    [InlineData("Fuzzy")]
    public void Create_FuzzyBehaviour_ReturnsTrigramFuzzySpecification(
        string behaviourName)
    {
        // arrange
        float customThreshold = 0.55f;
        FieldSpecificationFactory<GiasEstablishment> factory = new(customThreshold);
        string fieldName = nameof(GiasEstablishment.EstablishmentName);
        string searchValue = "Gosforth";

        // act
        ISpecification<GiasEstablishment> specification =
            factory.Create(fieldName, behaviourName, searchValue);

        // assert
        TrigramFuzzySpecification<GiasEstablishment> fuzzySpec =
            Assert.IsType<TrigramFuzzySpecification<GiasEstablishment>>(specification);
        Assert.NotNull(fuzzySpec);
    }

    [Fact]
    public void Create_WhenContributorHandlesFieldAndBehaviour_DelegatesToContributorAndSkipsBuiltIns()
    {
        // arrange
        ISpecification<GiasEstablishment> expectedSpecification =
            FieldSpecificationFactoryTestDouble.CreateSpecification("CustomUrnSpec");

        TestFieldSpecificationContributor contributor =
            FieldSpecificationFactoryTestDouble.CreateContributor(
                canHandlePredicate: (field, behaviour) =>
                    field == nameof(GiasEstablishment.Urn) && behaviour == "exact",
                createFactory: (_, _, _) => expectedSpecification);

        FieldSpecificationFactory<GiasEstablishment> factory = new(
            defaultFuzzyThreshold: 0.3f,
            contributors: [contributor]);

        // act
        ISpecification<GiasEstablishment> result = factory.Create(
            nameof(GiasEstablishment.Urn),
            "exact",
            "108456");

        // assert
        Assert.Same(expectedSpecification, result);
        Assert.Equal(1, contributor.CanHandleCallCount);
        Assert.Equal(1, contributor.CreateCallCount);
        Assert.Equal(nameof(GiasEstablishment.Urn), contributor.LastFieldName);
        Assert.Equal("exact", contributor.LastBehaviourName);
        Assert.Equal("108456", contributor.LastValue);
    }

    [Fact]
    public void Create_WhenFirstContributorCannotHandleAndSecondCan_UsesMatchingContributor()
    {
        // arrange
        ISpecification<GiasEstablishment> expectedSpecification =
            FieldSpecificationFactoryTestDouble.CreateSpecification("PostcodeAreaSpec");

        TestFieldSpecificationContributor firstContributor =
            FieldSpecificationFactoryTestDouble.CreateContributor(
                canHandlePredicate: (_, _) => false);
        TestFieldSpecificationContributor secondContributor =
            FieldSpecificationFactoryTestDouble.CreateContributor(
                canHandlePredicate: (field, behaviour) =>
                    field == nameof(GiasEstablishment.Postcode) && behaviour == "postcode-area",
                createFactory: (_, _, _) => expectedSpecification);

        FieldSpecificationFactory<GiasEstablishment> factory = new(
            contributors: [firstContributor, secondContributor]);

        // act
        ISpecification<GiasEstablishment> result = factory.Create(
            nameof(GiasEstablishment.Postcode),
            "postcode-area",
            "NE1");

        // assert
        Assert.Same(expectedSpecification, result);
        Assert.Equal(1, firstContributor.CanHandleCallCount);
        Assert.Equal(0, firstContributor.CreateCallCount);
        Assert.Equal(1, secondContributor.CanHandleCallCount);
        Assert.Equal(1, secondContributor.CreateCallCount);
    }

    [Fact]
    public void Create_WhenBehaviourIsUnsupportedAndNoContributorHandlesIt_ThrowsNotSupportedException()
    {
        // arrange
        TestFieldSpecificationContributor contributor =
            FieldSpecificationFactoryTestDouble.CreateContributor(
                canHandlePredicate: (_, _) => false);
        FieldSpecificationFactory<GiasEstablishment> factory = new(
            contributors: [contributor]);

        string fieldName = nameof(GiasEstablishment.EstablishmentName);
        string unsupportedBehaviour = "soundex";

        // act/assert
        NotSupportedException ex = Assert.Throws<NotSupportedException>(() =>
            factory.Create(fieldName, unsupportedBehaviour, "Gosforth"));

        Assert.Contains(unsupportedBehaviour, ex.Message);
        Assert.Contains(fieldName, ex.Message);
        Assert.Equal(1, contributor.CanHandleCallCount);
        Assert.Equal(0, contributor.CreateCallCount);
    }
}
