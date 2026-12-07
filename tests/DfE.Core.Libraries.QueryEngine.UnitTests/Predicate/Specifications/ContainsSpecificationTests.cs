using DfE.Core.Libraries.QueryEngine.Predicate.Specifications;
using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications;

public sealed class ContainsSpecificationTests
{
    [Fact]
    public void Constructor_WhenValueIsNull_ThrowsArgumentNullException()
    {
        // act/assert
        ArgumentNullException ex =
                Assert.Throws<ArgumentNullException>(() =>
            new ContainsSpecification<Establishment>(
                nameof(Establishment.EstablishmentName), null!));

        Assert.Equal("value", ex.ParamName);
    }

    [Fact]
    public void ToExpression_BuildsStringContainsMethodCallWithConstantValue()
    {
        // arrange
        ContainsSpecification<Establishment> specification =
            new(nameof(Establishment.EstablishmentName), "Academy");

        // act
        Expression<Func<Establishment, bool>> expression = specification.ToExpression();

        // assert
        MethodCallExpression call =
            Assert.IsType<MethodCallExpression>(expression.Body, exactMatch: false);
        Assert.Equal(nameof(string.Contains), call.Method.Name);
        Assert.Equal(typeof(string), call.Method.DeclaringType);
        ConstantExpression arg =
            Assert.IsType<ConstantExpression>(Assert.Single(call.Arguments), exactMatch: false);
        Assert.Equal("Academy", arg.Value);
    }

    [Theory]
    [InlineData("St Mary's CofE Academy", "Academy", true)]
    [InlineData("St Mary's CofE Academy", "St Mary's CofE Academy", true)]
    [InlineData("St Mary's CofE Academy", "", true)]
    [InlineData("St Mary's CofE Academy", "ACADEMY", false)]
    [InlineData("St Mary's CofE Academy", "Grammar", false)]
    public void IsSatisfiedBy_EvaluatesSubstringMatchAgainstCandidate(
        string establishmentName,
        string searchValue,
        bool expected)
    {
        // arrange
        ContainsSpecification<Establishment> specification =
            new(nameof(Establishment.EstablishmentName), searchValue);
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
