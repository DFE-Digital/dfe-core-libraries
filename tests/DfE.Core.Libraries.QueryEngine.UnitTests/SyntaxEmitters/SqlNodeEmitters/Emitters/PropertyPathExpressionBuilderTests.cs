using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters.Emitters;
using DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.Emitters.TestDoubles;
using System.Linq.Expressions;
using GiasEstablishment =
    DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.Emitters.TestDoubles.PropertyPathExpressionBuilderTestDouble.GiasEstablishment;
using GiasLocalAuthority =
    DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.Emitters.TestDoubles.PropertyPathExpressionBuilderTestDouble.GiasLocalAuthority;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.Emitters;

public sealed class PropertyPathExpressionBuilderTests
{
    [Fact]
    public void BuildPropertyAccess_WhenRootIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Expression? nullRoot = null;

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                PropertyPathExpressionBuilder
                    .BuildPropertyAccess(nullRoot!, nameof(GiasEstablishment.Urn)));

        Assert.Equal("root", ex.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void BuildPropertyAccess_WhenPropertyPathIsNullOrWhitespace_ThrowsArgumentException(
        string propertyPath)
    {
        // arrange
        ParameterExpression root =
            PropertyPathExpressionBuilderTestDouble
                .CreateEstablishmentParameter();

        // act/assert
        ArgumentException ex =
            Assert.Throws<ArgumentException>(() =>
                PropertyPathExpressionBuilder
                    .BuildPropertyAccess(root, propertyPath));

        Assert.Equal("propertyPath", ex.ParamName);
        Assert.Contains("Property path cannot be null or whitespace", ex.Message);
    }

    [Theory]
    [InlineData(".Urn")]
    [InlineData("Urn.")]
    [InlineData("LocalAuthority..Name")]
    [InlineData("LocalAuthority. .Name")]
    public void BuildPropertyAccess_WhenSegmentIsEmptyOrWhitespace_ThrowsInvalidOperationException(
        string propertyPath)
    {
        // arrange
        ParameterExpression root =
            PropertyPathExpressionBuilderTestDouble
                .CreateEstablishmentParameter();

        // act/assert
        InvalidOperationException ex =
            Assert.Throws<InvalidOperationException>(() =>
                PropertyPathExpressionBuilder
                    .BuildPropertyAccess(root, propertyPath));

        Assert.Contains(propertyPath, ex.Message);
        Assert.Contains("contains an empty segment", ex.Message);
    }

    [Fact]
    public void BuildPropertyAccess_SingleProperty_EmitsMemberExpressionOnRoot()
    {
        // arrange
        ParameterExpression root =
            PropertyPathExpressionBuilderTestDouble
                .CreateEstablishmentParameter();

        // act
        MemberExpression result =
            PropertyPathExpressionBuilder
                .BuildPropertyAccess(
                    root,
                    nameof(GiasEstablishment.EstablishmentName));

        // assert
        Assert.Equal(nameof(GiasEstablishment.EstablishmentName), result.Member.Name);
        Assert.Equal(typeof(string), result.Type);
        Assert.Same(root, result.Expression);
    }

    [Fact]
    public void BuildPropertyAccess_NestedPropertyPath_ChainsMemberExpressionsAcrossSegments()
    {
        // arrange
        ParameterExpression root =
            PropertyPathExpressionBuilderTestDouble
                .CreateEstablishmentParameter();
        
        string nestedPath =
            $"{nameof(GiasEstablishment.LocalAuthority)}.{nameof(GiasLocalAuthority.Name)}";

        // act
        MemberExpression result =
            PropertyPathExpressionBuilder
            .BuildPropertyAccess(root, nestedPath);

        // assert
        Assert.Equal(nameof(GiasLocalAuthority.Name), result.Member.Name);
        Assert.Equal(typeof(string), result.Type);

        MemberExpression parentAccess = Assert.IsAssignableFrom<MemberExpression>(result.Expression);
        Assert.Equal(nameof(GiasEstablishment.LocalAuthority), parentAccess.Member.Name);
        Assert.Equal(typeof(GiasLocalAuthority), parentAccess.Type);
        Assert.Same(root, parentAccess.Expression);
    }

    [Fact]
    public void BuildPropertyAccess_WhenPropertyDoesNotExist_ThrowsArgumentException()
    {
        // arrange
        ParameterExpression root =
            PropertyPathExpressionBuilderTestDouble
                .CreateEstablishmentParameter();

        // act/assert
        Assert.Throws<ArgumentException>(() =>
            PropertyPathExpressionBuilder
                .BuildPropertyAccess(root, "NonExistentProperty"));
    }

    [Fact]
    public void EnsureTargetType_WhenExpressionIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Expression? nullExpression = null;

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                PropertyPathExpressionBuilder
                    .EnsureTargetType(nullExpression!, typeof(string)));

        Assert.Equal("expression", ex.ParamName);
    }

    [Fact]
    public void EnsureTargetType_WhenTargetTypeIsNull_ThrowsArgumentNullException()
    {
        // arrange
        ParameterExpression expression =
            Expression.Parameter(typeof(string), "name");
        
        Type? nullTargetType = null;

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                PropertyPathExpressionBuilder
                    .EnsureTargetType(expression, nullTargetType!));

        Assert.Equal("targetType", ex.ParamName);
    }

    [Fact]
    public void EnsureTargetType_WhenTypesAlreadyMatch_ReturnsOriginalExpressionUnchanged()
    {
        // arrange
        ParameterExpression expression = Expression.Parameter(typeof(int), "urn");

        // act
        Expression result =
            PropertyPathExpressionBuilder
                .EnsureTargetType(expression, typeof(int));

        // assert
        Assert.Same(expression, result);
    }

    [Theory]
    [InlineData(typeof(int), typeof(int?), ExpressionType.Convert)]
    [InlineData(typeof(int?), typeof(int), ExpressionType.Convert)]
    [InlineData(typeof(string), typeof(object), ExpressionType.Convert)]
    [InlineData(typeof(GiasLocalAuthority), typeof(object), ExpressionType.Convert)]
    public void EnsureTargetType_WhenConversionIsSupported_WrapsExpressionInConvert(
        Type sourceType,
        Type targetType,
        ExpressionType expectedNodeType)
    {
        // arrange
        ParameterExpression sourceExpression =
            Expression.Parameter(sourceType, "value");

        // act
        Expression result =
            PropertyPathExpressionBuilder
                .EnsureTargetType(sourceExpression, targetType);

        // assert
        UnaryExpression unaryResult =
            Assert.IsType<UnaryExpression>(result, exactMatch: false);
        Assert.Equal(expectedNodeType, unaryResult.NodeType);
        Assert.Equal(targetType, unaryResult.Type);
        Assert.Same(sourceExpression, unaryResult.Operand);
    }

    [Theory]
    [InlineData(typeof(int), typeof(string))]
    [InlineData(typeof(string), typeof(int))]
    [InlineData(typeof(int?), typeof(string))]
    public void EnsureTargetType_WhenConversionIsUnsupported_ThrowsInvalidOperationException(
        Type sourceType,
        Type targetType)
    {
        // arrange
        ParameterExpression sourceExpression =
            Expression.Parameter(sourceType, "value");

        // act/assert
        InvalidOperationException ex =
            Assert.Throws<InvalidOperationException>(() =>
                PropertyPathExpressionBuilder
                    .EnsureTargetType(sourceExpression, targetType));

        Assert.Contains(sourceType.Name, ex.Message);
        Assert.Contains(targetType.Name, ex.Message);
    }
}