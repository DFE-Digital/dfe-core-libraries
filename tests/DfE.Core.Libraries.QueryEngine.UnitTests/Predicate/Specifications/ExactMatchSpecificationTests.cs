using DfE.Core.Libraries.QueryEngine.Predicate.Specifications;
using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications;

public sealed class ExactMatchSpecificationTests
{
    [Fact]
    public void Constructor_WhenValueIsNull_ThrowsArgumentNullException()
    {
        // arrange

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                new ExactMatchSpecification<Establishment>(
                    nameof(Establishment.Urn), null!));

        Assert.Equal("value", ex.ParamName);
    }

    [Fact]
    public void ToExpression_BuildsEqualityExpressionWithConstantValue()
    {
        // arrange
        ExactMatchSpecification<Establishment> specification =
            new(nameof(Establishment.Urn), "100000");

        // act
        Expression<Func<Establishment, bool>> expression = specification.ToExpression();

        // assert
        BinaryExpression binary =
            Assert.IsType<BinaryExpression>(expression.Body, exactMatch: false);
        Assert.Equal(ExpressionType.Equal, binary.NodeType);
        ConstantExpression right =
            Assert.IsType<ConstantExpression>(binary.Right, exactMatch: false);
        Assert.Equal("100000", right.Value);
        Assert.Equal(typeof(string), right.Type);
    }

    [Theory]
    [InlineData("100000", "100000", true)]
    [InlineData("100000", "10000", false)]
    [InlineData("100000", "1000001", false)]
    [InlineData("100000", "", false)]
    [InlineData("100000", "999999", false)]
    public void IsSatisfiedBy_EvaluatesExactStringMatchAgainstCandidate(
        string candidateUrn,
        string expectedUrn,
        bool expected)
    {
        // arrange
        ExactMatchSpecification<Establishment> specification =
            new(nameof(Establishment.Urn), expectedUrn);
        Establishment candidate = new() { Urn = candidateUrn };

        // act
        bool result = specification.IsSatisfiedBy(candidate);

        // assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("King Edward VI School", "King Edward VI School", true)]
    [InlineData("King Edward VI School", "king edward vi school", false)]
    [InlineData("King Edward VI School", "King Edward", false)]
    public void IsSatisfiedBy_IsCaseSensitiveOnEstablishmentName(
        string candidateName,
        string searchValue,
        bool expected)
    {
        // arrange
        ExactMatchSpecification<Establishment> specification =
            new(nameof(Establishment.EstablishmentName), searchValue);
        Establishment candidate = new() { EstablishmentName = candidateName };

        // act
        bool result = specification.IsSatisfiedBy(candidate);

        // assert
        Assert.Equal(expected, result);
    }

    public sealed class Establishment
    {
        public string EstablishmentName { get; set; } = string.Empty;
        public string Urn { get; set; } = string.Empty;
    }
}
