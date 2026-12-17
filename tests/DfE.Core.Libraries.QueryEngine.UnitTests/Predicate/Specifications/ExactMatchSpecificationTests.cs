using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications;

public sealed class ExactMatchSpecificationTests
{
    public enum ProviderStatus
    {
        Open = 1,
        Closed = 2
    }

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
    public void ToExpression_ForStringProperty_BuildsEqualityExpressionWithConstantValue()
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

    [Fact]
    public void ToExpression_ForIntProperty_ConvertsValueAndBuildsTypedConstant()
    {
        // arrange
        ExactMatchSpecification<Establishment> specification =
            new(nameof(Establishment.NumberOfPupils), "420");

        // act
        Expression<Func<Establishment, bool>> expression = specification.ToExpression();

        // assert
        BinaryExpression binary =
            Assert.IsType<BinaryExpression>(expression.Body, exactMatch: false);
        Assert.Equal(ExpressionType.Equal, binary.NodeType);

        ConstantExpression right =
            Assert.IsType<ConstantExpression>(binary.Right, exactMatch: false);
        Assert.Equal(420, right.Value);
        Assert.Equal(typeof(int), right.Type);
    }

    [Fact]
    public void ToExpression_ForNullableIntPropertyWithWhitespace_BuildsNullConstantOfNullableType()
    {
        // arrange
        ExactMatchSpecification<Establishment> specification =
            new(nameof(Establishment.AgeLow), "   ");

        // act
        Expression<Func<Establishment, bool>> expression = specification.ToExpression();

        // assert
        BinaryExpression binary =
            Assert.IsType<BinaryExpression>(expression.Body, exactMatch: false);
        Assert.Equal(ExpressionType.Equal, binary.NodeType);

        ConstantExpression right =
            Assert.IsType<ConstantExpression>(binary.Right, exactMatch: false);
        Assert.Null(right.Value);
        Assert.Equal(typeof(int?), right.Type);
    }

    [Fact]
    public void ToExpression_ForNonNullableIntPropertyWithWhitespace_ThrowsFormatException()
    {
        // arrange
        ExactMatchSpecification<Establishment> specification =
            new(nameof(Establishment.NumberOfPupils), "   ");

        // act/assert
        FormatException ex =
            Assert.Throws<FormatException>(() => specification.ToExpression());

        Assert.Contains(nameof(Int32), ex.Message);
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

    [Fact]
    public void IsSatisfiedBy_WhenCandidateHasEmptyStringProperty_MatchesEmptySearchValue()
    {
        // arrange
        ExactMatchSpecification<Establishment> specification =
            new(nameof(Establishment.Urn), string.Empty);
        Establishment candidate = new() { Urn = string.Empty };

        // act
        bool result = specification.IsSatisfiedBy(candidate);

        // assert
        Assert.True(result);
    }

    [Theory]
    [InlineData("open", ProviderStatus.Open, true)]
    [InlineData("CLOSED", ProviderStatus.Closed, true)]
    [InlineData("open", ProviderStatus.Closed, false)]
    public void IsSatisfiedBy_ForEnumProperty_ParsesCaseInsensitively(
        string filterValue,
        ProviderStatus candidateStatus,
        bool expected)
    {
        // arrange
        ExactMatchSpecification<Establishment> specification =
            new(nameof(Establishment.Status), filterValue);
        Establishment candidate = new() { Status = candidateStatus };

        // act
        bool result = specification.IsSatisfiedBy(candidate);

        // assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void IsSatisfiedBy_ForNullableIntProperty_MatchesNonNullValue()
    {
        // arrange
        ExactMatchSpecification<Establishment> specification =
            new(nameof(Establishment.AgeLow), "11");
        Establishment candidate = new() { AgeLow = 11 };

        // act
        bool result = specification.IsSatisfiedBy(candidate);

        // assert
        Assert.True(result);
    }

    public sealed class Establishment
    {
        public string EstablishmentName { get; set; } = string.Empty;
        public string Urn { get; set; } = string.Empty;
        public int NumberOfPupils { get; set; }
        public int? AgeLow { get; set; }
        public ProviderStatus Status { get; set; }
    }
}
