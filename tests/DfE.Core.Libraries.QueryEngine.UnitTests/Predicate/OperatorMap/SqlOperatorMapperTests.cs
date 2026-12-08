using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Predicate.OperatorMap;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.OperatorMap;

public sealed class SqlOperatorMapperTests
{
    [Theory]
    [InlineData(ExpressionType.Equal, "=")]
    [InlineData(ExpressionType.NotEqual, "<>")]
    [InlineData(ExpressionType.GreaterThan, ">")]
    [InlineData(ExpressionType.GreaterThanOrEqual, ">=")]
    [InlineData(ExpressionType.LessThan, "<")]
    [InlineData(ExpressionType.LessThanOrEqual, "<=")]
    [InlineData(ExpressionType.AndAlso, "AND")]
    [InlineData(ExpressionType.OrElse, "OR")]
    public void GetSqlOperator_SupportedExpressionType_ReturnsExpectedSqlOperator(
        ExpressionType expressionType,
        string expectedSqlOperator)
    {
        // arrange
        SqlOperatorMapper mapper = new();

        // act
        string actualSqlOperator = mapper.GetSqlOperator(expressionType);

        // assert
        Assert.Equal(expectedSqlOperator, actualSqlOperator);
    }

    [Theory]
    [InlineData(ExpressionType.Add)]
    [InlineData(ExpressionType.Subtract)]
    [InlineData(ExpressionType.Multiply)]
    [InlineData(ExpressionType.Divide)]
    [InlineData(ExpressionType.Modulo)]
    [InlineData(ExpressionType.And)]
    [InlineData(ExpressionType.Or)]
    [InlineData(ExpressionType.ExclusiveOr)]
    [InlineData(ExpressionType.Coalesce)]
    [InlineData(ExpressionType.Convert)]
    [InlineData(ExpressionType.Call)]
    [InlineData(ExpressionType.MemberAccess)]
    [InlineData(ExpressionType.Constant)]
    [InlineData((ExpressionType)999)]
    public void GetSqlOperator_UnsupportedExpressionType_ThrowsNotSupportedExceptionWithTypeName(
        ExpressionType unsupportedType)
    {
        // arrange
        SqlOperatorMapper mapper = new();

        // act & assert
        NotSupportedException exception =
            Assert.Throws<NotSupportedException>(() =>
                mapper.GetSqlOperator(unsupportedType));

        Assert.Contains(unsupportedType.ToString(), exception.Message, StringComparison.Ordinal);
    }
}
