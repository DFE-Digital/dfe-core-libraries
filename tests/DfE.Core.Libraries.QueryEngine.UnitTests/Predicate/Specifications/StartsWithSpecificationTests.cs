using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications;

public sealed class StartsWithSpecificationTests
{
    [Fact]
    public void Constructor_WhenValueIsNull_ThrowsArgumentNullException()
    {
        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                new StartsWithSpecification<Establishment>(
                    nameof(Establishment.EstablishmentName), null!));

        Assert.Equal("value", ex.ParamName);
    }

    [Fact]
    public void ToExpression_BuildsStringStartsWithMethodCallWithConstantValue()
    {
        // arrange
        StartsWithSpecification<Establishment> specification =
            new(nameof(Establishment.EstablishmentName), "St Mary's");

        // act
        Expression<Func<Establishment, bool>> expression = specification.ToExpression();

        // assert
        MethodCallExpression call =
            Assert.IsType<MethodCallExpression>(expression.Body, exactMatch: false);
        Assert.Equal(nameof(string.StartsWith), call.Method.Name);
        Assert.Equal(typeof(string), call.Method.DeclaringType);
        ConstantExpression arg =
            Assert.IsType<ConstantExpression>(Assert.Single(call.Arguments), exactMatch: false);
        Assert.Equal("St Mary's", arg.Value);
    }

    [Theory]
    [InlineData("St Mary's CofE Academy", "St Mary's", true)]
    [InlineData("St Mary's CofE Academy", "St Mary's CofE Academy", true)]
    [InlineData("St Mary's CofE Academy", "", true)]
    [InlineData("St Mary's CofE Academy", "st mary's", false)]
    [InlineData("St Mary's CofE Academy", "Academy", false)]
    public void IsSatisfiedBy_EvaluatesPrefixMatchAgainstCandidate(
        string establishmentName,
        string prefix,
        bool expected)
    {
        // arrange
        StartsWithSpecification<Establishment> specification =
            new(nameof(Establishment.EstablishmentName), prefix);
        Establishment candidate =
            new() { EstablishmentName = establishmentName };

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
