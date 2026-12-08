using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Predicate.OperatorMap;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class SqlOperatorMapperTestDouble
{
    public static Mock<ISqlOperatorMapper> Mock() =>
        new(MockBehavior.Strict);

    public static Mock<ISqlOperatorMapper> MockReturning(string sqlOperator)
    {
        Mock<ISqlOperatorMapper> mapperMock = Mock();

        mapperMock
            .Setup(mapper => mapper.GetSqlOperator(It.IsAny<ExpressionType>()))
            .Returns(sqlOperator);

        return mapperMock;
    }
}
