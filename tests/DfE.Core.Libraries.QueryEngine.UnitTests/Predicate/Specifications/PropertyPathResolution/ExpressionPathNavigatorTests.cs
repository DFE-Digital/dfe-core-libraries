using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.PropertyPathResolution;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications.PropertyPathResolution;

public sealed class ExpressionPathNavigatorTests
{
    [Fact]
    public void Navigate_WhenRootIsNull_ThrowsArgumentNullException()
    {
        // arrange

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                ExpressionPathNavigator.Navigate(null!, nameof(Establishment.EstablishmentName)));

        Assert.Equal("root", ex.ParamName);
    }

    [Fact]
    public void Navigate_WhenPathIsNull_ThrowsArgumentNullException()
    {
        // arrange
        ParameterExpression root = Expression.Parameter(typeof(Establishment), "e");

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                ExpressionPathNavigator.Navigate(root, null!));

        Assert.Equal("path", ex.ParamName);
    }

    [Fact]
    public void Navigate_SingleProperty_ReturnsMemberExpressionAndEvaluatesValue()
    {
        // arrange
        ParameterExpression root = Expression.Parameter(typeof(Establishment), "e");
        Establishment establishment = new() { EstablishmentName = "Gosforth Academy" };

        // act
        Expression result =
            ExpressionPathNavigator
                .Navigate(root, nameof(Establishment.EstablishmentName));

        Func<Establishment, string> getter =
            Expression
                .Lambda<Func<Establishment, string>>(result, root)
                .Compile();

        // assert
        MemberExpression member = Assert.IsType<MemberExpression>(result, exactMatch: false);
        Assert.Equal(nameof(Establishment.EstablishmentName), member.Member.Name);
        Assert.Equal(typeof(string), member.Type);
        Assert.Equal("Gosforth Academy", getter(establishment));
    }

    [Fact]
    public void Navigate_NestedProperties_TraversesChainAndEvaluatesValue()
    {
        // arrange
        ParameterExpression root =
            Expression.Parameter(typeof(Establishment), "e");

        Establishment establishment = new()
        {
            Address = new Address { Postcode = "NE3 1RG" }
        };

        // act
        Expression result =
            ExpressionPathNavigator
                .Navigate(root, "Address.Postcode");

        Func<Establishment, string> getter =
            Expression
                .Lambda<Func<Establishment, string>>(result, root)
                .Compile();

        // assert
        MemberExpression member = Assert.IsType<MemberExpression>(result, exactMatch: false);
        Assert.Equal(nameof(Address.Postcode), member.Member.Name);
        Assert.Equal("NE3 1RG", getter(establishment));
    }

    [Fact]
    public void Navigate_FieldMember_ResolvesFieldAndEvaluatesValue()
    {
        // arrange
        ParameterExpression root =
            Expression.Parameter(typeof(Establishment), "e");

        Establishment establishment = new()
        {
            Address = new Address { CountryCode = "E92000001" }
        };

        // act
        Expression result =
            ExpressionPathNavigator
                .Navigate(root, "Address.CountryCode");

        Func<Establishment, string> getter =
            Expression
                .Lambda<Func<Establishment, string>>(result, root).Compile();

        // assert
        MemberExpression member = Assert.IsType<MemberExpression>(result, exactMatch: false);
        Assert.Equal(nameof(Address.CountryCode), member.Member.Name);
        Assert.Equal("E92000001", getter(establishment));
    }

    [Theory]
    [InlineData("")]
    [InlineData(".")]
    [InlineData("..")]
    public void Navigate_WhenPathHasNoSegments_ReturnsRootUnchanged(string path)
    {
        // arrange
        ParameterExpression root = Expression.Parameter(typeof(Establishment), "e");

        // act
        Expression result = ExpressionPathNavigator.Navigate(root, path);

        // assert
        Assert.Same(root, result);
    }

    [Fact]
    public void Navigate_WhenMemberDoesNotExist_ThrowsArgumentException()
    {
        // arrange
        ParameterExpression root = Expression.Parameter(typeof(Establishment), "e");

        // act/assert
        Assert.Throws<ArgumentException>(() =>
            ExpressionPathNavigator.Navigate(root, "Address.NonExistentProperty"));
    }

    public sealed class Address
    {
        public string Postcode { get; set; } = string.Empty;
        public string CountryCode = string.Empty;
    }

    public sealed class Establishment
    {
        public string EstablishmentName { get; set; } = string.Empty;
        public int Urn { get; set; }
        public Address? Address { get; set; }
    }
}
