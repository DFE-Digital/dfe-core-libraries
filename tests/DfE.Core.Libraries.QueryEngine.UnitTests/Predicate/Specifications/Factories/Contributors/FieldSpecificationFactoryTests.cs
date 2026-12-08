using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Factories;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Factories.Contributors;
using DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications.Factories.Contributors.TestDoubles;
using Moq;
using Xunit;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications.Factories.Contributors;

public sealed class FieldSpecificationFactoryTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WhenFieldNameIsNullOrWhiteSpace_ThrowsArgumentException(string? fieldName)
    {
        // arrange
        FieldSpecificationFactory<Establishment> factory = new();

        // act/assert
        Assert.ThrowsAny<ArgumentException>(() =>
            factory.Create(fieldName!, "exact", "Gosforth Academy"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WhenBehaviourNameIsNullOrWhiteSpace_ThrowsArgumentException(string? behaviourName)
    {
        // arrange
        FieldSpecificationFactory<Establishment> factory = new();

        // act/assert
        Assert.ThrowsAny<ArgumentException>(() =>
            factory.Create(nameof(Establishment.EstablishmentName), behaviourName!, "Gosforth Academy"));
    }

    [Fact]
    public void Create_WhenValueIsNull_ThrowsArgumentNullException()
    {
        // arrange
        FieldSpecificationFactory<Establishment> factory = new();

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                factory.Create(nameof(Establishment.EstablishmentName), "exact", null!));

        Assert.Equal("value", ex.ParamName);
    }

    [Theory]
    [InlineData("exact", typeof(ExactMatchSpecification<Establishment>))]
    [InlineData("EXACT", typeof(ExactMatchSpecification<Establishment>))]
    [InlineData("startswith", typeof(StartsWithSpecification<Establishment>))]
    [InlineData("StartsWith", typeof(StartsWithSpecification<Establishment>))]
    [InlineData("contains", typeof(ContainsSpecification<Establishment>))]
    [InlineData("CONTAINS", typeof(ContainsSpecification<Establishment>))]
    [InlineData("fuzzy", typeof(TrigramFuzzySpecification<Establishment>))]
    [InlineData("Fuzzy", typeof(TrigramFuzzySpecification<Establishment>))]
    public void Create_BuiltInBehaviourCaseInsensitive_ReturnsExpectedSpecificationType(
        string behaviourName,
        Type expectedSpecificationType)
    {
        // arrange
        FieldSpecificationFactory<Establishment> factory = new();

        // act
        ISpecification<Establishment> specification =
            factory.Create(nameof(Establishment.EstablishmentName), behaviourName, "Gosforth Academy");

        // assert
        Assert.IsType(expectedSpecificationType, specification);
    }

    [Fact]
    public void Create_WhenContributorCanHandle_UsesContributorInsteadOfBuiltIn()
    {
        // arrange
        ISpecification<Establishment> contributorSpec = SpecificationTestDouble<Establishment>.Stub();
        Mock<IFieldSpecificationContributor<Establishment>> contributorMock =
            FieldSpecificationContributorTestDouble.MockForHandle(
                nameof(Establishment.EstablishmentName),
                "exact",
                "Gosforth Academy",
                contributorSpec);

        FieldSpecificationFactory<Establishment> factory = new(
            contributors: [contributorMock.Object]);

        // act
        ISpecification<Establishment> result =
            factory.Create(nameof(Establishment.EstablishmentName), "exact", "Gosforth Academy");

        // assert
        Assert.Same(contributorSpec, result);
        contributorMock.VerifyAll();
    }

    [Fact]
    public void Create_WhenContributorCannotHandle_FallsBackToBuiltInSpecification()
    {
        // arrange
        Mock<IFieldSpecificationContributor<Establishment>> contributorMock =
            FieldSpecificationContributorTestDouble.MockForReject<Establishment>(
                nameof(Establishment.EstablishmentName),
                "contains");

        FieldSpecificationFactory<Establishment> factory = new(
            contributors: [contributorMock.Object]);

        // act
        ISpecification<Establishment> result =
            factory.Create(nameof(Establishment.EstablishmentName), "contains", "Academy");

        // assert
        Assert.IsType<ContainsSpecification<Establishment>>(result);
        contributorMock.VerifyAll();
    }

    [Fact]
    public void Create_WhenFirstContributorCannotHandleAndSecondCan_UsesSecondContributor()
    {
        // arrange
        ISpecification<Establishment> secondSpec = SpecificationTestDouble<Establishment>.Stub();
        Mock<IFieldSpecificationContributor<Establishment>> firstContributorMock =
            FieldSpecificationContributorTestDouble.MockForReject<Establishment>(
                nameof(Establishment.EstablishmentName),
                "soundex");
        Mock<IFieldSpecificationContributor<Establishment>> secondContributorMock =
            FieldSpecificationContributorTestDouble.MockForHandle(
                nameof(Establishment.EstablishmentName),
                "soundex",
                "Gosforth Academy",
                secondSpec);

        FieldSpecificationFactory<Establishment> factory = new(
            contributors: [firstContributorMock.Object, secondContributorMock.Object]);

        // act
        ISpecification<Establishment> result =
            factory.Create(nameof(Establishment.EstablishmentName), "soundex", "Gosforth Academy");

        // assert
        Assert.Same(secondSpec, result);
        firstContributorMock.VerifyAll();
        secondContributorMock.VerifyAll();
    }

    [Fact]
    public void Create_WhenBehaviourIsUnsupported_ThrowsNotSupportedException()
    {
        // arrange
        FieldSpecificationFactory<Establishment> factory = new();

        // act/assert
        NotSupportedException ex = Assert.Throws<NotSupportedException>(() =>
            factory.Create(nameof(Establishment.EstablishmentName), "unknown-behaviour", "Gosforth Academy"));

        Assert.Contains("unknown-behaviour", ex.Message);
        Assert.Contains(nameof(Establishment.EstablishmentName), ex.Message);
    }

    public sealed class Establishment
    {
        public string EstablishmentName { get; set; } = string.Empty;
        public int Urn { get; set; }
    }
}
