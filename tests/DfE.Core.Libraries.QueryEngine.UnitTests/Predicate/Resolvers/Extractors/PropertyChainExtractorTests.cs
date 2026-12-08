using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Extractors;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Resolvers.Extractors;

public sealed class PropertyChainExtractorTests
{
    private readonly PropertyChainExtractor _sut = new();

    [Fact]
    public void Extract_NullNode_ThrowsArgumentNullException()
    {
        // act & assert
        Assert.Throws<ArgumentNullException>(() => _sut.Extract(null!));
    }

    [Fact]
    public void Extract_SinglePropertyOnParameter_ReturnsSuccessWithSingleProperty()
    {
        // arrange
        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        MemberExpression node = Expression.Property(param, nameof(Establishment.Name));

        // act
        PropertyChainResult result = _sut.Extract(node);

        // assert
        Assert.True(result.IsSuccess);
        Assert.Same(param, result.Parameter);
        Assert.Single(result.Properties);
        Assert.Equal(typeof(Establishment).GetProperty(nameof(Establishment.Name)), result.Properties[0]);
    }

    [Fact]
    public void Extract_NestedPropertyChain_ReturnsPropertiesInRootToLeafOrder()
    {
        // arrange
        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        MemberExpression addressProp = Expression.Property(param, nameof(Establishment.Address));
        MemberExpression postcodeProp = Expression.Property(addressProp, nameof(Address.Postcode));

        // act
        PropertyChainResult result = _sut.Extract(postcodeProp);

        // assert
        Assert.True(result.IsSuccess);
        Assert.Same(param, result.Parameter);
        Assert.Equal(2, result.Properties.Count);
        Assert.Equal(typeof(Establishment).GetProperty(nameof(Establishment.Address)), result.Properties[0]);
        Assert.Equal(typeof(Address).GetProperty(nameof(Address.Postcode)), result.Properties[1]);
    }

    [Fact]
    public void Extract_ThreeLevelPropertyChain_PreservesExactDeclarationOrder()
    {
        // arrange
        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        MemberExpression primaryAddress = Expression.Property(param, nameof(Establishment.PrimaryAddress));
        MemberExpression localAuthority = Expression.Property(primaryAddress, nameof(Address.LocalAuthority));
        MemberExpression code = Expression.Property(localAuthority, nameof(LocalAuthority.Code));

        // act
        PropertyChainResult result = _sut.Extract(code);

        // assert
        Assert.True(result.IsSuccess);
        Assert.Same(param, result.Parameter);
        Assert.Equal(
        [
            typeof(Establishment).GetProperty(nameof(Establishment.PrimaryAddress))!,
            typeof(Address).GetProperty(nameof(Address.LocalAuthority))!,
            typeof(LocalAuthority).GetProperty(nameof(LocalAuthority.Code))!
        ],
        result.Properties);
    }

    [Fact]
    public void Extract_FieldAccessInsteadOfProperty_ReturnsFailureResult()
    {
        // arrange
        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        MemberExpression fieldExpr = Expression.Field(param, nameof(Establishment.LegacyField));

        // act
        PropertyChainResult result = _sut.Extract(fieldExpr);

        // assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Parameter);
        Assert.Empty(result.Properties);
    }

    [Fact]
    public void Extract_NestedChainContainingField_ReturnsFailureResult()
    {
        // arrange
        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        MemberExpression addressProp = Expression.Property(param, nameof(Establishment.Address));
        MemberExpression fieldExpr = Expression.Field(addressProp, nameof(Address.RawLine));

        // act
        PropertyChainResult result = _sut.Extract(fieldExpr);

        // assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Parameter);
        Assert.Empty(result.Properties);
    }

    [Fact]
    public void Extract_ConstantRootExpression_ReturnsFailureResult()
    {
        // arrange
        Address address = new() { Postcode = "NE1 4ST" };
        MemberExpression node = Expression.Property(Expression.Constant(address), nameof(Address.Postcode));

        // act
        PropertyChainResult result = _sut.Extract(node);

        // assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Parameter);
        Assert.Empty(result.Properties);
    }

    private sealed class Establishment
    {
        public string LegacyField = string.Empty;

        public string Name { get; init; } = string.Empty;
        public Address? Address { get; init; }
        public Address? PrimaryAddress { get; init; }
    }

    private sealed class Address
    {
        public string RawLine = string.Empty;

        public string Postcode { get; init; } = string.Empty;
        public LocalAuthority? LocalAuthority { get; init; }
    }

    private sealed class LocalAuthority
    {
        public string Code { get; init; } = string.Empty;
    }
}
